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

//        // ✅ Snapshot BEFORE any Save occurs (critical for EarlierStatus correctness)
//        public Dictionary<string, int?> PrePhaseStatusIdMap { get; set; }
//        public Dictionary<string, DateTime?> PrePhaseStatusChangeMap { get; set; }
//    }

//    #endregion

//    public partial class ACTIVITYPLAN_BLL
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

//                BuildRemainingPhaseRows_Legacy(context, phaseRows);

//                phaseRows = SortPhaseRows_Legacy(phaseRows);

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

//            // Order history DESC by ID (legacy usage expects "latest" at [0])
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

//            // ✅ Snapshot BEFORE any Save occurs (this fixes "EarlierStatus" corruption)
//            ctx.PrePhaseStatusIdMap = new Dictionary<string, int?>();
//            ctx.PrePhaseStatusChangeMap = new Dictionary<string, DateTime?>();

//            foreach (PHASE p in ctx.AllPhases)
//            {
//                if (!ctx.PrePhaseStatusIdMap.ContainsKey(p.PHASECODE))
//                    ctx.PrePhaseStatusIdMap[p.PHASECODE] = p.CurrentStatusId;

//                if (!ctx.PrePhaseStatusChangeMap.ContainsKey(p.PHASECODE))
//                    ctx.PrePhaseStatusChangeMap[p.PHASECODE] = p.PHASESTATUSCHANGE;
//            }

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

//            // ✅ TS rule: do NOT send bulk email
//            if (!string.IsNullOrEmpty(status.STATUSCODE) && status.STATUSCODE.Trim().EndsWith("TS"))
//                return recipients;

//            List<EMAILGROUPPARTICIPANT> members =
//                EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL
//                    .SelectByFK_EmailGroupId(status.EMAILGROUPID);

//            recipients.AddRange(members.Where(x => x.ISACTIVE == true).Distinct());
//            return recipients;
//        }

//        #endregion

//        #region ===== ACTIVITY PROCESSING (LEGACY-CORRECT EMAIL ROWS) =====

//        private List<PhaseStatusRow> ProcessActivityPlans(
//            List<SrcActivityPlan_Dto> activityPlans,
//            ActivityContext_01_Dto ctx,
//            DAL_MGR session,
//            ref int? rowsAffected)
//        {
//            List<PhaseStatusRow> rows = new List<PhaseStatusRow>();

//            foreach (SrcActivityPlan_Dto dto in activityPlans)
//            {
//                // Legacy: "prevActivityPlan" is latest existing AP before this save
//                List<ACTIVITYPLAN> history;
//                ctx.ActivityPlansMap.TryGetValue(dto.ActivityPlan.SOURCECODE, out history);

//                ACTIVITYPLAN prevActivityPlan =
//                    (history != null && history.Count > 0) ? history[0] : null;

//                rowsAffected += SaveActivityPlanWithContext(
//                    dto.ActivitySource,
//                    dto.ActivityPlan,
//                    true,
//                    session,
//                    ctx);

//                // Build email row using legacy rules (snapshot + prevActivityPlan)
//                // NOTE: if TS status, email recipients list is empty anyway, but row-building is harmless.
//                PhaseStatusRow row =
//                    BuildUpdatedPhaseRow_Legacy(dto.ActivityPlan, prevActivityPlan, ctx);

//                if (row != null)
//                    rows.Add(row);
//            }

//            return rows;
//        }

//        /// <summary>
//        /// Restores legacy "EarlierStatus / CurrentStatus / Scheduled/Completed" logic
//        /// for phases updated in this transaction.
//        /// </summary>
//        private PhaseStatusRow BuildUpdatedPhaseRow_Legacy(
//            ACTIVITYPLAN targetPlan,
//            ACTIVITYPLAN prevActivityPlan,
//            ActivityContext_01_Dto ctx)
//        {
//            if (targetPlan == null || ctx == null)
//                return null;

//            string phaseCode = targetPlan.SOURCECODE;

