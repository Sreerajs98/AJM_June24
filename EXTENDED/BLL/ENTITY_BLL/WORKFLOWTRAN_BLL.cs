/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.Utils;
using System.Linq;

namespace  AJM.BusinessLogicLayer
{   
    public partial class WORKFLOWTRAN_BLL 
    {
        public int SaveWorkflowAction(WORKFLOWTRAN rwfTrans, string workflowAction, string ApproverRemarks)
        {
            int RowsAffected = 0;
            DAL_MGR transSession = DAL_MGR.NewSession;
            try
            {
                REQUEST req = REQUEST_BLL.MyBLL.DAL.SelectBy_PK(rwfTrans.REQID, transSession);
                var reqDtls = REQUESTDETAIL_BLL.MyBLL.DAL.SelectByFK_RequestId(req.ID);

                transSession.BeginTrans();
               
                List<WORKFLOWTRAN> actionableRWFTransactions = MyBLL.DAL.SelectBy_RequestId(rwfTrans.REQID,transSession);
                int? maxApprovalOrder = actionableRWFTransactions.Max(i => i.APPROVALORDER);
                int? currentApprovalOrder = rwfTrans.APPROVALORDER;
                
                rwfTrans.CurrentState = UtilityClasses.RECORDSTATE.Record_Updated;
                rwfTrans.APPROVERID = Securities.BLL.AppSession.CurrentUser.NAME;
                rwfTrans.APPROVEDDATE = DateTime.Now;
                rwfTrans.APPROVALSTATUS = workflowAction;
                rwfTrans.APPROVERREMARKS = ApproverRemarks;
                RowsAffected += WORKFLOWTRAN_BLL.MyBLL.Save(rwfTrans, transSession);


                if (workflowAction == Approval_Statuses.Rejected.ToString())
                {
                    var balanceApprovals = actionableRWFTransactions.Where(i => i.APPROVALORDER > currentApprovalOrder);
                    foreach (WORKFLOWTRAN balanceRWFTrans in balanceApprovals)
                    {
                        balanceRWFTrans.CurrentState = RECORDSTATE.Record_Updated;
                        balanceRWFTrans.APPROVALSTATUS = Approval_Statuses.Obsolete.ToString();
                        balanceRWFTrans.APPROVERID = Securities.BLL.AppSession.CurrentUser.NAME;
                        balanceRWFTrans.APPROVEDDATE = DateTime.Now;
                        balanceRWFTrans.APPROVALSTATUS = Approval_Statuses.Rejected.ToString();
                        WORKFLOWTRAN_BLL.MyBLL.Save(balanceRWFTrans, transSession);
                    }

                    req.CurrentState = RECORDSTATE.Record_Updated;
                    req.APPROVALSTATUS = Approval_Statuses.Rejected.ToString();
                    RowsAffected += REQUEST_BLL.MyBLL.Save(req, transSession);

                  
                    foreach (REQUESTDETAIL reqDtl in reqDtls)
                        RowsAffected += UpdatePhaseStatuses(workflowAction, rwfTrans.REQUESTEDPHASESTATUS, reqDtl, transSession);
                }
                else
                    if (workflowAction == Approval_Statuses.Approved.ToString())
                    {
                       // var reqDtls = REQUESTDETAIL_BLL.MyBLL.DAL.SelectByFK_RequestId(req.ID);

                        if (currentApprovalOrder == maxApprovalOrder)
                        {
                            var targetStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(rwfTrans.REQUESTEDPHASESTATUS, transSession);

                            foreach (REQUESTDETAIL reqDtl in reqDtls)
                            {
                                PHASEFININFO phfin = PHASEFININFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(reqDtl.TARGETPHASECODE, reqDtl.TARGETPHASEREV,transSession);
                                phfin.CurrentState = RECORDSTATE.Record_Updated;

                                if (rwfTrans.REQUESTEDPHASESTATUS == (int)FinanceStatuses.PC)
                                {
                                    phfin.PC_GIVENDATE = DateTime.Now;
                                    phfin.PC_REQUESTEDDATE = req.REQUESTDATE;
                                }
                                else
                                    if (rwfTrans.REQUESTEDPHASESTATUS == (int)FinanceStatuses.SC)
                                    {
                                        phfin.SC_GIVENDATE = DateTime.Now;
                                        phfin.SC_REQUESTEDDATE = req.REQUESTDATE;
                                    }
                                PHASEFININFO_BLL.MyBLL.Save(phfin, transSession);
                                RowsAffected += UpdatePhaseStatuses(workflowAction, rwfTrans.REQUESTEDPHASESTATUS, reqDtl, transSession);
                            }

                            req.CurrentState = RECORDSTATE.Record_Updated;
                            req.APPROVALSTATUS = Approval_Statuses.Approved.ToString();
                            RowsAffected += REQUEST_BLL.MyBLL.Save(req, transSession);

                            REQUEST_ALERT alertInfo = new REQUEST_ALERT();
                            alertInfo.REQUESTID = req.ID;
                            var reqstr = Securities.BusinessLogicLayer.USER_BLL.MyBLL.DAL.SelectBy_PK(req.REQUESTORID);
                            alertInfo.REQUESTERNAME = reqstr.NAME;
                            //alertInfo.REQUESTERNAME = Environment.MachineName + "\\" + reqstr.NAME;
                            alertInfo.REQUESTEREMAIL = reqstr.EMAIL;
                            alertInfo.REQUESTEDSTATUS = Enum.GetName(typeof(FinanceStatuses), req.REQUESTEDPHASESTATUS);
                            alertInfo.REQUESTEDDATE = req.REQUESTDATE;
                            reqDtls.ForEach(x => alertInfo.PHASES_AFFECTED.Add(x.TARGETPHASECODE));
                            reqDtls.ForEach(x => alertInfo.JOBS_AFFECTED.Add(x.TARGETPHASECODE.Substring(0, 8)));  
                            AJM_ALERTS_BLL.Notify_RequestCompletion(alertInfo, req.EMAILGROUPID);
                        }
                        else
                        {
                            var userIdsInApproverRole = GetNextApproverRoleUsersList(actionableRWFTransactions, currentApprovalOrder);
                            REQUEST_ALERT alertInfo = new REQUEST_ALERT();
                            alertInfo.REQUESTID = req.ID;
                            var reqstr = Securities.BusinessLogicLayer.USER_BLL.MyBLL.DAL.SelectBy_PK(req.REQUESTORID);
                            alertInfo.REQUESTERNAME = reqstr.NAME;
                            //alertInfo.REQUESTERNAME = Environment.MachineName + "\\" + reqstr.NAME;
                            alertInfo.REQUESTEREMAIL = reqstr.EMAIL;
                            alertInfo.REQUESTEDSTATUS = Enum.GetName(typeof(FinanceStatuses), req.REQUESTEDPHASESTATUS);
                            alertInfo.REQUESTEDDATE = req.REQUESTDATE;
                            reqDtls.ForEach(x => alertInfo.PHASES_AFFECTED.Add(x.TARGETPHASECODE));
                            reqDtls.ForEach(x => alertInfo.JOBS_AFFECTED.Add(x.TARGETPHASECODE.Substring(0, 8)));  
                            AJM_ALERTS_BLL.Notify_NextApproverRoleUsers(alertInfo, userIdsInApproverRole);
                        }
                    }

                transSession.Commit();
            }
            catch(Exception ex)
            {
                transSession.Rollback();
                throw ex;
            }
            return RowsAffected;
        }

