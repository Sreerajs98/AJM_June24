//using AJM.DataAccessLogic;
//using AJM.Entities;
//using AJM.Extended.DTOs;
//using AJM.Utils;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using Utils;

//namespace AJM.BusinessLogicLayer
//{
//    public partial class ACTIVITYPLAN_BLL
//    {
//        #region Public API

//        public int? SaveJustAtivityPlans2(
//            List<SrcActivityPlan_Dto> lstActivityPlans,
//            List<string> buildings)
//        {
//            int? rowsAffected = 0;

//            ActivityContext_01_Dto context = LoadContext(lstActivityPlans, buildings);

//            var session = DAL_MGR.NewSession;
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

//        #region Context Loading

//        private ActivityContext_01_Dto LoadContext(
//            List<SrcActivityPlan_Dto> activityPlans,
//            List<string> buildings)
//        {
//            ActivityContext_01_Dto ctx = new ActivityContext_01_Dto();
//            ctx.StatusList = STATUSCONFIG_BLL.MyBLL.DAL.Select_AllActiveStatuses();

//            ctx.AllPhases = new List<PHASE>();
//            ctx.ActivityPlansByPhase = new Dictionary<string, List<ACTIVITYPLAN>>();

//            foreach (string building in buildings)
//            {
//                ctx.AllPhases.AddRange(
//                    PHASE_BLL.MyBLL.DAL.SelectByFK_BuildingCode(building));

//                List<ACTIVITYPLAN> plans =
//                    ACTIVITYPLAN_BLL.MyBLL.DAL.Get_AllPhasesActivityPlans(building);

//                foreach (ACTIVITYPLAN ap in plans)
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

//            // FIX (LINQ): ID is int? (nullable). Sort safely descending by ID.
//            // If ID is null, it will be treated as 0 (or you can change to int.MinValue if preferred).
//            foreach (var key in ctx.ActivityPlansByPhase.Keys.ToList())
//            {
//                ctx.ActivityPlansByPhase[key] = ctx.ActivityPlansByPhase[key]
//                    .OrderByDescending(x => x.ID.GetValueOrDefault())
//                    .ToList();
//            }

//            ctx.EmailRecipients =
//                ResolveEmailRecipients(activityPlans, ctx.StatusList);

//            ctx.StatusMap =ctx.StatusList
//                              .Where(s => s.ID.HasValue)
//                              .GroupBy(s => s.ID.Value)
//                              .ToDictionary(g => g.Key, g => g.First());

//            ctx.PhaseMap = ctx.AllPhases.ToDictionary(x => x.PHASECODE);
//            ctx.ActivityPlansMap = ctx.ActivityPlansByPhase;

//            return ctx;
//        }

//        private List<EMAILGROUPPARTICIPANT> ResolveEmailRecipients(
//            List<SrcActivityPlan_Dto> activityPlans,
//            List<STATUSCONFIG> statuses)
//        {
//            List<EMAILGROUPPARTICIPANT> recipients = new List<EMAILGROUPPARTICIPANT>();

//            if (activityPlans == null || activityPlans.Count == 0)
//                return recipients;

//            var ap = activityPlans[0].ActivityPlan;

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

//        #region Activity Processing

//        private List<PhaseStatusRow> ProcessActivityPlans(
//            List<SrcActivityPlan_Dto> activityPlans,
//            ActivityContext_01_Dto ctx,
//            DAL_MGR session,
//            ref int? rowsAffected)
//        {
//            List<PhaseStatusRow> rows = new List<PhaseStatusRow>();

//            foreach (SrcActivityPlan_Dto dto in activityPlans)
//            {
//                ACTIVITYCONFIG config =
//                    ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(
//                        SourceTypes.Phase.ToString(),
//                        dto.ActivityPlan.ACTIVITYID,
//                        dto.ActivityPlan.ACTIVITYACTIONID);

//                dto.ActivityPlan.TARGETSTATUSID =
//                    config != null ? config.SOURCEDESIREDSTATUS : null;

//                rowsAffected += SaveAtivityPlan(
//                    dto.ActivitySource,
//                    dto.ActivityPlan,
//                    true,
//                    session);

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
//            PHASE phase =
//                ctx.AllPhases.FirstOrDefault(x => x.PHASECODE == plan.SOURCECODE);

//            if (phase == null)
//                return null;

//            PhaseStatusRow row = new PhaseStatusRow
//            {
//                Phase = plan.SOURCECODE,
//                HighlightRed = true,
//                UpdatedDate = DateTime.Now.ToString("dd/MMM/yyyy hh:mm tt")
//            };

//            STATUSCONFIG currentStatus =
//                ctx.StatusList.FirstOrDefault(x => x.ID == phase.CurrentStatusId);

