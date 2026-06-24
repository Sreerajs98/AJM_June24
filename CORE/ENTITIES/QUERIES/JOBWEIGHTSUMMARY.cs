/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 5/15/2026 10:02:28 AM
--------------------------------------------------*/
using System;
namespace AJM.Entities.Queries
{
    public partial class JOBWEIGHTSUMMARY
    {
        public string BUILDINGCODE { get; set; }
        public string PHASECODE { get; set; }
        public string PHASESTATUS { get; set; }
        public string FINANCESTATUS { get; set; }
        public string PHASEDESCRIPTION { get; set; }
        public string MFGUNITCODE { get; set; }
        public decimal? ESTIMATEDWEIGHT { get; set; }
        public decimal? BOMWEIGHT { get; set; }
        public decimal? SHIPPEDWEIGHT { get; set; }
        public string CURRENTAPPROVALSTATUS { get; set; }
        public int? REQUESTID { get; set; }
    }
}

