//using AJM.DataAccessLogic;
//using AJM.Entities;
//using AJM.Extended.DTOs;
//using AJM.UtilityClasses;
//using AJM.Utils;
//using Securities.BLL;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using Utils;

//namespace AJM.BusinessLogicLayer
//{
//    #region ===== CONTEXT DTO =====

//    public class ActivityContext_01_Dto
//    {
//        public List<STATUSCONFIG> StatusList { get; set; }
//        public List<PHASE> AllPhases { get; set; }

//        public Dictionary<int, STATUSCONFIG> StatusMap { get; set; }
//        public Dictionary<string, PHASE> PhaseMap { get; set; }

//        public Dictionary<string, List<ACTIVITYPLAN>> ActivityPlansByPhase { get; set; }
//        public Dictionary<string, List<ACTIVITYPLAN>> ActivityPlansMap { get; set; }

//        // Cache: SourceType|ActivityId|ActionId -> ACTIVITYCONFIG
//        public Dictionary<string, ACTIVITYCONFIG> ActivityConfigMap { get; set; }

//        public List<EMAILGROUPPARTICIPANT> EmailRecipients { get; set; }

//        // One BRF revision for whole job/building
//        public int? BrfRevisionNo { get; set; }
//    }

//    #endregion

//    public  partial class ACTIVITYPLAN_BLL
//    {
//        #region ===== PUBLIC API =====

//        public int? SaveJustAtivityPlans2(
//            List<SrcActivityPlan_Dto> lstActivityPlans,
//            List<string> buildings)
//        {
//            int? rowsAffected = 0;

//            ActivityContext_01_Dto context = LoadContext(lstActivityPlans, buildings);

//            DAL_MGR session = DAL_MGR.NewSession;
//            session.BeginTrans();

//            try
//            {
//                List<PhaseStatusRow> phaseRows =
//                    ProcessActivityPlans(lstActivityPlans, context, session, ref rowsAffected);

//                BuildRemainingPhaseRows(context, phaseRows);

//                phaseRows = SortPhaseRows(phaseRows);

//                SendEmailIfRequired(buildings, phaseRows, context.EmailRecipients);

//                session.Commit();
//                return rowsAffected;
//            }
//            catch
//            {
//                session.Rollback();
//                throw;
//            }
//        }

//        #endregion

//        #region ===== CONTEXT LOADING =====

//        private ActivityContext_01_Dto LoadContext(
//            List<SrcActivityPlan_Dto> activityPlans,
//            List<string> buildings)
//        {
//            ActivityContext_01_Dto ctx = new ActivityContext_01_Dto();

//            ctx.StatusList = STATUSCONFIG_BLL.MyBLL.DAL.Select_AllActiveStatuses();
//            ctx.AllPhases = new List<PHASE>();
//            ctx.ActivityPlansByPhase = new Dictionary<string, List<ACTIVITYPLAN>>();
//            ctx.ActivityConfigMap = new Dictionary<string, ACTIVITYCONFIG>();

//            foreach (string building in buildings)
//            {
//                ctx.AllPhases.AddRange(
//                    PHASE_BLL.MyBLL.DAL.SelectByFK_BuildingCode(building));

//                foreach (ACTIVITYPLAN ap in
//                    ACTIVITYPLAN_BLL.MyBLL.DAL.Get_AllPhasesActivityPlans(building))
//                {
//                    List<ACTIVITYPLAN> list;
//                    if (!ctx.ActivityPlansByPhase.TryGetValue(ap.SOURCECODE, out list))
//                    {
//                        list = new List<ACTIVITYPLAN>();
//                        ctx.ActivityPlansByPhase[ap.SOURCECODE] = list;
//                    }
//                    list.Add(ap);
//                }
//            }

//            foreach (string key in ctx.ActivityPlansByPhase.Keys.ToList())
//            {
//                ctx.ActivityPlansByPhase[key] =
//                    ctx.ActivityPlansByPhase[key]
//                        .OrderByDescending(x => x.ID.GetValueOrDefault())
//                        .ToList();
//            }

//            ctx.StatusMap = ctx.StatusList
//                .Where(s => s.ID.HasValue)
//                .GroupBy(s => s.ID.Value)
//                .ToDictionary(g => g.Key, g => g.First());

