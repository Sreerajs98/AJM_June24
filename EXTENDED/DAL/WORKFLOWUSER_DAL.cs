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
    public partial class WORKFLOWUSER_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<WORKFLOWUSER> Get_WorkflowUsers(int? RoleId)
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT wfusr.*
                                        FROM WorkflowUsers wfusr
                                        WHERE wfusr.WorkflowRoleId = "+RoleId;
                return this.Extract_Reader(cmd);
            }
        }
       
        #endregion       
       
    }
}
