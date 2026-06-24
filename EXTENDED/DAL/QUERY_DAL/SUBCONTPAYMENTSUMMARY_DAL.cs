
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class SUBCONTPAYMENTSUMMARY_DAL
     {
        public List<SUBCONTPAYMENTSUMMARY> GetSUBCONTPAYMENTSUMMARY()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @" select * from SubContPaymentSummary ";  
                return SUBCONTPAYMENTSUMMARY_DAL.Extract_Reader(cmd);
            }
        }      

        public List<SUBCONTPAYMENTSUMMARY> GetSUBCONTPAYMENTSUMMARY(string JobCode)
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @" select * from SubContPaymentSummary where phasecode like '"+JobCode+"%'";  
               //   ValidateParameters(cmd.Parameters);
                return SUBCONTPAYMENTSUMMARY_DAL.Extract_Reader(cmd);
            }
        }      
    }
}

