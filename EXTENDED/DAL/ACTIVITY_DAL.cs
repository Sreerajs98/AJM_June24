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
    public partial class ACTIVITY_DAL : BASEDAL
    {         
        #region " Extended Functionalities."
               
        public List<ACTIVITY> Get_ConfiguredActivities(string Dept, string SourceType)
        {
            string query = @" SELECT *
                                FROM Activities acts
                                WHERE acts.id IN (
		                                SELECT DISTINCT ActivityId
		                                FROM ActivityConfig ac
		                                WHERE Department = @Dept
			                                AND SourceType = @SourceType
		                                )";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@Dept", Dept);
            cmd.Parameters.AddWithValue("@SourceType", SourceType);
            List<ACTIVITY> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }  
       
        #endregion       
       
        public List<ACTIVITY> Select_ActivitiesBySource(string SourceType, string Dept)
        {
            string query = @"Select * from Activities where sourcetype like '%" + SourceType + @"%' and department like '%" + Dept + @"%'";
            SqlCommand cmd = new SqlCommand(query);
            List<ACTIVITY> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }
    }
}
