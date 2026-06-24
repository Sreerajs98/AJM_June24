/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using System.Linq;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ACTIVITYCONFIG_BLL 
    {
        public ACTIVITYCONFIG Get_ActivityConfig(string SourceType, int? ActivityId, int? ActivityActionId)
        {
            var activityActions = DAL.Get_ActivityConfig(SourceType ,ActivityId, ActivityActionId);
            return activityActions.FirstOrDefault();
        }                   
    }
}