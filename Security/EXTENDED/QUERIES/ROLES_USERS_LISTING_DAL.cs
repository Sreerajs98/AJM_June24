using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
using Securities.DataAccessLogic;

namespace Securities.DataAccessLogic.Queries
{	public partial class ROLES_USERS_LISTING_DAL
	{
    public static List<ROLES_USERS_LISTING> GetRoleUsersListing()
    {
        
        using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
        {
            cmd.CommandText = @"  SELECT  rls.NAME AS ROLE, usr.Name as UserName,
                                          ru.assigneddate, ru.isactive, ru.remarks, ru.ID
                                    FROM  xxs_USER usr, xxs_roleUser ru, xxs_rolesinfo rls
                                    WHERE usr.ID = ru.userid AND ru.roleid = rls.ID";
            return ROLES_USERS_LISTING_DAL.Extract_Reader(cmd);

        }
    }
	}
}
	