//            PhaseStatusRow ar = new PhaseStatusRow();
//            ar.HighlightRed = true;
//            ar.Phase = phaseCode;
//            ar.UpdatedDate = DateTime.Now.ToString("dd/MMM/yyyy hh:mm tt");

//            // ===== EarlierStatus: use PRE-SNAPSHOT phase status (exact intent of legacy code)
//            int? preStatusId = null;
//            if (ctx.PrePhaseStatusIdMap != null)
//                ctx.PrePhaseStatusIdMap.TryGetValue(phaseCode, out preStatusId);

//            if (preStatusId.HasValue)
//            {
//                STATUSCONFIG preSt;
//                if (ctx.StatusMap != null &&
//                    ctx.StatusMap.TryGetValue(preStatusId.Value, out preSt) &&
//                    preSt != null)
//                {
//                    ar.EarlierStatus = preSt.STATUSCODE;
//                }
//            }

//            // Legacy rule: if earlier ends with IP -> scheduled date from prevActivityPlan.ACTIONDATE
//            if (!string.IsNullOrEmpty(ar.EarlierStatus))
//            {
//                bool isPlanned = ar.EarlierStatus.Trim().EndsWith("IP");
//                ar.ScheduledDate =
//                    (isPlanned && prevActivityPlan != null && prevActivityPlan.ACTIONDATE.HasValue)
//                        ? prevActivityPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy")
//                        : "";
//            }

//            // ===== CurrentStatus: from targetPlan.TARGETSTATUSID
//            if (targetPlan.TARGETSTATUSID.HasValue)
//            {
//                STATUSCONFIG ns;
//                if (ctx.StatusMap != null &&
//                    ctx.StatusMap.TryGetValue(targetPlan.TARGETSTATUSID.Value, out ns) &&
//                    ns != null)
//                {
//                    ar.CurrentStatus = ns.STATUSCODE;

//                    if (!string.IsNullOrEmpty(ar.CurrentStatus) && targetPlan.ACTIONDATE.HasValue)
//                    {
//                        bool isActual = ar.CurrentStatus.Trim().EndsWith("IC");
//                        if (isActual)
//                        {
//                            ar.CompletedDate = targetPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                        }
//                        else
//                        {
//                            bool isPlanned = ar.CurrentStatus.Trim().EndsWith("IP");
//                            if (isPlanned)
//                            {
//                                ar.ScheduledDate = targetPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                                ar.CompletedDate = "";
//                            }
//                        }
//                    }
//                }
//            }

//            return ar;
//        }

//        #endregion

//        #region ===== REMAINING PHASE ROWS (LEGACY-CORRECT) =====

//        private void BuildRemainingPhaseRows_Legacy(
//            ActivityContext_01_Dto ctx,
//            List<PhaseStatusRow> rows)
//        {
//            HashSet<string> processed = new HashSet<string>(rows.Select(x => x.Phase));

//            foreach (PHASE ph in ctx.AllPhases)
//            {
//                if (processed.Contains(ph.PHASECODE))
//                    continue;

//                PhaseStatusRow expsr = new PhaseStatusRow();
//                expsr.Phase = ph.PHASECODE;
//                expsr.HighlightRed = false;

//                // CurrentStatus: from snapshot (not mutated)
//                int? preStatusId = null;
//                if (ctx.PrePhaseStatusIdMap != null)
//                    ctx.PrePhaseStatusIdMap.TryGetValue(ph.PHASECODE, out preStatusId);

//                if (preStatusId.HasValue)
//                {
//                    STATUSCONFIG st;
//                    if (ctx.StatusMap.TryGetValue(preStatusId.Value, out st) && st != null)
//                        expsr.CurrentStatus = st.STATUSCODE;
//                }

//                // History
//                List<ACTIVITYPLAN> history;
//                ctx.ActivityPlansMap.TryGetValue(ph.PHASECODE, out history);

