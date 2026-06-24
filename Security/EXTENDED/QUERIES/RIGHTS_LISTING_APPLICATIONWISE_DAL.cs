using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;
namespace Securities.DataAccessLogic.Queries
{
    public partial class RIGHTS_LISTING_APPLICATIONWISE_DAL
    {
        public static List<RIGHTS_LISTING_APPLICATIONWISE> GetApplicationwiseRightsListing()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT ri.formname, ri.controltype, ri.controlname,
                                             ai.NAME AS applicationname, ai.description AS applicationdescription,
                                             ri.ID AS rightid
                                        FROM xxs_rightsinfo ri, xxs_APPLICATION ai
                                       WHERE ri.appid = ai.ID";
                return RIGHTS_LISTING_APPLICATIONWISE_DAL.Extract_Reader(cmd);

            }
        }
    }
}
	
