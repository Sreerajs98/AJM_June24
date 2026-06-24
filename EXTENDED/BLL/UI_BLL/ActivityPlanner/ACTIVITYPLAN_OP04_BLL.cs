using AJM.DataAccessLogic;
using AJM.Entities;
using AJM.Extended.DTOs;
using AJM.UtilityClasses;
using AJM.Utils;
using Securities.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using Utils;
using AJM.Extended.Utils;

namespace AJM.BusinessLogicLayer
{
    public partial class ACTIVITYPLAN_BLL
    {
        #region ===== STATUS SUFFIX CONSTANTS (Domain Meaning) =====

        // Provided meanings:
        // TS = Tentative Schedule (tracking-only event)
        // IP = InProgress
        // IC = IsComplete
        private const string STATUS_SUFFIX_TENTATIVE_SCHEDULE = "TS";
        private const string STATUS_SUFFIX_IN_PROGRESS = "IP";
        private const string STATUS_SUFFIX_IS_COMPLETE = "IC";

        #endregion

        #region ===== PUBLIC API =====

        /// <summary>
        /// Bulk save activity plans across buildings. Preserves legacy email/status rules.
        /// </summary>
        public int? SaveBulkPhaseActivityPlans(
            List<SrcActivityPlan_Dto> activityPlans,
            List<string> buildings)
        {
            int? rowsAffected = 0;

            BulkActivityContextDto context = BuildBulkContext(activityPlans, buildings);

            DAL_MGR session = DAL_MGR.NewSession;
            session.BeginTrans();

            try
            {
                List<PhaseStatusBulkEmailRow_Dto> emailRows =
                    SavePlansAndBuildChangedRows(activityPlans, context, session, ref rowsAffected);

                BuildUnchangedPhaseEmailRows(context, emailRows);

                emailRows = SortEmailRows_Legacy(emailRows);

                SendBulkStatusUpdateEmailIfRequired(buildings, emailRows, context.EmailRecipients);

                session.Commit();
                return rowsAffected;
            }
            catch
            {
                session.Rollback();
                throw;
            }
        }

        // Backward compatible wrapper (keeps your current external call sites intact)
        public int? SaveJustAtivityPlans2(List<SrcActivityPlan_Dto> lstActivityPlans, List<string> buildings)
        {
            return SaveBulkPhaseActivityPlans(lstActivityPlans, buildings);
        }

        #endregion

        #region ===== CONTEXT BUILDING (Split for readability) =====

        private BulkActivityContextDto BuildBulkContext(
            List<SrcActivityPlan_Dto> activityPlans,
            List<string> buildings)
        {
            BulkActivityContextDto ctx = new BulkActivityContextDto();

            ctx.StatusList = STATUSCONFIG_BLL.MyBLL.DAL.Select_AllActiveStatuses();
            ctx.AllPhases = new List<PHASE>();
            ctx.ActivityPlansByPhase = new Dictionary<string, List<ACTIVITYPLAN>>();
            ctx.ActivityConfigCache = new Dictionary<string, ACTIVITYCONFIG>();

            LoadPhasesAndActivityPlanHistory(ctx, buildings);
            BuildLookupMaps(ctx);
            BuildPhaseSnapshots(ctx);
            ctx.EmailRecipients = ResolveBulkEmailRecipients(activityPlans, ctx.StatusList);

            ResolveBrfRevision(ctx);

            return ctx;
        }

        private void LoadPhasesAndActivityPlanHistory(BulkActivityContextDto ctx, List<string> buildings)
        {
            foreach (string building in buildings)
            {
                ctx.AllPhases.AddRange(
                    PHASE_BLL.MyBLL.DAL.SelectByFK_BuildingCode(building));

                foreach (ACTIVITYPLAN ap in ACTIVITYPLAN_BLL.MyBLL.DAL.Get_AllPhasesActivityPlans(building))
                {
                    List<ACTIVITYPLAN> list;
                    if (!ctx.ActivityPlansByPhase.TryGetValue(ap.SOURCECODE, out list))
                    {
                        list = new List<ACTIVITYPLAN>();
                        ctx.ActivityPlansByPhase[ap.SOURCECODE] = list;
                    }
                    list.Add(ap);
                }
            }

            // Ensure legacy expectation: latest at index 0 (DESC by ID)
            foreach (string key in ctx.ActivityPlansByPhase.Keys.ToList())
            {
                ctx.ActivityPlansByPhase[key] =
                    ctx.ActivityPlansByPhase[key]
                        .OrderByDescending(x => x.ID.GetValueOrDefault())
                        .ToList();
            }
        }

