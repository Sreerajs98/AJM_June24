using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class JOBWEIGHTSUMMARY_DAL
     {
        public List<JOBWEIGHTSUMMARY> GetJOBWEIGHTSUMMARY(string JobCode)
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
               cmd.CommandText = @"SELECT  BuildingCode
                                          ,PhaseCode
                                          ,PhaseStatus
                                          ,FinanceStatus
                                          ,PhaseDescription
                                          ,MfgUnitCode
                                          ,EstimatedWeight
                                          ,BOMWeight
                                          ,ShippedWeight
                                          ,CurrentApprovalStatus
                                          ,RequestId
                                      FROM JobWeightSummary
                                     WHERE PhaseCode LIKE '" + JobCode+ @"%'
                                     ORDER BY PhaseCode";  
                return JOBWEIGHTSUMMARY_DAL.Extract_Reader(cmd);
            }
        }      
    }
}
