/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities;

namespace Securities.DataAccessLogic
{
    public partial class USER_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<USER> GetSelectedUsers(int?[] userids)
        {
            if (userids.Length > 0)
            {
                string userIdsFormated = string.Join(",", userids);
                string whereClause = " Where Id in ( " + userIdsFormated + ")";
                var users = SelectByQuery("Select * from XXS_Users " + whereClause);
                return users;
            }
            else
                return null;
        }
       
        #endregion       
       
    }
}
