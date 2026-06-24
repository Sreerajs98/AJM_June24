/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/

using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;
using AJM.Utils;

namespace AJM.Entities
{
    public partial class PHASE : ISourceInfo
    {
        public string SourceType
        {
            get
            {
                return SourceTypes.Phase.ToString();
            }         
        }

        public string SourceCode
        {
            get
            {
                return PHASECODE;
            }
           
        }

        public int? SourceRev
        {
            get
            {
                return PHASEREVISION;
            }
        }


        public int? CurrentStatusId
        {
            get
            {
                return PHASESTATUS;
            }
        }


        public int? FinanceStatusId
        {
            get { return FINANCESTATUS;
            }
        }
       
    }
}
