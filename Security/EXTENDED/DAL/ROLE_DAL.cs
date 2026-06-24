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
    public partial class ROLE_DAL : BASEDAL
    {         
        #region " Extended Functionalities."
      
        public List<ROLE> GetActiveRolesbyUser(int? UserID , int? AppId)
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT rol.*
                                        FROM xxs_UserRoles rolusr
                                        LEFT JOIN xxs_roles rol ON rolusr.RoleId = rol.Id
                                        WHERE rol.IsActive = 1
	                                        AND rol.AppId = "+AppId+ 
                                            @"AND rolusr.UserId =" + UserID;
                return this.Extract_Reader(cmd);
            }
        }


//        public List<ROLE> GetActiveRolesbyRight(int? RightID)
//        {
//            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
//            {
//                cmd.CommandText = @"SELECT rls.*
//                                      FROM  xxs_permissions prm,  xxs_roles rls
//                                     WHERE rls.ID = prm.RoleId                                      
//                                       AND rls.ISACTIVE = 'Y'
//                                       AND rls.appid = " + Securities.BLL.AppLevelInstance.AppID;

//                return this.Extract_Reader(cmd);
//            }
//        }
        
        #endregion       
       
    }
}