        private void BuildLookupMaps(BulkActivityContextDto ctx)
        {
            ctx.StatusById = ctx.StatusList
                .Where(s => s.ID.HasValue)
                .GroupBy(s => s.ID.Value)
                .ToDictionary(g => g.Key, g => g.First());

            ctx.PhaseByCode = ctx.AllPhases.ToDictionary(x => x.PHASECODE);
        }

        private void BuildPhaseSnapshots(BulkActivityContextDto ctx)
        {
            ctx.PrePhaseStatusIdByPhaseCode = new Dictionary<string, int?>();
            ctx.PrePhaseStatusChangeByPhaseCode = new Dictionary<string, DateTime?>();

            foreach (PHASE p in ctx.AllPhases)
            {
                if (!ctx.PrePhaseStatusIdByPhaseCode.ContainsKey(p.PHASECODE))
                    ctx.PrePhaseStatusIdByPhaseCode[p.PHASECODE] = p.CurrentStatusId;

                if (!ctx.PrePhaseStatusChangeByPhaseCode.ContainsKey(p.PHASECODE))
                    ctx.PrePhaseStatusChangeByPhaseCode[p.PHASECODE] = p.PHASESTATUSCHANGE;
            }
        }

        private void ResolveBrfRevision(BulkActivityContextDto ctx)
        {
            PHASE anyPhase = ctx.AllPhases.FirstOrDefault();
            if (anyPhase == null)
                return;

            ctx.BrfRevisionNo =
                JOB_BLL.MyBLL.DAL.GetJobBrfRevNoFromPhaseBuildingJobCode(anyPhase.PHASECODE);
        }

        #endregion

        #region ===== EMAIL RECIPIENTS =====

        private List<EMAILGROUPPARTICIPANT> ResolveBulkEmailRecipients(
            List<SrcActivityPlan_Dto> activityPlans,
            List<STATUSCONFIG> statuses)
        {
            List<EMAILGROUPPARTICIPANT> recipients = new List<EMAILGROUPPARTICIPANT>();

            if (activityPlans == null || activityPlans.Count == 0)
                return recipients;

            ACTIVITYPLAN firstPlan = activityPlans[0].ActivityPlan;

            ACTIVITYCONFIG cfg =
                ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(
                    SourceTypes.Phase.ToString(),
                    firstPlan.ACTIVITYID,
                    firstPlan.ACTIVITYACTIONID);

            if (cfg == null || cfg.SOURCEDESIREDSTATUS == null)
                return recipients;

            STATUSCONFIG status =
                statuses.FirstOrDefault(x => x.ID == cfg.SOURCEDESIREDSTATUS);

            if (status == null)
                return recipients;

            // TS rule: do NOT send bulk email
            if (BulkEmailStatusHelpers.EndsWithSuffix(status.STATUSCODE, BulkEmailStatusHelpers.STATUS_SUFFIX_TENTATIVE_SCHEDULE))
                return recipients;

            List<EMAILGROUPPARTICIPANT> members =
                EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(status.EMAILGROUPID);

            recipients.AddRange(members.Where(x => x.ISACTIVE == true).Distinct());
            return recipients;
        }

        #endregion

        #region ===== SAVE + EMAIL ROW BUILDING =====

