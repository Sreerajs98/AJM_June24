/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 3/19/2025 12:53:15 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class ENQUIRYSCHEDULE_DAL
     {
        public List<ENQUIRYSCHEDULE> GetENQUIRYSCHEDULE()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"    select * from EnquirySchedule  ";  
                return ENQUIRYSCHEDULE_DAL.Extract_Reader(cmd);
            }
        }      
    }
}