        public int UpdatePhaseStatuses(string WorkflowAction , int? requestedPhaseStatus, REQUESTDETAIL reqDtl, DAL_MGR transSession)
        {
           // throw new ApplicationException("Forced Exception by raz");
            PHASE ph = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(reqDtl.TARGETPHASECODE, reqDtl.TARGETPHASEREV, transSession);
            ph.CurrentState = RECORDSTATE.Record_Updated;

            if (WorkflowAction == Approval_Statuses.Approved.ToString())
            {
                ph.FINANCESTATUS = requestedPhaseStatus;               
                ph.FINANCESTATUSCHANGE = DateTime.Now;
                ph.PHASESTATUSCHANGE = DateTime.Now;
            }
            ph.PROCESSINGSTATUS = ProcessingStatuses.Ready.ToString();           
            int RowsAffected = PHASE_BLL.MyBLL.Save(ph, transSession);
            return RowsAffected;

            //if (Dept == Departments.FIN.ToString())
            //{
                //ph.FINANCESTATUS = requestedPhaseStatus; //ph.PHASESTATUSCHANGE = DateTime.Now;
            //}
            //else
            //{
            //    ph.PHASESTATUS = requestedPhaseStatus;  //    ph.PHASESTATUSCHANGE = DateTime.Now;               
            //}
        }     
        
        public static List<WORKFLOWTRAN> GenerateWorkflowTransactions(int? WorkflowId)
        {
            List<WORKFLOWTRAN> wfTransList = new List<WORKFLOWTRAN>();
            List<WORKFLOWDETAIL> wfdtls = WORKFLOWDETAIL_BLL.MyBLL.DAL.SelectByFK_WorkflowId(WorkflowId).OrderBy(i => i.APPROVALORDER).ToList();
            foreach (var dtl in wfdtls)
            {
                WORKFLOWTRAN wftrans = new WORKFLOWTRAN();
                wftrans.CurrentState = RECORDSTATE.Record_Added;
                wftrans.WFDETAILID = dtl.ID;
                wftrans.REQUESTDATE = DateTime.Now;
                wftrans.APPROVERWFROLEID = dtl.APPROVERWFROLEID;
                wftrans.APPROVALORDER = dtl.APPROVALORDER;
                wftrans.EXPECTEDTAT = dtl.EXPECTEDTAT;
                wftrans.ESCALLATIONLEVEL = dtl.ESCALLATIONLEVEL;
                wftrans.EMAILGROUPID = dtl.EMAILGROUPID;
                wfTransList.Add(wftrans);
            }
            return wfTransList;
        }
        private int?[] GetNextApproverRoleUsersList(List<WORKFLOWTRAN> requiredApprovals, int? currentApprovalOrder)
        {
            WORKFLOWTRAN nextRWFRecord = requiredApprovals
            .Where(record => record.APPROVALORDER > currentApprovalOrder)
            .OrderBy(record => record.APPROVALORDER).FirstOrDefault();
            List<WORKFLOWUSER> nextRWFRoleUsers = WORKFLOWUSER_BLL.MyBLL.DAL.Get_WorkflowUsers(nextRWFRecord.APPROVERWFROLEID).ToList();
            int?[] useridsInRole = nextRWFRoleUsers.Select(x => x.WORKFLOWUSERID).Distinct().ToArray();
            return useridsInRole;
        }                              
    }
}