        private List<PhaseStatusBulkEmailRow_Dto> SavePlansAndBuildChangedRows(
            List<SrcActivityPlan_Dto> activityPlans,
            BulkActivityContextDto ctx,
            DAL_MGR session,
            ref int? rowsAffected)
        {
            List<PhaseStatusBulkEmailRow_Dto> rows = new List<PhaseStatusBulkEmailRow_Dto>();

            foreach (SrcActivityPlan_Dto dto in activityPlans)
            {
                // Legacy: prevActivityPlan = latest AP before save (history is DESC)
                ACTIVITYPLAN prevActivityPlan = GetLatestActivityPlan(dto.ActivityPlan.SOURCECODE, ctx);

                rowsAffected += SaveActivityPlanWithContext(
                    dto.ActivitySource,
                    dto.ActivityPlan,
                    true,
                    session,
                    ctx);

                PhaseStatusBulkEmailRow_Dto row =
                    BuildChangedPhaseEmailRow_Legacy(dto.ActivityPlan, prevActivityPlan, ctx);

                if (row != null)
                    rows.Add(row);
            }

            return rows;
        }

        private ACTIVITYPLAN GetLatestActivityPlan(string phaseCode, BulkActivityContextDto ctx)
        {
            List<ACTIVITYPLAN> history;
            if (!ctx.ActivityPlansByPhase.TryGetValue(phaseCode, out history))
                return null;

            return (history != null && history.Count > 0) ? history[0] : null;
        }

        /// <summary>
        /// Legacy-correct email row for a phase changed in this transaction.
        /// </summary>
        private PhaseStatusBulkEmailRow_Dto BuildChangedPhaseEmailRow_Legacy(
            ACTIVITYPLAN targetPlan,
            ACTIVITYPLAN prevActivityPlan,
            BulkActivityContextDto ctx)
        {
            if (targetPlan == null || ctx == null)
                return null;

            string phaseCode = targetPlan.SOURCECODE;

            PhaseStatusBulkEmailRow_Dto row = new PhaseStatusBulkEmailRow_Dto();
            row.HighlightRed = true;
            row.Phase = phaseCode;
            row.UpdatedDate = DateTime.Now.ToString("dd/MMM/yyyy hh:mm tt");

            // EarlierStatus = snapshot status before save
            int? preStatusId = BulkEmailStatusHelpers.GetPrePhaseStatusId(phaseCode, ctx);
            if (preStatusId.HasValue)
            {
                STATUSCONFIG preStatus = BulkEmailStatusHelpers.GetStatusById(preStatusId.Value, ctx);
                if (preStatus != null)
                    row.EarlierStatus = preStatus.STATUSCODE;
            }

            // Legacy: if earlier ends with IP -> scheduled date = prevActivityPlan.ACTIONDATE
            if (!string.IsNullOrEmpty(row.EarlierStatus))
            {
                bool earlierWasInProgress = BulkEmailStatusHelpers.EndsWithSuffix(row.EarlierStatus, BulkEmailStatusHelpers.STATUS_SUFFIX_IN_PROGRESS);
                row.ScheduledDate =
                    (earlierWasInProgress && prevActivityPlan != null && prevActivityPlan.ACTIONDATE.HasValue)
                        ? prevActivityPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy")
                        : "";
            }

            // CurrentStatus = plan.TARGETSTATUSID
            if (targetPlan.TARGETSTATUSID.HasValue)
            {
                STATUSCONFIG newStatus = BulkEmailStatusHelpers.GetStatusById(targetPlan.TARGETSTATUSID.Value, ctx);
                if (newStatus != null)
                {
                    row.CurrentStatus = newStatus.STATUSCODE;

                    if (!string.IsNullOrEmpty(row.CurrentStatus) && targetPlan.ACTIONDATE.HasValue)
                    {
                        if (BulkEmailStatusHelpers.EndsWithSuffix(row.CurrentStatus, STATUS_SUFFIX_IS_COMPLETE))
                        {
                            row.CompletedDate = targetPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                        }
                        else if (BulkEmailStatusHelpers.EndsWithSuffix(row.CurrentStatus, STATUS_SUFFIX_IN_PROGRESS))
                        {
                            row.ScheduledDate = targetPlan.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                            row.CompletedDate = "";
                        }
                    }
                }
            }

            return row;
        }

