/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using Securities.Entities;
using Securities.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace  Securities.BusinessLogicLayer
{   
    public partial class USERROLE_BLL 
    {   
        public int? AssignUserRole(int? UserId , int? RoleId)
        {
            USERROLE roleUser = new USERROLE();         
            roleUser.USERID = UserId;
            roleUser.ROLEID = RoleId;
            roleUser.ASSIGNEDDATE = DateTime.Now;
            roleUser.CurrentState = RECORDSTATE.Record_Added;

            var roleUsers = USERROLE_BLL.MyBLL.DAL.Select_All();
            var assignedRoles = roleUsers.Where(ru => ru.ROLEID == roleUser.ROLEID && ru.USERID == roleUser.USERID);
            if (assignedRoles.Count() > 0)
                throw new ApplicationException("Role Already Assigned !");
            else
            { 
                int RowsAffected = USERROLE_BLL.MyBLL.Save(roleUser);
                return RowsAffected;
            }
        }                   
    }
}