using AJM.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AJM.Extended.DTOs
{
    public class SrcActivityPlan_Dto
    {
        public ISourceInfo ActivitySource { get; set; }
        public ACTIVITYPLAN ActivityPlan { get; set; }       
    }
}
