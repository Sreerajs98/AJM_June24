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
    public partial class ROLEPERMISSION_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<ROLEPERMISSION> Select_RolePermissions(int? RoleID)
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"SELECT rprm.*
                                      FROM xxs_rolepermissions rprm
                                     WHERE rprm.RoleId = " + RoleID;
                return this.Extract_Reader(cmd);
            }
        }

        public int Delete_RolePermissions(string formName, string controlType, string controlName, int? RoleID)
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT rolprm.*
                                        FROM xxs_rolepermissions rolprm
                                        WHERE rolprm.RoleId = @RoleID
	                                        AND rolprm.FORMNAME = @formName
	                                        AND rolprm.ControlType = @controlType
	                                        AND rolprm.ControlName = @controlName";
                cmd.Parameters.AddWithValue("@formName", formName);
                cmd.Parameters.AddWithValue("@controlType", controlType);
                cmd.Parameters.AddWithValue("@controlName", controlName);
                cmd.Parameters.AddWithValue("@RoleID", RoleID);
                ValidateParameters(cmd.Parameters);     
                var results = this.Extract_Reader(cmd);
                if (results.Count == 1)
                {
                    results[0].CurrentState = UtilityClasses.RECORDSTATE.Record_Deleted;
                    return SubmitChanges(results[0], DAL_MGR.CommonSession);
                }
                else
                    if (results.Count > 1)
                        throw new ApplicationException("More than one permission is found against same inputs");
                    else
                        throw new ApplicationException("No permission found to delete");
            }
        }

//        public List<ROLEPERMISSION> GetPermissionsByRole(int? RoleID)
//        {
//            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
//            {
//                cmd.CommandText = @"SELECT rprm.*
//                                      FROM xxs_rolepermissions rprm
//                                     WHERE rprm.RoleId = " + RoleID;
//                return this.Extract_Reader(cmd);
//            }
//        }

//        public List<ROLEPERMISSION> GetPermissionsByUser(int? UserID)
//        {
//            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
//            {
//                cmd.CommandText = @"SELECT rprm.*
//                                      FROM xxs_rolepermissions rprm
//                                     WHERE rprm.UserId" + UserID;
//                return this.Extract_Reader(cmd);
//            }
//        }
       
        #endregion       
       
    }
}
