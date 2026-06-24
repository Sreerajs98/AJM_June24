
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class ACTIVITYCONFIGLIST_DAL
     {
        public List<ACTIVITYCONFIGLIST> GetACTIVITYACTIONSLIST()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT actConfg.Id
	                                        ,act.ActivityName
	                                        ,actActn.ActionName
	                                        ,stsActn.StatusCode AS SourceDesiredStatus
	                                        ,actConfg.Department
	                                        ,actConfg.SourceType
                                        FROM ActivityConfig actConfg
                                        LEFT JOIN Activities act ON actConfg.ActivityId = act.Id
                                        LEFT JOIN ActivityActions actActn ON actConfg.ActivityActionId = actActn.Id
                                        LEFT JOIN StatusConfig stsActn ON actConfg.SourceDesiredStatus = stsActn.Id
	                                        AND actConfg.IsActive = stsActn.IsActive
                                        WHERE actConfg.IsActive = 1
                                        ORDER BY act.ActivityName , actConfg.SortOrder";  

                return ACTIVITYCONFIGLIST_DAL.Extract_Reader(cmd);
            }
        }      
    }
}
