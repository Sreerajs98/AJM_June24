using AJM.Extended.DTOs;
using AJM.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AJM.UI_BLL
{
    public class ActivityPlannerHelpers
    {
       

        public static string GetJobBdgCode(BindingList<ActivityPlannerSource_Dto> srcs)
        {
            List<string> sourceCodes = new List<string>();
            foreach (ActivityPlannerSource_Dto src in srcs)
            {
                if (src.SourceType == SourceTypes.Building.ToString())
                {
                    if (!(sourceCodes.Contains(src.SourceType)))
                        sourceCodes.Add(src.SourceCode.Substring(0, 8));
                }
                else
                    if (src.SourceType == SourceTypes.Phase.ToString())
                {
                    var bdgc = src.SourceCode.Substring(0, 11);
                    if (!(sourceCodes.Contains(bdgc)))
                        sourceCodes.Add(bdgc);
                }
            }
            return sourceCodes[0];
        }
    }
}