//            ctx.PhaseMap = ctx.AllPhases.ToDictionary(x => x.PHASECODE);
//            ctx.ActivityPlansMap = ctx.ActivityPlansByPhase;

//            ctx.EmailRecipients =
//                ResolveEmailRecipients(activityPlans, ctx.StatusList);

//            // BRF revision – one per job/building
//            PHASE anyPhase = ctx.AllPhases.FirstOrDefault();
//            if (anyPhase != null)
//            {
//                ctx.BrfRevisionNo =
//                    JOB_BLL.MyBLL.DAL
//                        .GetJobBrfRevNoFromPhaseBuildingJobCode(anyPhase.PHASECODE);
//            }

//            return ctx;
//        }

//        #endregion

//        #region ===== EMAIL RECIPIENTS =====

//        private List<EMAILGROUPPARTICIPANT> ResolveEmailRecipients(
//            List<SrcActivityPlan_Dto> activityPlans,
//            List<STATUSCONFIG> statuses)
//        {
//            List<EMAILGROUPPARTICIPANT> recipients = new List<EMAILGROUPPARTICIPANT>();

//            if (activityPlans == null || activityPlans.Count == 0)
//                return recipients;

//            ACTIVITYPLAN ap = activityPlans[0].ActivityPlan;

//            ACTIVITYCONFIG cfg =
//                ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(
//                    SourceTypes.Phase.ToString(),
//                    ap.ACTIVITYID,
//                    ap.ACTIVITYACTIONID);

//            if (cfg == null || cfg.SOURCEDESIREDSTATUS == null)
//                return recipients;

//            STATUSCONFIG status =
//                statuses.FirstOrDefault(x => x.ID == cfg.SOURCEDESIREDSTATUS);

//            if (status == null)
//                return recipients;

//            List<EMAILGROUPPARTICIPANT> members =
//                EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL
//                    .SelectByFK_EmailGroupId(status.EMAILGROUPID);

//            recipients.AddRange(members.Where(x => x.ISACTIVE==true).Distinct());
//            return recipients;
//        }

//        #endregion

//        #region ===== ACTIVITY PROCESSING =====

//        private List<PhaseStatusRow> ProcessActivityPlans(
//            List<SrcActivityPlan_Dto> activityPlans,
//            ActivityContext_01_Dto ctx,
//            DAL_MGR session,
//            ref int? rowsAffected)
//        {
//            List<PhaseStatusRow> rows = new List<PhaseStatusRow>();

//            foreach (SrcActivityPlan_Dto dto in activityPlans)
//            {
//                rowsAffected += SaveActivityPlanWithContext(
//                    dto.ActivitySource,
//                    dto.ActivityPlan,
//                    true,
//                    session,
//                    ctx);

//                PhaseStatusRow row =
//                    BuildUpdatedPhaseRow(dto.ActivityPlan, ctx);

//                if (row != null)
//                    rows.Add(row);
//            }

//            return rows;
//        }

//        private PhaseStatusRow BuildUpdatedPhaseRow(
//            ACTIVITYPLAN plan,
//            ActivityContext_01_Dto ctx)
//        {
//            PHASE phase;
//            ctx.PhaseMap.TryGetValue(plan.SOURCECODE, out phase);

//            if (phase == null)
//                return null;

//            PhaseStatusRow row = new PhaseStatusRow();
//            row.Phase = plan.SOURCECODE;
//            row.HighlightRed = true;
//            row.UpdatedDate = DateTime.Now.ToString("dd/MMM/yyyy hh:mm tt");

//            STATUSCONFIG oldStatus = null;
//            if (phase.CurrentStatusId.HasValue)
//                ctx.StatusMap.TryGetValue(phase.CurrentStatusId.Value, out oldStatus);

//            if (oldStatus != null)
//            {
//                row.EarlierStatus = oldStatus.STATUSCODE;
//                ApplyStatusDates(row, plan, oldStatus.STATUSCODE);
//            }

//            if (plan.TARGETSTATUSID.HasValue)
//            {
//                STATUSCONFIG newStatus;
//                ctx.StatusMap.TryGetValue(plan.TARGETSTATUSID.Value, out newStatus);

//                if (newStatus != null)
//                {
//                    row.CurrentStatus = newStatus.STATUSCODE;
//                    ApplyStatusDates(row, plan, newStatus.STATUSCODE);
//                }
//            }

//            return row;
//        }

