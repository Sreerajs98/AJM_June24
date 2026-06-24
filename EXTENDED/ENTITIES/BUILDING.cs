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
    public partial class BUILDING : ISourceInfo
    {
        public string SourceType
        {
            get
            {
                return SourceTypes.Building.ToString();
               
            }
        }

        public string SourceCode
        {
            get
            {
                return BUILDINGCODE;
            }

        }

        public int? SourceRev
        {
            get
            {
                return BUILDINGREVISION;
            }
        }

        public int? CurrentStatusId
        {
            get
            {
                return BUILDINGSTATUS;
            }
        }


        public int? FinanceStatusId
        {
            get { return null; }
        }
    }
}