        /// <summary>
        /// Legacy-correct email rows for phases NOT changed in this transaction.
        /// </summary>
        private void BuildUnchangedPhaseEmailRows(
            BulkActivityContextDto ctx,
            List<PhaseStatusBulkEmailRow_Dto> rows)
        {
            HashSet<string> processed = new HashSet<string>(rows.Select(x => x.Phase));

            foreach (PHASE ph in ctx.AllPhases)
            {
                if (processed.Contains(ph.PHASECODE))
                    continue;

                PhaseStatusBulkEmailRow_Dto row = new PhaseStatusBulkEmailRow_Dto();
                row.Phase = ph.PHASECODE;
                row.HighlightRed = false;

                // CurrentStatus from snapshot
                int? preStatusId = BulkEmailStatusHelpers.GetPrePhaseStatusId(ph.PHASECODE, ctx);
                if (preStatusId.HasValue)
                {
                    STATUSCONFIG st = BulkEmailStatusHelpers.GetStatusById(preStatusId.Value, ctx);
                    if (st != null)
                        row.CurrentStatus = st.STATUSCODE;
                }

                // History (DESC)
                List<ACTIVITYPLAN> history;
                ctx.ActivityPlansByPhase.TryGetValue(ph.PHASECODE, out history);

                ACTIVITYPLAN lastAP = (history != null && history.Count > 0) ? history[0] : null;
                ACTIVITYPLAN secondLast = (history != null && history.Count > 1) ? history[1] : null;

                if (!string.IsNullOrEmpty(row.CurrentStatus))
                {
                    if (BulkEmailStatusHelpers.EndsWithSuffix(row.CurrentStatus, STATUS_SUFFIX_IS_COMPLETE))
                    {
                        if (lastAP != null && lastAP.ACTIONDATE.HasValue)
                            row.CompletedDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                    }
                    else if (BulkEmailStatusHelpers.EndsWithSuffix(row.CurrentStatus, STATUS_SUFFIX_IN_PROGRESS))
                    {
                        if (lastAP != null && lastAP.ACTIONDATE.HasValue)
                        {
                            row.ScheduledDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                            row.CompletedDate = "";
                        }
                    }
                    else
                    {
                        // Not IC, not IP (legacy fallback)
                        if (lastAP != null && lastAP.ACTIONDATE.HasValue)
                            row.CompletedDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                        else
                        {
                            DateTime? phChange = BulkEmailStatusHelpers.GetPrePhaseStatusChange(ph.PHASECODE, ctx);
                            if (phChange.HasValue)
                                row.CompletedDate = phChange.Value.ToString("dd/MMM/yyyy");
                        }
                    }

                    // UpdatedDate legacy
                    if (lastAP != null && lastAP.CREATEDDATE.HasValue)
                        row.UpdatedDate = lastAP.CREATEDDATE.Value.ToString("dd/MMM/yyyy hh:mm tt");
                    else
                    {
                        DateTime? phChange = BulkEmailStatusHelpers.GetPrePhaseStatusChange(ph.PHASECODE, ctx);
                        if (phChange.HasValue)
                            row.UpdatedDate = phChange.Value.ToString("dd/MMM/yyyy hh:mm tt");
                    }

                    // EarlierStatus legacy: from second last record
                    if (secondLast != null && secondLast.TARGETSTATUSID.HasValue)
                    {
                        STATUSCONFIG st2 = BulkEmailStatusHelpers.GetStatusById(secondLast.TARGETSTATUSID.Value, ctx);
                        if (st2 != null)
                        {
                            row.EarlierStatus = st2.STATUSCODE;

                            bool earlierWasInProgress =
                                !string.IsNullOrEmpty(row.EarlierStatus) &&
                                BulkEmailStatusHelpers.EndsWithSuffix(row.EarlierStatus, BulkEmailStatusHelpers.STATUS_SUFFIX_IN_PROGRESS);

                            if (earlierWasInProgress)
                            {
                                if (lastAP != null && lastAP.ACTIONDATE.HasValue)
                                    row.ScheduledDate = lastAP.ACTIONDATE.Value.ToString("dd/MMM/yyyy");
                            }
                            else
                            {
                                if (!BulkEmailStatusHelpers.EndsWithSuffix(row.CurrentStatus, BulkEmailStatusHelpers.STATUS_SUFFIX_IN_PROGRESS))
                                    row.ScheduledDate = "";
                            }
                        }
                    }

                    // Legacy: if current is IP -> CompletedDate blank
                    if (BulkEmailStatusHelpers.EndsWithSuffix(row.CurrentStatus, STATUS_SUFFIX_IN_PROGRESS))
                        row.CompletedDate = "";
                }
                else
                {
                    // Legacy fallback when current status missing
                    row.CompletedDate = "";
                    row.ScheduledDate = "";
                    row.UpdatedDate = "";
                }

                rows.Add(row);
            }
        }

