/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using Securities.Entities;
using Securities.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace  Securities.BusinessLogicLayer
{
    public partial class USER_BLL
    {
        public List<USER> GetSelectedUsers(int?[] userids)
        {
            if (userids.Length <= 0)
                return null;
            return DAL.GetSelectedUsers(userids);
        }
    }
}