//        private void ApplyStatusDates(
//            PhaseStatusRow row,
//            ACTIVITYPLAN plan,
//            string statusCode)
//        {
//            if (string.IsNullOrWhiteSpace(statusCode) || !plan.ACTIONDATE.HasValue)
//                return;

//            if (statusCode.EndsWith("IC"))
//            {
//                row.CompletedDate = plan.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                row.ScheduledDate = "";
//            }
//            else if (statusCode.EndsWith("IP"))
//            {
//                row.ScheduledDate = plan.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                row.CompletedDate = "";
//            }
//        }

//        #endregion

//        #region ===== REMAINING PHASE ROWS =====

//        private void BuildRemainingPhaseRows(
//            ActivityContext_01_Dto ctx,
//            List<PhaseStatusRow> rows)
//        {
//            HashSet<string> processed =
//                new HashSet<string>(rows.Select(x => x.Phase));

//            foreach (PHASE ph in ctx.AllPhases)
//            {
//                if (processed.Contains(ph.PHASECODE))
//                    continue;

//                PhaseStatusRow row = new PhaseStatusRow();
//                row.Phase = ph.PHASECODE;
//                row.HighlightRed = false;

//                STATUSCONFIG st = null;
//                if (ph.CurrentStatusId.HasValue)
//                    ctx.StatusMap.TryGetValue(ph.CurrentStatusId.Value, out st);

//                if (st != null)
//                    row.CurrentStatus = st.STATUSCODE;

//                rows.Add(row);
//            }
//        }

//        #endregion

//        #region ===== UTILITIES =====

//        private List<PhaseStatusRow> SortPhaseRows(List<PhaseStatusRow> rows)
//        {
//            // Keeping your original sorting logic would require parsing Phase string.
//            // If you still want that exact sort, replace this with your parsing version.
//            return rows.OrderBy(x => x.Phase).ToList();
//        }

//        private void SendEmailIfRequired(
//            List<string> buildings,
//            List<PhaseStatusRow> rows,
//            List<EMAILGROUPPARTICIPANT> recipients)
//        {
//            if (recipients == null || recipients.Count == 0)
//                return;

//            string buildingCsv = string.Join(",", buildings);

//            string html =
//                EmailTemplateHelper.BuildPhaseStatusEmailBody(
//                    buildingCsv,
//                    rows,
//                    AppSession.SafeUserName,
//                    AppSession.SafeEmail);

//            var msg =
//                AJM_ALERTS_BLL.PrepareBulkMailRecipients(recipients, buildingCsv);

//            msg.Subject = "AJM - " + buildingCsv + " - Status Updated";
//            msg.Body = html;
//            msg.IsBodyHtml = true;

//            EmailSender.SendEmail(msg);
//        }

//        #endregion

//        #region ===== OPTIMIZED SAVE CORE =====

//        private int? SaveActivityPlanWithContext(
//            ISourceInfo sourceInfo,
//            ACTIVITYPLAN plan,
//            bool isBulkInitiator,
//            DAL_MGR session,
//            ActivityContext_01_Dto ctx)
//        {
//            int? rowsAffected = 0;
//            if (sourceInfo == null || plan == null)
//                return 0;

//            int? oldStatusId = sourceInfo.CurrentStatusId;

//            ACTIVITYCONFIG cfg = ResolveActivityConfigCached(sourceInfo, plan, ctx);

//            if (cfg != null && cfg.SOURCEDESIREDSTATUS.HasValue)
//            {
//                plan.TARGETSTATUSID = cfg.SOURCEDESIREDSTATUS;

//                STATUSCONFIG desiredStatus = ResolveStatusCached(cfg.SOURCEDESIREDSTATUS.Value, ctx);

//                if (sourceInfo is PHASE)
//                {
//                    PHASE ph = (PHASE)sourceInfo;
//                    rowsAffected += UpdatePhaseAndOptionalTracking(
//                        ph, plan, desiredStatus, session, ctx);
//                }
//                else if (sourceInfo is BUILDING)
//                {
//                    UpdateStatusAccrossPhases2(sourceInfo, plan, session, cfg);
//                }

//                if (!isBulkInitiator)
//                    NotifyStatusChangeIfRequired(
//                        sourceInfo, plan, desiredStatus, oldStatusId);
//            }
//            else
//            {
//                if (sourceInfo is BUILDING)
//                    UpdateStatusAccrossPhases2(sourceInfo, plan, session, cfg);

