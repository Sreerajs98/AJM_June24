/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using AJM.DataAccessLogic;
using AJM.Entities;
using AJM.Extended.DTOs;
using AJM.Extended.Interfaces;
using AJM.UtilityClasses;
using AJM.Utils;
using Microsoft.Data.SqlClient;
using Securities.BLL;
using System;
using System.Collections.Generic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class CHANGEHISTORY_BLL 
    {  
        private CHANGEHISTORY GenerateStatusChangeHistory(ISourceInfo SourceInfo, int? priorStatusId, int? newStatusId, DateTime changeDate, string Remarks)
        {
            CHANGEHISTORY Chng = new CHANGEHISTORY();
            Chng.CurrentState = UtilityClasses.RECORDSTATE.Record_Added;
            Chng.CREATEDDATE = DateTime.Now;
            Chng.CREATEDBY = AppSession.CurrentUser.NAME;
            Chng.PRIORSTATEID = priorStatusId;
            Chng.NEWSTATEID = newStatusId;
            Chng.STATECHANGEDATE = changeDate;
            Chng.REMARKS = Remarks;
            Chng.ISACTIVE = true;
            Chng.SOURCETYPE = SourceInfo.SourceType;
            Chng.SOURCECODE = SourceInfo.SourceCode;
            Chng.SOURCEREV = SourceInfo.SourceRev;
            return Chng;
        }
        //private ACTIVITYPLAN GenerateActivityPlan(ISourceInfo SourceInfo, int? newStatusId, int? OldStatusId, DateTime changeDate, int? RevNo, string Remarks)
        //{
        //    ACTIVITYPLAN actPlan = new ACTIVITYPLAN();
        //    actPlan.CurrentState = UtilityClasses.RECORDSTATE.Record_Added;

        //    actPlan.ACTIONDATE = changeDate;
        //    actPlan.BRF_REVNO = RevNo;
        //    actPlan.REMARKS = Remarks;           
        //    actPlan.ISACTIVE = true;
        //    actPlan.CREATEDBY = AppSession.CurrentUser.NAME;
        //    actPlan.CREATEDDATE = changeDate;
        //    actPlan.ISACTIVE = true;
        //    actPlan.SOURCETYPE = SourceInfo.SourceType; 
        //    actPlan.SOURCECODE = SourceInfo.SourceCode; 
        //    actPlan.SOURCEREV = SourceInfo.SourceRev; ;
        //    actPlan.INITIATINGDEPT = Departments.PMD.ToString();
       
        //    switch(newStatusId)
        //    {
        //        case (int)ActionStatuses.JIE:
        //            actPlan.ACTIVITYID = (int)Activities.JobEntry;
        //            actPlan.ACTIVITYACTIONID = (int)ActivityActions.Completed; break;
        //        case (int)ActionStatuses.AIC:
        //            actPlan.ACTIVITYID = (int)Activities.Approval;
        //            actPlan.ACTIVITYACTIONID = (int)ActivityActions.Completed; break;
        //        case (int)ActionStatuses.AOH:
        //            actPlan.ACTIVITYID = (int)Activities.Approval;
        //            actPlan.ACTIVITYACTIONID = (int)ActivityActions.OnHold; break;
        //        case (int)ActionStatuses.AIP:
        //            actPlan.ACTIVITYID = (int)Activities.Approval;
        //            actPlan.ACTIVITYACTIONID = (int)ActivityActions.Scheduled;
        //            actPlan.INITIATINGDEPT = Departments.ENG.ToString(); break;
        //        case (int)ActionStatuses.OFA:
        //            actPlan.ACTIVITYID = (int)Activities.Approval;
        //            actPlan.ACTIVITYACTIONID = (int)ActivityActions.Released;
        //            actPlan.INITIATINGDEPT = Departments.ENG.ToString();break;
                   
        //            break;
        //        default : return null;
        //    }
            

        //    return actPlan;
        //}

        public int? SaveStatusChange(ISourceInfo SourceInfo, string Dept, int? newStatusId, DateTime changeDate, int? BRF_RevNo, string Remarks)
        {
            int? OldStatusId = SourceInfo.CurrentStatusId;
           // ACTIVITYPLAN actPlan = GenerateActivityPlan(SourceInfo,newStatusId, OldStatusId, changeDate, BRF_RevNo, Remarks);
            CHANGEHISTORY changeHist = GenerateStatusChangeHistory(SourceInfo, OldStatusId, newStatusId, changeDate, Remarks);

            int? RowsAffected = 0;
            DAL_MGR transSession = DAL_MGR.NewSession;
            try
            {
                transSession.BeginTrans();
                
                RowsAffected += CHANGEHISTORY_BLL.MyBLL.Save(changeHist, transSession);

                //if (actPlan != null)
                //    RowsAffected += ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(SourceInfo,actPlan, transSession);

                if (SourceInfo is BUILDING)
                {
                    var bdg = SourceInfo as BUILDING;
                    bdg.BUILDINGSTATUS = newStatusId;     // InMemBuilding.BUILDINGSTATUS = Chng.STATECHANGEDATE;            
                    bdg.CurrentState = UtilityClasses.RECORDSTATE.Record_Updated;
                    RowsAffected += BUILDING_BLL.MyBLL.Save(bdg, transSession);

                    STATUSCONFIG newStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(newStatusId);
                    if (newStatus.SOURCETYPE.Contains(SourceTypes.Phase.ToString()))
                    {
                        var bdgPhases = PHASE_BLL.MyBLL.DAL.SelectBuildingActivePhases(bdg.BUILDINGCODE);
                        foreach (PHASE phz in bdgPhases)
                        {
                            phz.CurrentState = RECORDSTATE.Record_Updated;
                            phz.PHASESTATUS = newStatusId;
                            phz.PHASESTATUSCHANGE = changeDate;
                            phz.UPDATEDBY = AppSession.CurrentUser.NAME;
                            phz.UPDATEDDATE = DateTime.Now;
                            PHASE_BLL.MyBLL.Save(phz, transSession);
                            //var phaseActivityPlan = ACTIVITYPLAN_BLL.Generate_ActivityPlan(phz, Dept,(int) Activities.Misc, (int) ActivityActions.Completed, BRF_RevNo, changeDate);
                            //ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(phz, phaseActivityPlan, transSession);
                        }
                    }
                }
                else
                    if(SourceInfo is PHASE)
                    {
                        var ph = SourceInfo as PHASE;
                        ph.CurrentState = UtilityClasses.RECORDSTATE.Record_Updated;
                        ph.PHASESTATUS = newStatusId;
                        ph.PHASESTATUSCHANGE = changeDate;
                        ph.UPDATEDBY = AppSession.CurrentUser.NAME;
                        ph.UPDATEDDATE = DateTime.Now;
                        RowsAffected += PHASE_BLL.MyBLL.Save(ph, transSession);
                    }
                BSUHeader_Dto bsuHdr = new BSUHeader_Dto();
                bsuHdr.DeptCode = Dept;
                bsuHdr.BRF_RevNo = 0;

                BSUDetails_Dto bsudtl = new BSUDetails_Dto();

                bsuHdr.LineItems.Add(bsudtl);
                var getEmailRows = GenerateEmailRows(bsuHdr,"","");

                var desiredStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(newStatusId);
                if (desiredStatus.EMAILGROUPID != null)
                {
                    STATUS_ALERT alertInfo = new STATUS_ALERT();
                    alertInfo.EmailGroupId = desiredStatus.EMAILGROUPID;
                    alertInfo.NEWSTATUSID = desiredStatus.ID;
                    alertInfo.NEWSTATUS = Enum.GetName(typeof(ActionStatuses), desiredStatus.ID);
                    alertInfo.OLDSTATUS = Enum.GetName(typeof(ActionStatuses), OldStatusId);
                    alertInfo.ACTIONDATE = null;
                    alertInfo.UPDATEDBY = Environment.MachineName + "\\" + AppSession.CurrentUser.NAME;
                    alertInfo.UPDATEDATE = DateTime.Now;
                    alertInfo.TARGETSOURCE.Add(SourceInfo.SourceCode);
                   // alertInfo.STATUSCHANGER_EMAIL = AppSession.CurrentUser.EMAIL;
                    AJM_ALERTS_BLL.NotifyStatusChangeAlert(alertInfo);
                }

               // STATUSCONFIG_BLL.MyBLL.NotifyStatusChange(newStatusId, transSession);

                transSession.Commit();

                EventsBroadCaster.RaisePhaseStatusChangeEvent(SourceInfo);
            }
            catch (Exception ee)
            {
                transSession.Rollback();
            }
            return RowsAffected;          
        }

        private BSUContextHdr_Dto GenerateEmailRows(BSUHeader_Dto bsuHdr, string buildingCode, string phaseCode)
        {
           if (bsuHdr.LineItems.Count <= 0)
                    throw new ApplicationException("At least one Line Item should be available in Grid");

            List<STATUSCONFIG> stsConfigList = STATUSCONFIG_BLL.MyBLL.Select_AllActiveStatuses();

            BSUContextHdr_Dto cntxtHdr = new BSUContextHdr_Dto();
            cntxtHdr.SourceType = SourceTypes.Job.ToString();
            cntxtHdr.SourceCode = bsuHdr.LineItems[0].SourceCode.Substring(0, 8);
            cntxtHdr.BRF_Rev = JOB_BLL.MyBLL.DAL.GetJobBrfRevNoFromPhaseBuildingJobCode(cntxtHdr.SourceCode);
            cntxtHdr.DeptCode = bsuHdr.DeptCode;

            if (string.IsNullOrEmpty(phaseCode))
            {
                var allBuildings = BUILDING_BLL.MyBLL.DAL.SelectByFK_JobCode(cntxtHdr.SourceCode);
                var unchangedBuildings = allBuildings.ExceptBy(
                                                cntxtHdr.UpdatedlineItems.Select(u => u.BUILDING.BUILDINGCODE),
                                                b => b.BUILDINGCODE
                                         ).ToList();

                //BSUContextHdr_Dto cntxtHdr = new BSUContextHdr_Dto();
                foreach (BUILDING bdg in unchangedBuildings)
                {
                    BSUContextDtls_Dto ctxDtlItem = new BSUContextDtls_Dto();
                    ctxDtlItem.SourceCode = bdg.BUILDINGCODE;
                    ctxDtlItem.SourceType = SourceTypes.Building.ToString();

                    if (ctxDtlItem.SourceType == SourceTypes.Building.ToString())
                    {
                        ctxDtlItem.BUILDING = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(ctxDtlItem.SourceCode);
                        ctxDtlItem.ExistingStatusId = ctxDtlItem.BUILDING.BUILDINGSTATUS;
                        ctxDtlItem.ExistingStatusCode = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.BUILDING.BUILDINGSTATUS)?.STATUSCODE;
                    }

                    var lastAp = ACTIVITYPLAN_BLL.MyBLL.DAL.GetRecentActivityPlanStatus(ctxDtlItem.SourceCode, 1);
                    if (lastAp.TARGETSTATUSID == ctxDtlItem.ExistingStatusId)
                    {
                        ctxDtlItem.CurrentActivityPlan = lastAp;
                        ctxDtlItem.PreviousActivityPlan = ACTIVITYPLAN_BLL.MyBLL.DAL.GetRecentActivityPlanStatus(ctxDtlItem.SourceCode, 2);
                        if (ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID != null)
                        {
                            ctxDtlItem.PreviousStatusId = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.ID;
                            ctxDtlItem.PreviousStatusCode = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.STATUSCODE;
                        }
                    }
                    else
                    {
                        ctxDtlItem.CurrentActivityPlan = null;
                        ctxDtlItem.PreviousActivityPlan = lastAp;
                        if (ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID != null)
                        {
                            ctxDtlItem.PreviousStatusId = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.ID;
                            ctxDtlItem.PreviousStatusCode = stsConfigList.FirstOrDefault(item => item.ID == ctxDtlItem.PreviousActivityPlan.TARGETSTATUSID)?.STATUSCODE;
                        }
                    }
                    ctxDtlItem.IsHighlighted = false;
                    cntxtHdr.UnchangedlineItems.Add(ctxDtlItem);
                }
            }
            return cntxtHdr;
        }
        //private static void UpdateStatusAccrossPhases(ISourceInfo SourceInfo, ACTIVITYPLAN activityPlan, DAL_MGR mysession, ACTIVITYCONFIG activityConfig)
        //{
        //    BUILDING bdg = SourceInfo as BUILDING;

        //    int? srcStatus = (activityConfig == null) ? SourceInfo.CurrentStatusId : activityConfig.SOURCEDESIREDSTATUS;

        //    STATUSCONFIG newStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(srcStatus);
        //    if (newStatus.SOURCETYPE.Contains(SourceTypes.Phase.ToString()))
        //    {
        //        var bdgPhases = PHASE_BLL.MyBLL.DAL.SelectBuildingActivePhases(bdg.BUILDINGCODE);
        //        foreach (PHASE phz in bdgPhases)
        //        {
        //            var phaseActivityPlan = ACTIVITYPLAN_BLL.Generate_ActivityPlan(phz, activityPlan.INITIATINGDEPT, activityPlan.ACTIVITYID, activityPlan.ACTIVITYACTIONID, activityPlan.BRF_REVNO, activityPlan.ACTIONDATE);
        //            ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(phz, phaseActivityPlan, mysession);
        //        }
        //    }
        //    bdg.BUILDINGSTATUS = srcStatus;
        //    bdg.CurrentState = RECORDSTATE.Record_Updated;
        //    BUILDING_BLL.MyBLL.Save(bdg, mysession);
        //}
        //public int? RecordStatusChange(CHANGEHISTORY change, ACTIVITYPLAN actPlan ,  BUILDING bdg , PHASE phase )
        //{
        //    int RowsAffected = 0;
        //    DAL_MGR transSession = DAL_MGR.NewSession;
        //    try
        //    {
        //        transSession.BeginTrans();
        //        RowsAffected += CHANGEHISTORY_BLL.MyBLL.Save(change, transSession);
        //        if(phase != null)
        //           RowsAffected += PHASE_BLL.MyBLL.Save(phase, transSession);
        //        else
        //            if(bdg != null)
        //                RowsAffected += BUILDING_BLL.MyBLL.Save(bdg, transSession);

        //        if (actPlan != null)
        //            ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(actPlan, transSession);

        //        STATUSCONFIG_BLL.MyBLL.NotifyStatusChange(change.NEWSTATEID,transSession);
        //        transSession.Commit();
        //    }
        //    catch (Exception ee)
        //    {
        //        transSession.Rollback();
        //    }
        //    return RowsAffected;
        //}

    }
}