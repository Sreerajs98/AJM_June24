/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Utils;
using AJM.DataAccessLogic;
using Securities.BLL;
using AJM.Extended.DTOs;
using Utils;
using System.Linq;

namespace AJM.BusinessLogicLayer
{
    public partial class ACTIVITYPLAN_BLL
    {
        private string SafeUserName()
        {
            return (AppSession.CurrentUser != null && AppSession.CurrentUser.NAME != null)
                ? AppSession.CurrentUser.NAME
                : "NA";
        }
        private string SafeEmail()
        {
            return (AppSession.CurrentUser != null && AppSession.CurrentUser.EMAIL != null)
                ? AppSession.CurrentUser.EMAIL
                : "NA";
        }
        public int? SaveJustAtivityPlans(List<SrcActivityPlan_Dto> lstActivityPlans, List<string> buildings)
        {
            int? RowsAffected = 0;

            List<PHASE> allPhases = new List<PHASE>();
            //ACTIVITYCONFIG actConfig = new ACTIVITYCONFIG();
            List<STATUSCONFIG> StatusConfigList = STATUSCONFIG_BLL.MyBLL.DAL.Select_AllActiveStatuses();
            List<ACTIVITYPLAN> allActivityPlans = new List<ACTIVITYPLAN>();
            ACTIVITYCONFIG DesiredActivityConfig = new ACTIVITYCONFIG();
            List<EMAILGROUPPARTICIPANT> emailRecipientsList = new List<EMAILGROUPPARTICIPANT>();

            foreach (string bdgCode in buildings)
            {
                var bdgPhases = PHASE_BLL.MyBLL.DAL.SelectByFK_BuildingCode(bdgCode);
                allPhases.AddRange(bdgPhases);

                //var ac = ACTIVITYCONFIG_BLL.MyBLL.DAL.Select_All();//.Select_PhasesChangeHistory(bdgCode);
                //actConfigs.AddRange(ac);

                var allAPs = ACTIVITYPLAN_BLL.MyBLL.DAL.Get_AllPhasesActivityPlans(bdgCode);
                allActivityPlans.AddRange(allAPs);

                var anyAp = lstActivityPlans[0].ActivityPlan;
                DesiredActivityConfig = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(SourceTypes.Phase.ToString(), anyAp.ACTIVITYID, anyAp.ACTIVITYACTIONID);

                if (DesiredActivityConfig.SOURCEDESIREDSTATUS != null)
                {
                    var nsEmg = StatusConfigList.FirstOrDefault(x => x.ID == DesiredActivityConfig.SOURCEDESIREDSTATUS);
                    if (nsEmg != null)
                    {
                        List<EMAILGROUPPARTICIPANT> members = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(nsEmg.EMAILGROUPID);
                        var emailMembers = members.Where(x => x.ISACTIVE == true).Distinct().ToList();
                        emailRecipientsList.AddRange(emailMembers);
                    }
                    else
                        emailRecipientsList = new List<EMAILGROUPPARTICIPANT>();
                }
                else
                    emailRecipientsList = new List<EMAILGROUPPARTICIPANT>();
            }
            var mysession = DAL_MGR.NewSession;
            mysession.BeginTrans();
            try
            {

                List<PhaseStatusBulkEmailRow_Dto> psr = new List<PhaseStatusBulkEmailRow_Dto>();
                foreach (SrcActivityPlan_Dto itm in lstActivityPlans)
                {
                    // var recentAp = allActivityPlans.OrderByDescending(x=>x.ID).FirstOrDefault(x=>x.SOURCECODE == itm.ActivityPlan.SOURCECODE);
                    var applicableActConfig = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(SourceTypes.Phase.ToString(), itm.ActivityPlan.ACTIVITYID, itm.ActivityPlan.ACTIVITYACTIONID);
                    itm.ActivityPlan.TARGETSTATUSID = applicableActConfig.SOURCEDESIREDSTATUS;

                    var targetActivityPlan = itm.ActivityPlan;

                    ACTIVITYPLAN prevActivityPlan = allActivityPlans.Where(x => x.SOURCECODE == itm.ActivityPlan.SOURCECODE).OrderByDescending(x => x.ID).FirstOrDefault();


                    // var cs = (ActionStatuses)itm.ActivitySource.CurrentStatusId;
                    var phaseCurrentStatusId = allPhases.FirstOrDefault(x => x.PHASECODE == itm.ActivityPlan.SOURCECODE).CurrentStatusId;
                    var phaseCurrentState = StatusConfigList.FirstOrDefault(x => x.ID == phaseCurrentStatusId).STATUSCODE;

                    PhaseStatusBulkEmailRow_Dto ar = new PhaseStatusBulkEmailRow_Dto();
                    ar.HighlightRed = true;
                    ar.Phase = targetActivityPlan.SOURCECODE;
                    ar.EarlierStatus = phaseCurrentState;
                    if (!string.IsNullOrEmpty(ar.EarlierStatus))
                    {
                        bool isPlanned = ar.EarlierStatus.Trim().EndsWith("IP");
                        ar.ScheduledDate = isPlanned ? prevActivityPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy") : "";
                    }
                    ar.UpdatedDate = DateTime.Now.ToString("dd/MMM/yyyy hh:mm tt");

                    RowsAffected += SaveAtivityPlan(itm.ActivitySource, itm.ActivityPlan, true, mysession);

                    var ph = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(itm.ActivityPlan.SOURCECODE);
                    if (targetActivityPlan.TARGETSTATUSID != null)
                    {
                        var ns = StatusConfigList.FirstOrDefault(x => x.ID == targetActivityPlan.TARGETSTATUSID).STATUSCODE;
                        ar.CurrentStatus = ns;
                        bool isActual = ar.CurrentStatus.Trim().EndsWith("IC");
                        if (isActual)
                        {
                            ar.CompletedDate = isActual ? targetActivityPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy") : "";
                        }
                        else
                        {
                            bool isPlanned = ar.CurrentStatus.Trim().EndsWith("IP");
                            ar.ScheduledDate = isPlanned ? targetActivityPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy") : "";
                        }
                    }
                    psr.Add(ar);
                }

                foreach (string bdgCode in buildings)
                {

                    var AllPhases = PHASE_BLL.MyBLL.DAL.SelectByFK_BuildingCode(bdgCode, mysession);
                    foreach (PHASE ph in AllPhases)
                    {
                        if (!psr.Any(x => x.Phase == ph.PHASECODE))
                        {
                            ACTIVITYPLAN lastAP = allActivityPlans.Where(x => x.SOURCECODE == ph.PHASECODE).OrderByDescending(x => x.ID).FirstOrDefault();

                            var expsr = new PhaseStatusBulkEmailRow_Dto();
                            expsr.Phase = ph.PHASECODE;
                            expsr.CurrentStatus = StatusConfigList.FirstOrDefault(x => x.ID == ph.CurrentStatusId).STATUSCODE;
                            bool isActual = expsr.CurrentStatus.Trim().EndsWith("IC");
                            if (isActual)
                            {
                                expsr.CompletedDate = isActual ? lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy") : "";
                            }
                            else
                            {
                                bool isPlanned = expsr.CurrentStatus.Trim().EndsWith("IP");
                                if (isPlanned)
                                {
                                    if (lastAP != null)
                                    {
                                        expsr.ScheduledDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                                        expsr.CompletedDate = "";
                                    }
                                }
                                else
                                {
                                    if (lastAP != null)
                                    {
                                        expsr.CompletedDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                                    }
                                    else
                                        expsr.CompletedDate = ph.PHASESTATUSCHANGE.Value.ToString("dd/MMM/yyyy");
                                }
                            }
                            if (lastAP != null)
                            {
                                expsr.UpdatedDate = lastAP.CREATEDDATE.Value.ToString("dd/MMM/yyyy hh:mm tt");
                            }
                            else
                                expsr.UpdatedDate = ph.PHASESTATUSCHANGE.Value.ToString("dd/MMM/yyyy hh:mm tt");

                            //var LastRecord = allActivityPlans.Where(x=>x.SOURCECODE == ph.PHASECODE)
                            //                       .OrderByDescending(x => x.ID)   // order by Id descending                                                                      
                            //                       .FirstOrDefault();     
                            //if (lastAP != null)
                            //{
                            //    expsr.CompletedDate = lastAP.CREATEDDATE.Value.ToString("dd/MMM/yyyy");
                            //    if (LastRecord.TARGETSTATUSID !=null)
                            //        expsr.CurrentStatus = StatusConfigList.FirstOrDefault(x => x.ID == LastRecord.TARGETSTATUSID).STATUSCODE;
                            //}
                            //var topRecord = changeHistory.Where(x => x.SOURCECODE == ph.PHASECODE)   
                            //                .OrderByDescending(x => x.ID).ThenByDescending(x => x.SOURCEREV).FirstOrDefault();
                            var secondLastRecord = allActivityPlans.Where(x => x.SOURCECODE == ph.PHASECODE)
                                                    .OrderByDescending(x => x.ID)   // order by Id descending
                                                    .Skip(1)                        // skip the first (latest)
                                                    .FirstOrDefault();              // get the next one, or null if none
                            if (secondLastRecord != null && secondLastRecord.TARGETSTATUSID != null)
                            {
                                expsr.EarlierStatus = StatusConfigList.FirstOrDefault(x => x.ID == secondLastRecord.TARGETSTATUSID).STATUSCODE;
                                bool isPlanned = expsr.EarlierStatus.Trim().EndsWith("IP");
                                if (isPlanned)
                                    expsr.ScheduledDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                                else
                                {
                                    if (!expsr.CurrentStatus.Trim().EndsWith("IP"))
                                        expsr.ScheduledDate = "";
                                }
                            }

                            if (!string.IsNullOrEmpty(expsr.CurrentStatus))
                            {
                                if (expsr.CurrentStatus.Trim().EndsWith("IP"))
                                {
                                    expsr.CompletedDate = "";
                                }
                            }
                            else
                            {
                                expsr.CompletedDate = "";
                                expsr.ScheduledDate = "";
                                expsr.UpdatedDate = "";
                            }
                            expsr.HighlightRed = false;
                            psr.Add(expsr);
                        }
                    }
                }

                psr = psr
                        .OrderBy(x =>
                        {
                            var parts = x.Phase.Split('-');

                            int building = int.MaxValue;
                            int phaseNo = int.MaxValue;

                            if (parts.Length > 2)
                            {
                                int.TryParse(parts[2], out building);   // building number e.g. "01"
                            }

                            if (parts.Length > 3)
                            {
                                int.TryParse(parts[3], out phaseNo);    // phase number e.g. "101"
                            }

                            // Return composite key (first building, then phaseNo)
                            return Tuple.Create(building, phaseNo);
                        })
                        .ToList();

                if (emailRecipientsList.Count() > 0)
                {
                    var buildingCsv = string.Join(",", buildings);

                    string html = EmailTemplateHelper.BuildPhaseStatusEmailBody(
                                        buildingCsv,
                                        psr,
                                        SafeUserName(),
                                        SafeEmail()
                                    );
                    var mailMessage = AJM_ALERTS_BLL.PrepareBulkMailRecipients(emailRecipientsList, buildingCsv);
                    mailMessage.Subject = "AJM - " + buildingCsv + " - Status Updated";
                    mailMessage.Body = html;
                    mailMessage.IsBodyHtml = true;
                    EmailSender.SendEmail(mailMessage);
                }
                mysession.Commit();
            }
            catch (Exception ee)
            {
                mysession.Rollback();
                throw ee;
            }
            return RowsAffected;
        }