//                if (!isBulkInitiator)
//                {
//                    STATUSCONFIG desiredStatus = null;
//                    if (plan.TARGETSTATUSID.HasValue)
//                        desiredStatus = ResolveStatusCached(plan.TARGETSTATUSID.Value, ctx);

//                    NotifyNoConfigStatusChangeIfRequired(
//                        sourceInfo, plan, desiredStatus, oldStatusId);
//                }
//            }

//            plan.CurrentState = RECORDSTATE.Record_Added;
//            plan.CREATEDBY = AppSession.SafeUserName;
//            plan.CREATEDDATE = DateTime.Now;

//            rowsAffected += ACTIVITYPLAN_BLL.MyBLL.Save(plan, session);
//            return rowsAffected;
//        }

//        private ACTIVITYCONFIG ResolveActivityConfigCached(
//            ISourceInfo sourceInfo,
//            ACTIVITYPLAN plan,
//            ActivityContext_01_Dto ctx)
//        {
//            if (ctx.ActivityConfigMap == null)
//                ctx.ActivityConfigMap = new Dictionary<string, ACTIVITYCONFIG>();

//            string key =
//                sourceInfo.SourceType + "|" +
//                plan.ACTIVITYID + "|" +
//                plan.ACTIVITYACTIONID;

//            ACTIVITYCONFIG cfg;
//            if (ctx.ActivityConfigMap.TryGetValue(key, out cfg))
//                return cfg;

//            cfg = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(
//                sourceInfo.SourceType,
//                plan.ACTIVITYID,
//                plan.ACTIVITYACTIONID);

//            ctx.ActivityConfigMap[key] = cfg;
//            return cfg;
//        }

//        private STATUSCONFIG ResolveStatusCached(int statusId, ActivityContext_01_Dto ctx)
//        {
//            if (ctx == null || ctx.StatusMap == null)
//                return null;

//            STATUSCONFIG status;
//            ctx.StatusMap.TryGetValue(statusId, out status);
//            return status;
//        }

//        private int? UpdatePhaseAndOptionalTracking(
//            PHASE ph,
//            ACTIVITYPLAN plan,
//            STATUSCONFIG desiredStatus,
//            DAL_MGR session,
//            ActivityContext_01_Dto ctx)
//        {
//            int? rowsAffected = 0;

//            ph.PHASESTATUS = plan.TARGETSTATUSID;
//            ph.PHASESTATUSCHANGE = plan.ACTIONDATE;
//            ph.CurrentState = RECORDSTATE.Record_Updated;
//            ph.UPDATEDBY = AppSession.SafeUserName;
//            ph.UPDATEDDATE = DateTime.Now;

//            PHASE_BLL.MyBLL.Save(ph, session);

//            if (desiredStatus != null &&
//                desiredStatus.STATUSCODE != null &&
//                desiredStatus.STATUSCODE.EndsWith("TS"))
//            {
//                rowsAffected +=
//                    STATUSTRACKING_BLL.MyBLL.DAL.DeActiviateExistingSTifAny(
//                        plan.SOURCECODE,
//                        plan.SOURCEREV,
//                        plan.BRF_REVNO,
//                        desiredStatus.ID,
//                        session);

//                STATUSTRACKING tr = new STATUSTRACKING();
//                tr.PHASECODE = plan.SOURCECODE;
//                tr.PHASEREV = plan.SOURCEREV;
//                tr.BRFREV = ctx.BrfRevisionNo;
//                tr.ACTIONDATE = plan.ACTIONDATE;
//                tr.ACTIVITYSTATUSCODE = desiredStatus.STATUSCODE;
//                tr.ACTIVITYPLANID = plan.ID;
//                tr.STATUSCONFIGID = desiredStatus.ID;
//                tr.CREATEDBY = AppSession.CurrentSafeUserName;
//                tr.CREATEDDATE = DateTime.Now;
//                tr.ISACTIVE = true;
//                tr.CurrentState = RECORDSTATE.Record_Added;

//                STATUSTRACKING_BLL.MyBLL.Save(tr, session);
//            }

//            return rowsAffected;
//        }