        #endregion

        #region ===== SORT + EMAIL SEND =====

        private List<PhaseStatusBulkEmailRow_Dto> SortEmailRows_Legacy(List<PhaseStatusBulkEmailRow_Dto> rows)
        {
            return rows
                .OrderBy(x =>
                {
                    string[] parts = (x.Phase ?? "").Split('-');

                    int building = int.MaxValue;
                    int phaseNo = int.MaxValue;

                    if (parts.Length > 2)
                        int.TryParse(parts[2], out building);

                    if (parts.Length > 3)
                        int.TryParse(parts[3], out phaseNo);

                    return Tuple.Create(building, phaseNo);
                })
                .ToList();
        }

        private void SendBulkStatusUpdateEmailIfRequired(
            List<string> buildings,
            List<PhaseStatusBulkEmailRow_Dto> rows,
            List<EMAILGROUPPARTICIPANT> recipients)
        {
            if (recipients == null || recipients.Count == 0)
                return;

            string buildingCsv = string.Join(",", buildings);

            string html =
                EmailTemplateHelper.BuildPhaseStatusEmailBody(
                    buildingCsv,
                    rows,
                    AppSession.SafeUserName,
                    AppSession.SafeEmail);

            var msg =
                AJM_ALERTS_BLL.PrepareBulkMailRecipients(recipients, buildingCsv);

            msg.Subject = "AJM - " + buildingCsv + " - Status Updated";
            msg.Body = html;
            msg.IsBodyHtml = true;

            EmailSender.SendEmail(msg);
        }

        #endregion

        #region ===== SAVE CORE (TS FIXED: no plan insert, tracking-only revision) =====

        private int? SaveActivityPlanWithContext(
            ISourceInfo sourceInfo,
            ACTIVITYPLAN plan,
            bool isBulkInitiator,
            DAL_MGR session,
            BulkActivityContextDto ctx)
        {
            int? rowsAffected = 0;
            if (sourceInfo == null || plan == null)
                return 0;

            int? oldStatusId = sourceInfo.CurrentStatusId;
            STATUSCONFIG desiredStatus = null;

            ACTIVITYCONFIG cfg = ResolveActivityConfigCached(sourceInfo, plan, ctx);

            if (cfg != null && cfg.SOURCEDESIREDSTATUS.HasValue)
            {
                plan.TARGETSTATUSID = cfg.SOURCEDESIREDSTATUS;

                desiredStatus = ResolveStatusCached(cfg.SOURCEDESIREDSTATUS.Value, ctx);

                if (sourceInfo is PHASE)
                {
                    PHASE ph = (PHASE)sourceInfo;
                    rowsAffected += UpdatePhaseAndOptionalTracking(ph, plan, desiredStatus, session, ctx);
                }
                else if (sourceInfo is BUILDING)
                {
                    UpdateBuildingStatusAcrossPhases(sourceInfo, plan, session, cfg);
                }

                if (!isBulkInitiator)
                    NotifyStatusChangeIfRequired(sourceInfo, plan, desiredStatus, oldStatusId);
            }
            else
            {
                if (sourceInfo is BUILDING)
                    UpdateBuildingStatusAcrossPhases(sourceInfo, plan, session, cfg);

                if (!isBulkInitiator)
                {
                    STATUSCONFIG noCfgStatus = null;
                    if (plan.TARGETSTATUSID.HasValue)
                        noCfgStatus = ResolveStatusCached(plan.TARGETSTATUSID.Value, ctx);

                    NotifyNoConfigStatusChangeIfRequired(sourceInfo, plan, noCfgStatus, oldStatusId);
                }
            }

            // TS: tracking-only event => DO NOT insert ACTIVITYPLAN
            if (BulkEmailStatusHelpers.IsTentativeScheduleStatus(desiredStatus))
                return rowsAffected;

            plan.CurrentState = RECORDSTATE.Record_Added;
            plan.CREATEDBY = AppSession.SafeUserName;
            plan.CREATEDDATE = DateTime.Now;

            rowsAffected += ACTIVITYPLAN_BLL.MyBLL.Save(plan, session);
            return rowsAffected;
        }