//                ACTIVITYPLAN lastAP = (history != null && history.Count > 0) ? history[0] : null;
//                ACTIVITYPLAN secondLast = (history != null && history.Count > 1) ? history[1] : null;

//                // Dates (legacy)
//                if (!string.IsNullOrEmpty(expsr.CurrentStatus))
//                {
//                    bool isActual = expsr.CurrentStatus.Trim().EndsWith("IC");

//                    if (isActual)
//                    {
//                        if (lastAP != null && lastAP.ACTIONDATE.HasValue)
//                            expsr.CompletedDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                    }
//                    else
//                    {
//                        bool isPlanned = expsr.CurrentStatus.Trim().EndsWith("IP");

//                        if (isPlanned)
//                        {
//                            if (lastAP != null && lastAP.ACTIONDATE.HasValue)
//                            {
//                                expsr.ScheduledDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                                expsr.CompletedDate = "";
//                            }
//                        }
//                        else
//                        {
//                            // Not IC, not IP
//                            if (lastAP != null && lastAP.ACTIONDATE.HasValue)
//                                expsr.CompletedDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                            else
//                            {
//                                DateTime? phChange = null;
//                                if (ctx.PrePhaseStatusChangeMap != null)
//                                    ctx.PrePhaseStatusChangeMap.TryGetValue(ph.PHASECODE, out phChange);

//                                if (phChange.HasValue)
//                                    expsr.CompletedDate = phChange.Value.ToString("dd/MMM/yyyy");
//                            }
//                        }
//                    }

//                    // UpdatedDate legacy
//                    if (lastAP != null && lastAP.CREATEDDATE.HasValue)
//                        expsr.UpdatedDate = lastAP.CREATEDDATE.Value.ToString("dd/MMM/yyyy hh:mm tt");
//                    else
//                    {
//                        DateTime? phChange = null;
//                        if (ctx.PrePhaseStatusChangeMap != null)
//                            ctx.PrePhaseStatusChangeMap.TryGetValue(ph.PHASECODE, out phChange);

//                        if (phChange.HasValue)
//                            expsr.UpdatedDate = phChange.Value.ToString("dd/MMM/yyyy hh:mm tt");
//                    }

//                    // EarlierStatus legacy: from second last record
//                    if (secondLast != null && secondLast.TARGETSTATUSID.HasValue)
//                    {
//                        STATUSCONFIG st2;
//                        if (ctx.StatusMap.TryGetValue(secondLast.TARGETSTATUSID.Value, out st2) && st2 != null)
//                        {
//                            expsr.EarlierStatus = st2.STATUSCODE;

//                            bool earlierIsPlanned =
//                                !string.IsNullOrEmpty(expsr.EarlierStatus) &&
//                                expsr.EarlierStatus.Trim().EndsWith("IP");

//                            if (earlierIsPlanned)
//                            {
//                                if (lastAP != null && lastAP.ACTIONDATE.HasValue)
//                                    expsr.ScheduledDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
//                            }
//                            else
//                            {
//                                if (!string.IsNullOrEmpty(expsr.CurrentStatus) &&
//                                    !expsr.CurrentStatus.Trim().EndsWith("IP"))
//                                {
//                                    expsr.ScheduledDate = "";
//                                }
//                            }
//                        }
//                    }

//                    // Legacy: if current is IP -> CompletedDate blank
//                    if (expsr.CurrentStatus.Trim().EndsWith("IP"))
//                        expsr.CompletedDate = "";
//                }
//                else
//                {
//                    // Legacy fallback when current status missing
//                    expsr.CompletedDate = "";
//                    expsr.ScheduledDate = "";
//                    expsr.UpdatedDate = "";
//                }

//                rows.Add(expsr);
//            }
//        }

//        #endregion

//        #region ===== UTILITIES =====

//        private List<PhaseStatusRow> SortPhaseRows_Legacy(List<PhaseStatusRow> rows)
//        {
//            return rows
//                .OrderBy(x =>
//                {
//                    string[] parts = (x.Phase ?? "").Split('-');

