/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ACTIVITY_BLL 
    {
        public List<ACTIVITY> GetBuildingActivities(string dept)
        {
            return DAL.Select_ActivitiesBySource(AJM.Utils.SourceTypes.Building.ToString(), dept);
        }

        public List<ACTIVITY> GetPhaseActivities(string dept)
        {
            return DAL.Select_ActivitiesBySource(AJM.Utils.SourceTypes.Phase.ToString(),dept);
        }
                   
    }
}