        private ACTIVITYCONFIG ResolveActivityConfigCached(
            ISourceInfo sourceInfo,
            ACTIVITYPLAN plan,
            BulkActivityContextDto ctx)
        {
            if (ctx.ActivityConfigCache == null)
                ctx.ActivityConfigCache = new Dictionary<string, ACTIVITYCONFIG>();

            string key = sourceInfo.SourceType + "|" + plan.ACTIVITYID + "|" + plan.ACTIVITYACTIONID;

            ACTIVITYCONFIG cfg;
            if (ctx.ActivityConfigCache.TryGetValue(key, out cfg))
                return cfg;

            cfg = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(
                sourceInfo.SourceType,
                plan.ACTIVITYID,
                plan.ACTIVITYACTIONID);

            ctx.ActivityConfigCache[key] = cfg;
            return cfg;
        }

        private STATUSCONFIG ResolveStatusCached(int statusId, BulkActivityContextDto ctx)
        {
            return BulkEmailStatusHelpers.GetStatusById(statusId, ctx);
        }

        private int? UpdatePhaseAndOptionalTracking(
            PHASE ph,
            ACTIVITYPLAN plan,
            STATUSCONFIG desiredStatus,
            DAL_MGR session,
            BulkActivityContextDto ctx)
        {
            int? rowsAffected = 0;

            // Non-TS: normal phase status update
            if (desiredStatus != null &&
                desiredStatus.STATUSCODE != null &&
                !BulkEmailStatusHelpers.EndsWithSuffix(desiredStatus.STATUSCODE, BulkEmailStatusHelpers.STATUS_SUFFIX_TENTATIVE_SCHEDULE))
            {
                ph.PHASESTATUS = plan.TARGETSTATUSID;
                ph.PHASESTATUSCHANGE = plan.ACTIONDATE;
                ph.CurrentState = RECORDSTATE.Record_Updated;
                ph.UPDATEDBY = AppSession.SafeUserName;
                ph.UPDATEDDATE = DateTime.Now;
                rowsAffected += PHASE_BLL.MyBLL.Save(ph, session);
            }
            // TS: tracking-only revision event
            else if (BulkEmailStatusHelpers.IsTentativeScheduleStatus(desiredStatus))
            {
                int? brfRev = ctx.BrfRevisionNo;
                if (!brfRev.HasValue)
                    brfRev = plan.BRF_REVNO;

                rowsAffected +=
                    STATUSTRACKING_BLL.MyBLL.DAL.DeActiviateExistingSTifAny(
                        plan.SOURCECODE,
                        plan.SOURCEREV,
                        brfRev,
                        desiredStatus.ID,
                        session);

                STATUSTRACKING tr = new STATUSTRACKING();
                tr.PHASECODE = plan.SOURCECODE;
                tr.PHASEREV = plan.SOURCEREV;
                tr.BRFREV = brfRev;
                tr.ACTIONDATE = plan.ACTIONDATE;
                tr.ACTIVITYSTATUSCODE = desiredStatus.STATUSCODE;

                // nullable and not needed for TS
                tr.ACTIVITYPLANID = null;

                tr.STATUSCONFIGID = desiredStatus.ID;
                tr.CREATEDBY = AppSession.CurrentSafeUserName;
                tr.CREATEDDATE = DateTime.Now;
                tr.ISACTIVE = true;
                tr.CurrentState = RECORDSTATE.Record_Added;
                STATUSTRACKING_BLL.MyBLL.Save(tr, session);
            }

            return rowsAffected;
        }

