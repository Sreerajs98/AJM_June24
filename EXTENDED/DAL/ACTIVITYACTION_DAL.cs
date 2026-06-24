/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ACTIVITYACTION_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<ACTIVITYACTION> Get_ConfiguredActivityActions(int? ActivityId , string Dept, string SourceType)
        {
            string query = @" SELECT acta.*
                                FROM ActivityActions acta
                                WHERE acta.Id IN (
		                                SELECT DISTINCT ac.ActivityActionId
		                                FROM ActivityConfig ac
		                                WHERE ac.Department = @Dept
			                                AND ac.SourceType = @SourceType
                                            AND ac.ActivityId = @ActivityId)";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@Dept", Dept);
            cmd.Parameters.AddWithValue("@SourceType", SourceType);
            cmd.Parameters.AddWithValue("@ActivityId", ActivityId);
            List<ACTIVITYACTION> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }  

      

        #endregion       
       
        public List<ACTIVITYACTION> Select_ActivitiesBySource(string SourceType, string Dept)
        {
            string query = @"Select * from ActivityActions where  department like '%" + Dept + @"%'";
            SqlCommand cmd = new SqlCommand(query);
            List<ACTIVITYACTION> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }
    }
}
