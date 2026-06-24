using AJM.Entities;
using System;
using System.Collections.Generic;

namespace AJM.Extended.DTOs
{
    public class BulkActivityContextDto
    {
        public List<STATUSCONFIG> StatusList { get; set; }

        public List<BUILDING> AllBuildings { get; set; }
        public List<PHASE> AllPhases { get; set; }

        public Dictionary<int, STATUSCONFIG> StatusById { get; set; }
        public Dictionary<string, PHASE> PhaseByCode { get; set; }

        /// <summary>
        /// Activity plan history per phase (sorted DESC by ID; latest at index 0).
        /// </summary>
        public Dictionary<string, List<ACTIVITYPLAN>> ActivityPlansByPhase { get; set; }

        /// <summary>
        /// Cache: SourceType|ActivityId|ActionId -> ACTIVITYCONFIG
        /// </summary>
        public Dictionary<string, ACTIVITYCONFIG> ActivityConfigCache { get; set; }

        public List<EMAILGROUPPARTICIPANT> EmailRecipients { get; set; }

        /// <summary>
        /// One BRF revision for whole job/building (used for TS tracking).
        /// </summary>
        public int? BrfRevisionNo { get; set; }

        /// <summary>
        /// Snapshot BEFORE any save (legacy email logic relies on this).
        /// </summary>
        public Dictionary<string, int?> PrePhaseStatusIdByPhaseCode { get; set; }
        public Dictionary<string, DateTime?> PrePhaseStatusChangeByPhaseCode { get; set; }
    }

}
