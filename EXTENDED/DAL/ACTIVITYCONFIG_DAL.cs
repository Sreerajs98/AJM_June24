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
    public partial class ACTIVITYCONFIG_DAL : BASEDAL
    {
        #region " Extended Functionalities."

        public List<ACTIVITYCONFIG> Get_ActivityConfig(string SourceType , int? ActivityId, int? ActivityActionId)
        {
            string query = @" SELECT da.*
                                FROM ActivityConfig da
                                WHERE da.ActivityId = @ActivityId
	                              AND da.ActivityActionId = @ActivityActionId
                                  AND da.SourceType = @SourceType";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@ActivityId", ActivityId);
            cmd.Parameters.AddWithValue("@ActivityActionId", ActivityActionId);
            cmd.Parameters.AddWithValue("@SourceType", SourceType);
            List<ACTIVITYCONFIG> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            if (_recs.Count > 1)
                throw new ApplicationException("More than one Configuration found for Activity : " + ActivityId);
            return _recs;
        }      

       #endregion     
  
      
    }
}