        public int GetCurrentBRF_RevNo(string SourceCode, int? SourceRev)
        {
            return DAL.GetMaxBRF_RevNo(SourceCode, SourceRev);
        }
        public int? SaveAtivityPlan(ISourceInfo SourceInfo, ACTIVITYPLAN activityPlan, bool IsBulkInitiator)
        {
            int? RowsAffected = 0;
            var mysession = DAL_MGR.NewSession;
            mysession.BeginTrans();
            try
            {
                RowsAffected += SaveAtivityPlan(SourceInfo, activityPlan, IsBulkInitiator, mysession);
                mysession.Commit();
            }
            catch (Exception ee)
            {
                mysession.Rollback();
                throw ee;
            }
            return RowsAffected;
        }

        public int? SaveAtivityPlan(ISourceInfo SourceInfo, ACTIVITYPLAN activityPlan, bool IsBulkInitiator, DAL_MGR mysession)
        {
            int? RowsAffected = 0;

            STATUSCONFIG desiredStatus = null;
            int? BrfRevNo = null;

            int? currentStatusIdPreserved = SourceInfo.CurrentStatusId;

            ACTIVITYCONFIG activityConfig = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(SourceInfo.SourceType, activityPlan.ACTIVITYID, activityPlan.ACTIVITYACTIONID);
            if (activityConfig != null)
            {

                if (activityConfig.SOURCEDESIREDSTATUS != null)
                {
                    desiredStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(activityConfig.SOURCEDESIREDSTATUS);

                    //if (activityConfig.SOURCEDESIREDSTATUS != SourceInfo.CurrentStatusId)
                    //{
                    activityPlan.TARGETSTATUSID = activityConfig.SOURCEDESIREDSTATUS;
                    if (SourceInfo is PHASE)
                    {
                        PHASE ph = SourceInfo as PHASE;
                        ph.PHASESTATUS = activityConfig.SOURCEDESIREDSTATUS;
                        ph.PHASESTATUSCHANGE = activityPlan.ACTIONDATE;
                        ph.CurrentState = RECORDSTATE.Record_Updated;
                        ph.UPDATEDBY = SafeUserName();
                        ph.UPDATEDDATE = DateTime.Now;
                        PHASE_BLL.MyBLL.Save(ph, mysession);

                        if (desiredStatus.STATUSCODE.EndsWith("TS"))
                        {
                            RowsAffected += STATUSTRACKING_BLL.MyBLL.DAL.DeActiviateExistingSTifAny(activityPlan.SOURCECODE,
                                activityPlan.SOURCEREV, activityPlan.BRF_REVNO, desiredStatus.ID, mysession);

                            STATUSTRACKING trking = new STATUSTRACKING();
                            trking.ACTIONDATE = activityPlan.ACTIONDATE;
                            trking.PHASECODE = activityPlan.SOURCECODE;
                            trking.PHASEREV = activityPlan.SOURCEREV;
                            trking.BRFREV = JOB_BLL.MyBLL.DAL.GetJobBrfRevNoFromPhaseBuildingJobCode(ph.PHASECODE);
                            trking.ACTIVITYSTATUSCODE = desiredStatus.STATUSCODE;
                            trking.ACTIONDATE = activityPlan.ACTIONDATE;
                            trking.ACTIVITYPLANID = activityPlan.ID;
                            trking.STATUSCONFIGID = desiredStatus.ID;
                            trking.CREATEDBY = AppSession.CurrentSafeUserName;
                            trking.CREATEDDATE = DateTime.Now;
                            trking.ISACTIVE = true;
                            trking.CurrentState = RECORDSTATE.Record_Added;
                            STATUSTRACKING_BLL.MyBLL.Save(trking, mysession);
                        }
                    }
                    else
                        if (SourceInfo is BUILDING)
                    {
                        UpdateStatusAccrossPhases(SourceInfo, activityPlan, mysession, activityConfig);
                    }
                    // }

                    if (!IsBulkInitiator)
                    {
                        desiredStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(activityConfig.SOURCEDESIREDSTATUS);
                        if (desiredStatus.EMAILGROUPID != null)
                        {
                            STATUS_ALERT alertInfo = new STATUS_ALERT();
                            alertInfo.EmailGroupId = desiredStatus.EMAILGROUPID;
                            alertInfo.NEWSTATUSID = activityConfig.SOURCEDESIREDSTATUS;
                            alertInfo.NEWSTATUS = Enum.GetName(typeof(ActionStatuses), activityConfig.SOURCEDESIREDSTATUS);
                            alertInfo.OLDSTATUS = Enum.GetName(typeof(ActionStatuses), currentStatusIdPreserved);
                            alertInfo.ACTIONDATE = activityPlan != null ? activityPlan.ACTIONDATE : null;
                            //    alertInfo.UPDATEDBY = Environment.MachineName + "\\" + AppSession.CurrentUser.NAME;


                            alertInfo.UPDATEDBY = Environment.MachineName + "\\" + SafeUserName();

                            alertInfo.UPDATEDATE = DateTime.Now;
                            alertInfo.TARGETSOURCE.Add(SourceInfo.SourceCode);
                            //alertInfo.STATUSCHANGER_EMAIL = AppSession.CurrentUser.EMAIL;
                            AJM_ALERTS_BLL.NotifyStatusChangeAlert(alertInfo);
                        }
                    }
                    //EMAILGROUP_BLL.MyBLL.NotifyStatusChangeAlert(SourceInfo, activityConfig.SOURCEDESIREDSTATUS);
                }
            }
            else
            {
                if (SourceInfo is BUILDING)
                {
                    UpdateStatusAccrossPhases(SourceInfo, activityPlan, mysession, activityConfig);
                }
                //else
                //    if(SourceInfo is PHASE)
                //    {
                //        PHASE ph = SourceInfo as PHASE;
                //        //ph.PHASESTATUS = activityConfig.SOURCEDESIREDSTATUS;
                //        //ph.PHASESTATUSCHANGE = activityPlan.ACTIONDATE;
                //        //ph.CurrentState = RECORDSTATE.Record_Updated;
                //        PHASE_BLL.MyBLL.Save(ph, mysession);
                //    }
                if (!IsBulkInitiator)
                {
                    desiredStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(activityPlan.TARGETSTATUSID);
                    if (desiredStatus.EMAILGROUPID != null)
                    {
                        STATUS_ALERT alertInfo = new STATUS_ALERT();
                        alertInfo.EmailGroupId = desiredStatus.EMAILGROUPID;
                        alertInfo.NEWSTATUSID = SourceInfo.CurrentStatusId;
                        alertInfo.NEWSTATUS = Enum.GetName(typeof(ActionStatuses), activityPlan.TARGETSTATUSID);
                        alertInfo.OLDSTATUS = Enum.GetName(typeof(ActionStatuses), currentStatusIdPreserved);
                        alertInfo.ACTIONDATE = activityPlan != null ? activityPlan.ACTIONDATE : null;
                        //alertInfo.UPDATEDBY = Environment.MachineName + "\\" + AppSession.CurrentUser.NAME;
                        var userName = (AppSession.CurrentUser != null && AppSession.CurrentUser.NAME != null)
                                        ? AppSession.CurrentUser.NAME
                                        : "NA";

                        alertInfo.UPDATEDBY = Environment.MachineName + "\\" + userName;

                        alertInfo.UPDATEDATE = DateTime.Now;
                        // alertInfo.PM_ENGINEEREMAIL = EMPLOOKUP_BLL.MyBLL.DAL.Get_PM_EngineerEmail(SourceInfo.SourceCode);
                        alertInfo.TARGETSOURCE.Add(SourceInfo.SourceType + " : " + SourceInfo.SourceCode);
                        // alertInfo.STATUSCHANGER_EMAIL = AppSession.CurrentUser.EMAIL;
                        AJM_ALERTS_BLL.NotifyStatusChangeAlert(alertInfo);
                    }
                }
                //EMAILGROUP_BLL.MyBLL.NotifyStatusChangeAlert(SourceInfo, SourceInfo.CurrentStatusId);
            }
            if (activityPlan != null)
            {
                activityPlan.CurrentState = RECORDSTATE.Record_Added;
                //activityPlan.CREATEDBY = AppSession.CurrentUser.NAME;

                var userName = (AppSession.CurrentUser != null && AppSession.CurrentUser.NAME != null)
                ? AppSession.CurrentUser.NAME
                : "UnknownUser";

                activityPlan.CREATEDBY = userName;

                activityPlan.CREATEDDATE = DateTime.Now;
                RowsAffected += ACTIVITYPLAN_BLL.MyBLL.Save(activityPlan, mysession);
            }
            //if (activityPlan.ACTIVITYID == (int)Activities.JobEntry)
            //{
            //    //handle revision scenarios.
            //    //activityPlan.ACTIVITYREV = ActivityMaxRev + 1;
            //    //DAL.DeActiviatePreviousActivityPlans(ActivityMaxRev, activityPlan.SOURCECODE, activityPlan.SOURCEREV, mysession);
            //    // DAL.DeActiviatePreviousActivityPlans(activityPlan.BRF_REVNO, activityPlan.SOURCECODE, activityPlan.SOURCEREV, mysession);
            //}
            return RowsAffected;
        }

