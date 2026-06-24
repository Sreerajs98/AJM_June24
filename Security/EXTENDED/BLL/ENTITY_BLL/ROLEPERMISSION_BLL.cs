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
    public partial class ROLEPERMISSION_BLL 
    {
        public int AssignRolePermission(ROLEPERMISSION rolprm)
        {
            int RowsAffected = 0;
            rolprm.CurrentState = RECORDSTATE.Record_Added;
            rolprm.CREATEDDATE = DateTime.Now;
            rolprm.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            RowsAffected = Save(rolprm);
            return RowsAffected;
        }

        public int RevokeRolePermission(ROLEPERMISSION rolprm)
        {
            int RowsAffected = 0;
            rolprm.CurrentState = RECORDSTATE.Record_Deleted;
            RowsAffected = DAL.Delete_RolePermissions(rolprm.FORMNAME, rolprm.CONTROLTYPE, rolprm.CONTROLNAME, rolprm.ROLEID);
            return RowsAffected;
        }
                   
    }
}