//        private void NotifyStatusChangeIfRequired(
//            ISourceInfo sourceInfo,
//            ACTIVITYPLAN plan,
//            STATUSCONFIG status,
//            int? oldStatusId)
//        {
//            if (status == null || status.EMAILGROUPID == null)
//                return;

//            STATUS_ALERT alert = new STATUS_ALERT();
//            alert.EmailGroupId = status.EMAILGROUPID;
//            alert.NEWSTATUSID = plan.TARGETSTATUSID;
//            alert.NEWSTATUS = Enum.GetName(typeof(ActionStatuses), plan.TARGETSTATUSID);
//            alert.OLDSTATUS = Enum.GetName(typeof(ActionStatuses), oldStatusId);
//            alert.ACTIONDATE = plan.ACTIONDATE;
//            alert.UPDATEDBY = Environment.MachineName + "\\" + AppSession.SafeUserName;
//            alert.UPDATEDATE = DateTime.Now;
//            alert.TARGETSOURCE.Add(sourceInfo.SourceCode);

//            AJM_ALERTS_BLL.NotifyStatusChangeAlert(alert);
//        }

//        private void NotifyNoConfigStatusChangeIfRequired(
//            ISourceInfo sourceInfo,
//            ACTIVITYPLAN plan,
//            STATUSCONFIG status,
//            int? oldStatusId)
//        {
//            if (status == null || status.EMAILGROUPID == null)
//                return;

//            STATUS_ALERT alert = new STATUS_ALERT();
//            alert.EmailGroupId = status.EMAILGROUPID;
//            alert.NEWSTATUSID = sourceInfo.CurrentStatusId;
//            alert.NEWSTATUS = Enum.GetName(typeof(ActionStatuses), plan.TARGETSTATUSID);
//            alert.OLDSTATUS = Enum.GetName(typeof(ActionStatuses), oldStatusId);
//            alert.ACTIONDATE = plan.ACTIONDATE;
//            alert.UPDATEDBY = Environment.MachineName + "\\" + AppSession.SafeUserName;
//            alert.UPDATEDATE = DateTime.Now;
//            alert.TARGETSOURCE.Add(
//                sourceInfo.SourceType + " : " + sourceInfo.SourceCode);

//            AJM_ALERTS_BLL.NotifyStatusChangeAlert(alert);
//        }

//        #endregion

//        #region ===== BUILDING STATUS UPDATE (ADDED) =====

//        private static void UpdateStatusAccrossPhases2(
//            ISourceInfo SourceInfo,
//            ACTIVITYPLAN activityPlan,
//            DAL_MGR mysession,
//            ACTIVITYCONFIG activityConfig)
//        {
//            BUILDING bdg = SourceInfo as BUILDING;
//            if (bdg == null)
//                return;

//            int? srcStatus = (activityConfig == null)
//                ? SourceInfo.CurrentStatusId
//                : activityConfig.SOURCEDESIREDSTATUS;

//            if (!srcStatus.HasValue)
//                return;

//            STATUSCONFIG newStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(srcStatus);
//            if (newStatus != null &&
//                newStatus.SOURCETYPE != null &&
//                newStatus.SOURCETYPE.Contains(SourceTypes.Phase.ToString()))
//            {
//                // This is commented as per Iqbal requirements.
//                // var bdgPhases = PHASE_BLL.MyBLL.DAL.SelectBuildingActivePhases(bdg.BUILDINGCODE);
//                // foreach (PHASE phz in bdgPhases)
//                // {
//                //     var phaseActivityPlan = ACTIVITYPLAN_BLL.Generate_ActivityPlan(
//                //         phz,
//                //         activityPlan.INITIATINGDEPT,
//                //         activityPlan.ACTIVITYID,
//                //         activityPlan.ACTIVITYACTIONID,
//                //         activityPlan.BRF_REVNO,
//                //         activityPlan.ACTIONDATE);
//                //
//                //     ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(phz, phaseActivityPlan, mysession);
//                // }
//            }

//            bdg.BUILDINGSTATUS = srcStatus;
//            bdg.CurrentState = RECORDSTATE.Record_Updated;

//            if (AppSession.CurrentUser != null)
//                bdg.UPDATEDBY = AppSession.CurrentUser.NAME;

//            bdg.UPDATEDDATE = DateTime.Now;
//            BUILDING_BLL.MyBLL.Save(bdg, mysession);
//        }

//        #endregion
//    }
//}