//            if (currentStatus != null)
//            {
//                row.EarlierStatus = currentStatus.STATUSCODE;
//                ApplyStatusDates(row, plan, currentStatus.STATUSCODE);
//            }

//            if (plan.TARGETSTATUSID != null)
//            {
//                STATUSCONFIG targetStatus =
//                    ctx.StatusList.FirstOrDefault(x => x.ID == plan.TARGETSTATUSID.Value);

//                if (targetStatus != null)
//                {
//                    row.CurrentStatus = targetStatus.STATUSCODE;
//                    ApplyStatusDates(row, plan, targetStatus.STATUSCODE);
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

//        #region Missing Phase Rows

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

//                PhaseStatusRow row = new PhaseStatusRow
//                {
//                    Phase = ph.PHASECODE,
//                    HighlightRed = false
//                };

//                STATUSCONFIG status =
//                    ctx.StatusList.FirstOrDefault(x => x.ID == ph.CurrentStatusId);

//                if (status != null)
//                    row.CurrentStatus = status.STATUSCODE;

//                rows.Add(row);
//            }
//        }

//        #endregion

//        #region Utilities

//        private List<PhaseStatusRow> SortPhaseRows(List<PhaseStatusRow> rows)
//        {
//            return rows
//                .OrderBy(x =>
//                {
//                    string[] parts = x.Phase.Split('-');

//                    int building = int.MaxValue;
//                    int phase = int.MaxValue;

//                    if (parts.Length > 2)
//                        int.TryParse(parts[2], out building);

//                    if (parts.Length > 3)
//                        int.TryParse(parts[3], out phase);

//                    return Tuple.Create(building, phase);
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
//                    SafeUserName(),
//                    SafeEmail());

//            var msg =
//                AJM_ALERTS_BLL.PrepareBulkMailRecipients(recipients, buildingCsv);

//            msg.Subject = "AJM - " + buildingCsv + " - Status Updated";
//            msg.Body = html;
//            msg.IsBodyHtml = true;

//            EmailSender.SendEmail(msg);
//        }

//        #endregion

//        private int? SaveActivityPlanWithContext(
//            ISourceInfo sourceInfo,
//            ACTIVITYPLAN plan,
//            bool isBulkInitiator,
//            DAL_MGR session,
//            ActivityContext_01_Dto ctx)
//        {
//            int? rowsAffected = 0;
//            if (sourceInfo == null || plan == null) return 0;

//            int? preservedCurrentStatusId = sourceInfo.CurrentStatusId;

//            // 1) Resolve ActivityConfig from cache
//            ACTIVITYCONFIG cfg = ResolveActivityConfigCached(sourceInfo, plan, ctx);

//            if (cfg != null && cfg.SOURCEDESIREDSTATUS.HasValue)
//            {
//                plan.TARGETSTATUSID = cfg.SOURCEDESIREDSTATUS;

//                // 2) Desired status from StatusMap (NO SelectBy_PK)
//                STATUSCONFIG desiredStatus = ResolveStatusCached(cfg.SOURCEDESIREDSTATUS.Value, ctx);

//                // 3) Apply status changes
//                if (sourceInfo is PHASE)
//                {
//                    PHASE ph = (PHASE)sourceInfo;
//                    rowsAffected += UpdatePhaseAndOptionalTracking(
//                        ph,
//                        plan,
//                        desiredStatus,
//                        session,
//                        ctx);
//                }
//                else if (sourceInfo is BUILDING)
//                {
//                    UpdateStatusAccrossPhases(
//                        sourceInfo,
//                        plan,
//                        session,
//                        cfg);
//                }


//                // 4) Alert (bulk initiator suppresses alerts)
//                if (!isBulkInitiator)
//                    NotifyStatusChangeIfRequired(sourceInfo, plan, desiredStatus, preservedCurrentStatusId);
//            }
//            else
//            {
//                // No config: your old code updates building across phases
//                if (sourceInfo is BUILDING)
//                    UpdateStatusAccrossPhases(sourceInfo, plan, session, cfg);

//                if (!isBulkInitiator)
//                {
//                    // Old behavior: uses plan.TARGETSTATUSID
//                    STATUSCONFIG desiredStatus =
//                        plan.TARGETSTATUSID.HasValue
//                            ? ResolveStatusCached(plan.TARGETSTATUSID.Value, ctx)
//                            : null;

//                    NotifyNoConfigStatusChangeIfRequired(sourceInfo, plan, desiredStatus, preservedCurrentStatusId);
//                }
//            }

//            // 5) Save activity plan record
//            rowsAffected += SaveActivityPlanRecord(plan, session);

//            return rowsAffected;
//        }

//    }
//}
