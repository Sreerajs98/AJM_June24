namespace AJM.Extended.DTOs
{
    public class PhaseStatusBulkEmailRow_Dto
    {
        public string Phase { get; set; }
        public string EarlierStatus { get; set; }
        public string CurrentStatus { get; set; }
        public string ScheduledDate { get; set; }
        public string CompletedDate { get; set; }   // use formatted string for html
        public string ActualStartDate { get; set; }
        public string UpdatedDate { get; set; }
        public bool HighlightRed { get; set; }  // for the red highlight of all columns except Phase (like your image)
    }

    public class BSU_BDG_EmailRow_Dto
    {
        public string BuildingCode { get; set; }
        public string EarlierStatus { get; set; }
        public string CurrentStatus { get; set; }
        public string ScheduledDate { get; set; }
        public string CompletedDate { get; set; }   // use formatted string for html
        public string ActualStartDate { get; set; }
        public string UpdatedDate { get; set; }
        public bool HighlightRed { get; set; }  // for the red highlight of all columns except Phase (like your image)
    }

}