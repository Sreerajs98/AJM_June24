using AJM.Entities;
using AJM.Utils;

namespace AJM.Extended.DTOs
{
    public class BulkStatusChangeEmailRow_Dto
    {
        public string Identifier { get; set; } // Use for BuildingCode or JobCode
        public string EarlierStatus { get; set; }
        public string CurrentStatus { get; set; }
        public string ScheduledDate { get; set; }
        public string CompletedDate { get; set; }
        public string ActualStartDate { get; set; }
        public string UpdatedDate { get; set; }
        public bool HighlightRed { get; set; }
    }

    public class BSUHeader_Dto
    {
        public BSUHeader_Dto()
        {
            LineItems = new List<BSUDetails_Dto>();
        }
        public string DeptCode { get; set; }
        public int ActivityId { get; set; }
        public int ActivityActionId { get; set; }
        public int BRF_RevNo { get; set; }
        public List<BSUDetails_Dto> LineItems { get; set; }

    }
    public class BSUDetails_Dto
    {
        public string SourceType { get; set; }
        public string SourceCode { get; set; }
        public DateTime?  ActionDate { get; set; }
    }

    public class BSUContextHdr_Dto
    {
        public BSUContextHdr_Dto()
        {
            UpdatedlineItems = new();
            UnchangedlineItems = new();
        }
        public string DeptCode { get; set; }
        public string SourceType { get; set; }
        public string SourceCode { get; set; }

        public int? BRF_Rev {  get; set; }
        public ACTIVITYCONFIG DesiredActivityConfig { get; set; }
        public STATUSCONFIG? DesiredStatusConfig { get; set; }
        public List<BSUContextDtls_Dto> UpdatedlineItems { get; set; }
        public List<BSUContextDtls_Dto> UnchangedlineItems { get; set; }

    }

    public class BSUContextDtls_Dto
    {
        public string SourceType { get; set; }
        public string SourceCode { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool IsHighlighted { get; set; }

        public string? PreviousStatusCode { get; set; }
        public string? ExistingStatusCode { get; set; }
        public string? DesiredStatusCode { get; set; }

        public int? PreviousStatusId { get; set; }
        public int? ExistingStatusId { get; set; }
        public int? DesiredStatusId { get; set; }
        public ACTIVITYPLAN? DesiredActivityPlan { get; set; }
        public ACTIVITYPLAN? CurrentActivityPlan { get; set; }
        public ACTIVITYPLAN? PreviousActivityPlan { get; set; }
        public PHASE? PHASE { get; set; }
        public BUILDING? BUILDING { get; set; }
    }
}