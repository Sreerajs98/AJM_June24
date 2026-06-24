using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AJM.Extended.DTOs
{
    public class ActivityPlannerSource_Dto
    {
        public string SourceType { get; set; }
        public string SourceCode { get; set; }

        // Nullable value type (DateTime)
        public DateTime? ActionDate { get; set; }
        public string PriorStatusCode { get; set; }
    }
}