        private void NotifyStatusChangeIfRequired(
            ISourceInfo sourceInfo,
            ACTIVITYPLAN plan,
            STATUSCONFIG status,
            int? oldStatusId)
        {
            // No alert for TS
            if (status == null || status.EMAILGROUPID == null || BulkEmailStatusHelpers.IsTentativeScheduleStatus(status))
                return;

            STATUS_ALERT alert = new STATUS_ALERT();
            alert.EmailGroupId = status.EMAILGROUPID;
            alert.NEWSTATUSID = plan.TARGETSTATUSID;
            alert.NEWSTATUS = Enum.GetName(typeof(ActionStatuses), plan.TARGETSTATUSID);
            alert.OLDSTATUS = Enum.GetName(typeof(ActionStatuses), oldStatusId);
            alert.ACTIONDATE = plan.ACTIONDATE;
            alert.UPDATEDBY = Environment.MachineName + "\\" + AppSession.SafeUserName;
            alert.UPDATEDATE = DateTime.Now;
            alert.TARGETSOURCE.Add(sourceInfo.SourceCode);

            AJM_ALERTS_BLL.NotifyStatusChangeAlert(alert);
        }

        private void NotifyNoConfigStatusChangeIfRequired(
            ISourceInfo sourceInfo,
            ACTIVITYPLAN plan,
            STATUSCONFIG status,
            int? oldStatusId)
        {
            if (status == null || status.EMAILGROUPID == null)
                return;

            STATUS_ALERT alert = new STATUS_ALERT();
            alert.EmailGroupId = status.EMAILGROUPID;
            alert.NEWSTATUSID = sourceInfo.CurrentStatusId;
            alert.NEWSTATUS = Enum.GetName(typeof(ActionStatuses), plan.TARGETSTATUSID);
            alert.OLDSTATUS = Enum.GetName(typeof(ActionStatuses), oldStatusId);
            alert.ACTIONDATE = plan.ACTIONDATE;
            alert.UPDATEDBY = Environment.MachineName + "\\" + AppSession.SafeUserName;
            alert.UPDATEDATE = DateTime.Now;
            alert.TARGETSOURCE.Add(sourceInfo.SourceType + " : " + sourceInfo.SourceCode);

            AJM_ALERTS_BLL.NotifyStatusChangeAlert(alert);
        }

        #endregion

        #region ===== BUILDING STATUS UPDATE (RENAME ONLY) =====

        private static void UpdateBuildingStatusAcrossPhases(ISourceInfo sourceInfo, ACTIVITYPLAN activityPlan, DAL_MGR mysession, ACTIVITYCONFIG activityConfig)
        {
            BUILDING bdg = sourceInfo as BUILDING;
            if (bdg == null)
                return;

            int? srcStatus = (activityConfig == null)
                ? sourceInfo.CurrentStatusId
                : activityConfig.SOURCEDESIREDSTATUS;

            if (!srcStatus.HasValue)
                return;

            STATUSCONFIG newStatus =
                STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(srcStatus);

            if (newStatus != null && newStatus.SOURCETYPE != null && newStatus.SOURCETYPE.Contains(SourceTypes.Phase.ToString()))
            {
                var bdgPhases = PHASE_BLL.MyBLL.DAL.SelectBuildingActivePhases(bdg.BUILDINGCODE, true);

                foreach (PHASE phz in bdgPhases)
                {
                    var phaseActivityPlan = ACTIVITYPLAN_BLL.Generate_ActivityPlan(phz, activityPlan.INITIATINGDEPT, activityPlan.ACTIVITYID, activityPlan.ACTIVITYACTIONID, activityPlan.BRF_REVNO, activityPlan.ACTIONDATE);

                    ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(phz, phaseActivityPlan, true, mysession);
                }
            }

            bdg.BUILDINGSTATUS = srcStatus;
            bdg.CurrentState = RECORDSTATE.Record_Updated;
            if (AppSession.CurrentUser != null)
                bdg.UPDATEDBY = AppSession.CurrentUser.NAME;
            bdg.UPDATEDDATE = DateTime.Now;
            BUILDING_BLL.MyBLL.Save(bdg, mysession);
        }

        private static void UpdateStatusAccrossPhases2(ISourceInfo SourceInfo, ACTIVITYPLAN activityPlan, DAL_MGR mysession, ACTIVITYCONFIG activityConfig)
        {
            UpdateBuildingStatusAcrossPhases(SourceInfo, activityPlan, mysession, activityConfig);
        }

        #endregion

    }
}
