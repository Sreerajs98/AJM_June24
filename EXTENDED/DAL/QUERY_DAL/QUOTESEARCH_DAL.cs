
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities.Queries;

namespace AJM.DataAccessLogic.Queries
{
     public partial class QUOTESEARCH_DAL
     {
        public List<QUOTESEARCH> GetQUOTESEARCH()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"SELECT Q.Id
                                    ,Q.HOQCode
                                    ,Q.InquiryStatus
                                    ,Q.QuoteRevision
                                    ,emp.EmpName AS SalesEngineer
                                    ,Q.QuoteReceivedDate
                                    ,Q.RevisionNotes
                                    ,soff.OfficeName AS SalesOffice
                                    ,roff.OfficeName AS RegionalOffice
                                    FROM inquiries q
                                    LEFT JOIN OfficeLookups soff ON q.SalesOfficeId = soff.Id
                                    LEFT JOIN OfficeLookups roff ON q.RegionalOfficeId = roff.Id
                                    LEFT JOIN EmpLookups emp ON q.SaleEngineerId = emp.Id
                                    order by id desc";  
                return QUOTESEARCH_DAL.Extract_Reader(cmd);
            }
        }      
    }
}
