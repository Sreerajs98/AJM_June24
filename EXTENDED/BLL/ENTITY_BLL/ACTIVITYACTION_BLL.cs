/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ACTIVITYACTION_BLL 
    {
        public List<ACTIVITYACTION> Get_ConfiguredActivityActions(int? ActivityId , string Dept, string SourceType)
        {
            var activeActions = DAL.Get_ConfiguredActivityActions(ActivityId , Dept,SourceType );
            return activeActions;
        }
    }
}