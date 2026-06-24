using AJM.BusinessLogicLayer;
using AJM.Entities;
using AJM.Extended.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AJM.Extended.Utils
{
    public class BulkEmailStatusHelpers
    {
        public const string STATUS_SUFFIX_TENTATIVE_SCHEDULE = "TS";
        public const string STATUS_SUFFIX_IN_PROGRESS = "IP";
        public const string STATUS_SUFFIX_IS_COMPLETE = "IC";

        #region ===== SMALL HELPERS (Readability + Less Duplication) =====

        public static bool EndsWithSuffix(string statusCode, string suffix)
        {
            return !string.IsNullOrEmpty(statusCode) && statusCode.Trim().EndsWith(suffix);
        }

        public static bool IsTentativeScheduleStatus(STATUSCONFIG status)
        {
            return status != null && EndsWithSuffix(status.STATUSCODE, STATUS_SUFFIX_TENTATIVE_SCHEDULE);
        }

        public static int? GetPrePhaseStatusId(string phaseCode, BulkActivityContextDto ctx)
        {
            if (ctx == null || ctx.PrePhaseStatusIdByPhaseCode == null)
                return null;

            int? id;
            ctx.PrePhaseStatusIdByPhaseCode.TryGetValue(phaseCode, out id);
            return id;
        }

        public static DateTime? GetPrePhaseStatusChange(string phaseCode, BulkActivityContextDto ctx)
        {
            if (ctx == null || ctx.PrePhaseStatusChangeByPhaseCode == null)
                return null;

            DateTime? dt;
            ctx.PrePhaseStatusChangeByPhaseCode.TryGetValue(phaseCode, out dt);
            return dt;
        }

        public static STATUSCONFIG GetStatusById(int statusId, BulkActivityContextDto ctx)
        {
            if (ctx == null || ctx.StatusById == null)
                return null;

            STATUSCONFIG status;
            ctx.StatusById.TryGetValue(statusId, out status);
            return status;
        }


        #endregion


      
        public static string BuildBulkStatusChangeEmailBody(
            string headerIdentifier, // E.g., "Job: DZ-A0260"
            string identifierLabel,  // E.g., "Building" or "Phase"
            IList<BulkStatusChangeEmailRow_Dto> rows,
            string updatedByName,
            string updatedByEmail)
        {
            // ... Logic to read template ...
            // ... Loop through BulkStatusChangeEmailRow_Dto ...
            // ... Replace placeholders in HTML ...
            return "";
        }
    }
}
