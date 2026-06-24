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
    public partial class ENGGROUP_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<ENGGROUP> SelectApprovalGroups()
        {
            string query = @"Select * from ENGGROUPS gp
                            where gp.GROUPTYPE = 'APPROVALGROUP'";
            SqlCommand cmd = new SqlCommand(query);
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ENGGROUP> SelectDetailingGroups()
        {
            string query = @"Select * from ENGGROUPS gp
                            where gp.GROUPTYPE = 'DETAILINGGROUP'";
            SqlCommand cmd = new SqlCommand(query);
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }

       
       
        #endregion       
       
    }
}