//                    int building = int.MaxValue;
//                    int phaseNo = int.MaxValue;

//                    if (parts.Length > 2)
//                        int.TryParse(parts[2], out building);

//                    if (parts.Length > 3)
//                        int.TryParse(parts[3], out phaseNo);

//                    return Tuple.Create(building, phaseNo);
//                })
//                .ToList();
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

//        #region ===== OPTIMIZED SAVE CORE (TS FIXED: no plan insert, tracking-only revision) =====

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

//            // Keep desiredStatus outside so we can decide about TS at the end
//            STATUSCONFIG desiredStatus = null;

//            ACTIVITYCONFIG cfg = ResolveActivityConfigCached(sourceInfo, plan, ctx);

//            if (cfg != null && cfg.SOURCEDESIREDSTATUS.HasValue)
//            {
//                plan.TARGETSTATUSID = cfg.SOURCEDESIREDSTATUS;

//                desiredStatus = ResolveStatusCached(cfg.SOURCEDESIREDSTATUS.Value, ctx);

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
//                    STATUSCONFIG noCfgStatus = null;
//                    if (plan.TARGETSTATUSID.HasValue)
//                        noCfgStatus = ResolveStatusCached(plan.TARGETSTATUSID.Value, ctx);

//                    NotifyNoConfigStatusChangeIfRequired(
//                        sourceInfo, plan, noCfgStatus, oldStatusId);
//                }
//            }

//            // ✅ TS: tracking-only event => DO NOT insert ACTIVITYPLAN
//            if (IsStatusCodeTS(desiredStatus))
//                return rowsAffected;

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

//            // ✅ For non-TS: normal phase status update
//            if (desiredStatus != null &&
//                desiredStatus.STATUSCODE != null &&
//                !desiredStatus.STATUSCODE.EndsWith("TS"))
//            {
//                ph.PHASESTATUS = plan.TARGETSTATUSID;
//                ph.PHASESTATUSCHANGE = plan.ACTIONDATE;
//                ph.CurrentState = RECORDSTATE.Record_Updated;
//                ph.UPDATEDBY = AppSession.SafeUserName;
//                ph.UPDATEDDATE = DateTime.Now;
//                rowsAffected += PHASE_BLL.MyBLL.Save(ph, session);
//            }
//            // ✅ TS: tracking-only revision event
//            else if (desiredStatus != null &&
//                     desiredStatus.STATUSCODE != null &&
//                     desiredStatus.STATUSCODE.EndsWith("TS"))
//            {
//                // IMPORTANT: Use one consistent BRFREV for deactivate + insert
//                int? brfRev = ctx.BrfRevisionNo;
//                if (!brfRev.HasValue)
//                    brfRev = plan.BRF_REVNO;

//                rowsAffected +=
//                    STATUSTRACKING_BLL.MyBLL.DAL.DeActiviateExistingSTifAny(
//                        plan.SOURCECODE,
//                        plan.SOURCEREV,
//                        brfRev,
//                        desiredStatus.ID,
//                        session);

//                STATUSTRACKING tr = new STATUSTRACKING();
//                tr.PHASECODE = plan.SOURCECODE;
//                tr.PHASEREV = plan.SOURCEREV;
//                tr.BRFREV = brfRev;
//                tr.ACTIONDATE = plan.ACTIONDATE;
//                tr.ACTIVITYSTATUSCODE = desiredStatus.STATUSCODE;

//                // ✅ nullable and not needed for TS
//                tr.ACTIVITYPLANID = null;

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
//            // ✅ Preserve TS rule: no alert for TS
//            if (status == null || status.EMAILGROUPID == null || status.STATUSCODE.EndsWith("TS"))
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

//        private bool IsStatusCodeTS(STATUSCONFIG status)
//        {
//            return status != null &&
//                   !string.IsNullOrEmpty(status.STATUSCODE) &&
//                   status.STATUSCODE.Trim().EndsWith("TS");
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
