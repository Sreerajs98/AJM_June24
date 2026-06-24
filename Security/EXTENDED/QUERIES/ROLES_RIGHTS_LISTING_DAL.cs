using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{	public partial class ROLES_RIGHTS_LISTING_DAL
	{
		public static List<ROLES_RIGHTS_LISTING> GetRoleRightListing()
		{
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT   rls.NAME AS ROLE, rgts.formname,
                                               rgts.controlname REVOKED_CONTROL_NAME, rr.assigneddate, rr.isactive,
                                               rr.remarks, rr.ID
                                          FROM xxs_rightsinfo rgts, xxs_rolerights rr, xxs_rolesinfo rls
                                         WHERE rgts.ID = rr.rightid AND rr.roleid = rls.ID";
                return ROLES_RIGHTS_LISTING_DAL.Extract_Reader(cmd);

            }
		}
	}
}
	
