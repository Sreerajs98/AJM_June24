using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities;

namespace Securities.DataAccessLogic
{
    public partial class USER_DAL
    {
        public List<USER> Select_NonWorkflowUser(int? WorkflowRoleId)
        {
            string query = @" SELECT *
                                FROM XXS_Users usrs
                                WHERE usrs.ISACTIVE = 1
	                              AND usrs.ID NOT IN (
		                                SELECT WorkflowUserId
		                                FROM WorkflowUsers wfu
		                                WHERE wfu.WorkflowRoleId = @WorkflowRoleId)";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@WorkflowRoleId", WorkflowRoleId);

            List<USER> _recs = SelectByCommand(cmd);
            return _recs;
        }   
    }
}
