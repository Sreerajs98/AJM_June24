using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{
    public partial class ROLES_LISTING_APPLICATIONWISE_DAL
	{
        public static List<ROLES_LISTING_APPLICATIONWISE> GetApplicationwiseRolesListing()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT ri.NAME AS rolename, ri.description AS roledescription,
                                             ai.NAME AS applicationname, ai.description AS applicationdescription, ri.id as roleID
                                        FROM xxs_rolesinfo ri, xxs_APPLICATION ai
                                       WHERE ri.appid = ai.ID";
                return ROLES_LISTING_APPLICATIONWISE_DAL.Extract_Reader(cmd);

            }
        }
    }
}
	
