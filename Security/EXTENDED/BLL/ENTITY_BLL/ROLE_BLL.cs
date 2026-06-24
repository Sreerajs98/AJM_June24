/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using Securities.Entities;
using Securities.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Securities.BLL;

namespace  Securities.BusinessLogicLayer
{   
    public partial class ROLE_BLL 
    {
        public List<ROLE> GetLoggedInUserRoles()
        {
            return DAL.GetActiveRolesbyUser(AppSession.CurrentUser.ID, AppSession.AppID);
        }
    }
}