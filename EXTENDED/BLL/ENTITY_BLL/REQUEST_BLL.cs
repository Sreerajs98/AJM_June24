/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using AJM.Utils;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class REQUEST_BLL 
    {

        public int? SaveRequest(REQUEST req , List<REQUESTDETAIL> reqDtls)
        {
            if (reqDtls.Count <= 0) throw new ApplicationException("No phase attached with request");
            if (req.WORKFLOWID == null) throw new ApplicationException("No Workflow found for this Type of Request");         
            var rwfTransList = WORKFLOWTRAN_BLL.GenerateWorkflowTransactions(req.WORKFLOWID);
            if (rwfTransList.Count <= 0)  return 0;

            int RowsAffected = 0;
            DAL_MGR session = DAL_MGR.NewSession;

            try
            {
                session.BeginTrans();

                req.APPROVALSTATUS = Approval_Statuses.ApprovalAwaited.ToString();
                req.CurrentState = RECORDSTATE.Record_Added;
                RowsAffected += REQUEST_BLL.MyBLL.Save(req, session);

                foreach(REQUESTDETAIL dtl in reqDtls)
                {
                    dtl.CurrentState = RECORDSTATE.Record_Added;
                    dtl.REQUESTID = req.ID;                   
                    RowsAffected += REQUESTDETAIL_BLL.MyBLL.Save(dtl,session);

                    PHASE ph = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(dtl.TARGETPHASECODE, dtl.TARGETPHASEREV, session);
                    ph.PROCESSINGSTATUS = ProcessingStatuses.StatusChangeApprovalAwaited.ToString();                    
                    ph.CurrentState = RECORDSTATE.Record_Updated;
                    RowsAffected += PHASE_BLL.MyBLL.Save(ph,session);

                    PHASEFININFO phfin = PHASEFININFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(dtl.TARGETPHASECODE,dtl.TARGETPHASEREV,session);
                    if(phfin == null)
                    {
                        var phaseFinInfo = PHASE_BLL.Generate_PhaseFinDetails(dtl.TARGETPHASECODE, dtl.TARGETPHASEREV);
                        RowsAffected += PHASEFININFO_BLL.MyBLL.Save(phaseFinInfo, session);
                        phfin = PHASEFININFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(dtl.TARGETPHASECODE, dtl.TARGETPHASEREV, session);
                    }

                    if (req.REQUESTEDPHASESTATUS == (int)FinanceStatuses.SC)
                        phfin.SC_REQUESTEDDATE = req.REQUESTDATE;
                    else
                        if (req.REQUESTEDPHASESTATUS == (int)FinanceStatuses.PC)
                            phfin.PC_REQUESTEDDATE = req.REQUESTDATE;
                    phfin.CurrentState = RECORDSTATE.Record_Updated;
                    PHASEFININFO_BLL.MyBLL.Save(phfin, session);
                }
               
                foreach (WORKFLOWTRAN rwfTrans in rwfTransList)
                {
                    rwfTrans.REQUESTINGSTATUS = req.APPROVALSTATUS;
                    rwfTrans.REQID = req.ID;  
                    rwfTrans.REQUESTEDPHASESTATUS = req.REQUESTEDPHASESTATUS;
                    rwfTrans.CurrentState = RECORDSTATE.Record_Added;
                    RowsAffected += WORKFLOWTRAN_BLL.MyBLL.Save(rwfTrans,session);
                }

                var rfwTrans = rwfTransList.OrderBy(i => i.APPROVALORDER).Take(1).FirstOrDefault();
                var listofusers = WORKFLOWUSER_BLL.MyBLL.DAL.Get_WorkflowUsers(rfwTrans.APPROVERWFROLEID);
                if (listofusers.Count() > 0)
                {
                    var user = Securities.BusinessLogicLayer.USER_BLL.MyBLL.DAL.SelectBy_PK(listofusers[0].WORKFLOWUSERID);
                    if (user != null)
                    {

                        REQUEST_ALERT alertInfo = new REQUEST_ALERT();
                        alertInfo.REQUESTID = req.ID;
                        var reqstr = Securities.BusinessLogicLayer.USER_BLL.MyBLL.DAL.SelectBy_PK(req.REQUESTORID);
                        alertInfo.REQUESTERNAME = reqstr.NAME;
                        //alertInfo.REQUESTERNAME = Environment.MachineName + "\\" + reqstr.NAME;
                        alertInfo.REQUESTEREMAIL = reqstr.EMAIL;
                        alertInfo.REQUESTEDSTATUS = Enum.GetName(typeof(FinanceStatuses), req.REQUESTEDPHASESTATUS);
                        alertInfo.REQUESTEDDATE = req.REQUESTDATE;
                        reqDtls.ForEach(x => alertInfo.PHASES_AFFECTED.Add(x.TARGETPHASECODE));
                        reqDtls.ForEach(x => alertInfo.JOBS_AFFECTED.Add( x.TARGETPHASECODE.Substring(0,8))); 
                        AJM_ALERTS_BLL.Notify_NextApproverRoleUsers(alertInfo, new int?[] { user.ID });
                    }
                }

                REQUEST_ALERT ReqInitiationAlert = new REQUEST_ALERT();
                ReqInitiationAlert.REQUESTID = req.ID;
                var reqstr2 = Securities.BusinessLogicLayer.USER_BLL.MyBLL.DAL.SelectBy_PK(req.REQUESTORID);
                ReqInitiationAlert.REQUESTERNAME = reqstr2.NAME;
                //ReqInitiationAlert.REQUESTERNAME = Environment.MachineName + "\\" + reqstr2.NAME;
                ReqInitiationAlert.REQUESTEREMAIL = reqstr2.EMAIL;
                ReqInitiationAlert.REQUESTEDSTATUS = Enum.GetName(typeof(FinanceStatuses), req.REQUESTEDPHASESTATUS);
                ReqInitiationAlert.REQUESTEDDATE = req.REQUESTDATE;
                reqDtls.ForEach(x => ReqInitiationAlert.PHASES_AFFECTED.Add(x.TARGETPHASECODE));
                reqDtls.ForEach(x => ReqInitiationAlert.JOBS_AFFECTED.Add(x.TARGETPHASECODE.Substring(0, 8)));
                AJM_ALERTS_BLL.Notify_RequestInitiation(ReqInitiationAlert);
                session.Commit();
            }
            catch (Exception ee)
            {
                session.Rollback();
                throw ee;

            }
            return RowsAffected;
        }
        //public int? SaveRequest(REQUEST req)
        //{
        //    int RowsAffected = 0;

        //    var rwfTransList = WORKFLOWTRAN_BLL.GenerateWorkflowTransactions(req.WORKFLOWID);
        //    if (rwfTransList.Count <= 0)
        //        return 0;

        //    DAL_MGR session = DAL_MGR.NewSession;

        //    try
        //    {
        //        session.BeginTrans();

        //        req.APPROVALSTATUS = Approval_Statuses.ApprovalAwaited.ToString();
        //        req.CurrentState = RECORDSTATE.Record_Added;
        //        RowsAffected += REQUEST_BLL.MyBLL.Save(req, session);

        //        //PHASE ph = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(req.TARGETPHASECODE);
        //        //ph.PROCESSINGSTATUS = ProcessingStatuses.FinStatusChangeAwaited.ToString();
        //        //ph.CurrentState = RECORDSTATE.Record_Updated;
        //        //RowsAffected += PHASE_BLL.MyBLL.Save(ph,session);

        //        //PHASEFININFO phfin = PHASEFININFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(req.TARGETPHASECODE);
        //        //if (req.REQUESTEDPHASESTATUS == (int)FinanceStatuses.SC)
        //        //    phfin.SC_REQUESTEDDATE = req.REQUESTDATE;
        //        //else
        //        //    if (req.REQUESTEDPHASESTATUS == (int)FinanceStatuses.PC)
        //        //        phfin.PC_REQUESTEDDATE = req.REQUESTDATE;
        //        //phfin.CurrentState = RECORDSTATE.Record_Updated;
        //        //PHASEFININFO_BLL.MyBLL.Save(phfin, session);

        //        foreach (WORKFLOWTRAN rwfTrans in rwfTransList)
        //        {
        //            rwfTrans.REQUESTINGSTATUS = req.APPROVALSTATUS;
        //            rwfTrans.REQID = req.ID;
        //            //rwfTrans.TARGETPHASECODE = req.TARGETPHASECODE;
        //            //rwfTrans.TARGETPHASEREV = req.TARGETPHASEREV;
        //            rwfTrans.REQUESTEDPHASESTATUS = req.REQUESTEDPHASESTATUS;
        //            rwfTrans.CurrentState = RECORDSTATE.Record_Added;
        //            RowsAffected += WORKFLOWTRAN_BLL.MyBLL.Save(rwfTrans,session);                   
        //        }

        //        var rfwTrans = rwfTransList.OrderBy(i => i.APPROVALORDER).Take(1).FirstOrDefault();
        //        var listofusers = WORKFLOWUSER_BLL.MyBLL.DAL.Get_WorkflowUsers(rfwTrans.APPROVERWFROLEID);
        //        if (listofusers.Count() > 0)
        //        {
        //            var user = Securities.BusinessLogicLayer.USER_BLL.MyBLL.DAL.SelectBy_PK(listofusers[0].WORKFLOWUSERID);
        //            if (user != null)
        //            {
        //                EMAILGROUP_BLL.MyBLL.NotifyUserByEmail(user.EMAIL, "Approval Request Raised Alert ");
        //            }
        //        }
        //        session.Commit();
        //    }
        //    catch (Exception ee)
        //    {
        //        session.Rollback();

        //    }
        //    return RowsAffected;
        //}
  
    }
}