        private static void UpdateStatusAccrossPhases(ISourceInfo SourceInfo, ACTIVITYPLAN activityPlan, DAL_MGR mysession, ACTIVITYCONFIG activityConfig)
        {
            BUILDING bdg = SourceInfo as BUILDING;

            int? srcStatus = (activityConfig == null) ? SourceInfo.CurrentStatusId : activityConfig.SOURCEDESIREDSTATUS;

            STATUSCONFIG newStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(srcStatus);
            if (newStatus != null && newStatus.STATUSCODE == "CAN")
            {
                var bdgPhases = PHASE_BLL.MyBLL.DAL.SelectBuildingActivePhases(bdg.BUILDINGCODE, true);

                foreach (PHASE phz in bdgPhases)
                {
                    phz.PHASESTATUS = (int)ActionStatuses.CAN;
                    phz.PHASESTATUSCHANGE = activityPlan.ACTIONDATE;
                    phz.CurrentState = RECORDSTATE.Record_Updated;
                    phz.UPDATEDBY = AppSession.CurrentUser.NAME;
                    phz.UPDATEDDATE = DateTime.Now;
                    PHASE_BLL.MyBLL.Save(phz, mysession);
                }
            }

            bdg.BUILDINGSTATUS = srcStatus;
            bdg.CurrentState = RECORDSTATE.Record_Updated;
            if (AppSession.CurrentUser != null)
                bdg.UPDATEDBY = AppSession.CurrentUser.NAME;
            bdg.UPDATEDDATE = DateTime.Now;
            BUILDING_BLL.MyBLL.Save(bdg, mysession);
        }

