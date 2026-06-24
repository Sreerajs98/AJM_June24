/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 12/29/2025 4:27:42 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class MTRREVISED_DAL
     {
         public List<MTRREVISED> GetMTRREVISED()
         {
             using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
             {
                 cmd.CommandText = @"  SELECT * FROM MTR_REVISED";
                 cmd.CommandTimeout = 120;
                 return MTRREVISED_DAL.Extract_Reader(cmd);
             }
         }

         public List<MTRREVISED> GetMtrRevised_CompletedJobsOnly()
         {
             using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
             {
                 cmd.CommandText = @"Sp_GetMTR_Revised_ByCompletion";
                 cmd.CommandType = System.Data.CommandType.StoredProcedure;
                 cmd.Parameters.AddWithValue("OnlyCompleted", "1");
                 cmd.CommandTimeout = 120;
                 return MTRREVISED_DAL.Extract_Reader(cmd);
             }
         }

         public List<MTRREVISED> GetMtrRevised_RunningJobsOnly()
         {
             using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
             {
                 cmd.CommandText = @"Sp_GetMTR_Revised_ByCompletion";
                 cmd.CommandType = System.Data.CommandType.StoredProcedure;
                 cmd.Parameters.AddWithValue("OnlyCompleted", "0");
                 cmd.CommandTimeout = 120;
                 return MTRREVISED_DAL.Extract_Reader(cmd);
             }
         }     
    }
}
