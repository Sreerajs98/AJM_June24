
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class MTRENTITY_DAL
     {
        public List<MTRENTITY> GetMTRENTITIES()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"SELECT * FROM MTR_VIEW";  
                return MTRENTITY_DAL.Extract_Reader(cmd);
            }
        }      
    }
}