        public static ACTIVITYPLAN Generate_JIE_ActivityPlan(ISourceInfo SrcInfo)
        {
            return Generate_ActivityPlan(SrcInfo, Departments.PMD.ToString(), (int)Activities.JobEntry, (int)ActivityActions.Completed, 0, DateTime.Now);
        }
        public static ACTIVITYPLAN Generate_ActivityPlan(ISourceInfo SrcInfo, string Dept, int? ActivityId, int? ActivityActionId, int? BRF_RevNo, DateTime? changeDate)
        {
            ACTIVITYPLAN pln = new ACTIVITYPLAN();
            pln.CurrentState = RECORDSTATE.Record_Added;
            pln.CREATEDBY = AppSession.CurrentUser.NAME;
            pln.CREATEDDATE = DateTime.Now;
            pln.INITIATINGDEPT = Dept;

            pln.ACTIVITYID = ActivityId;
            pln.ACTIVITYACTIONID = ActivityActionId;
            pln.ACTIONDATE = changeDate;
            pln.BRF_REVNO = BRF_RevNo;

            pln.SOURCETYPE = SrcInfo.SourceType;
            pln.SOURCECODE = SrcInfo.SourceCode;
            pln.SOURCEREV = SrcInfo.SourceRev;
            pln.ISACTIVE = true;

            switch (ActivityId)
            {
                case (int)Activities.JobEntry: pln.TARGETSTATUSID = (int)ActionStatuses.JIE; break;
                default: break;
            }
            // pln.ACTIVITYID = (int)Activities.JobEntry;
            // pln.ACTIVITYACTIONID = (int)ActivityActions.Completed;
            // pln.ACTIONDATE = DateTime.Now;
            // pln.BRF_REVNO = 0;
            return pln;
        }


    }
}