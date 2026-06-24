/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 6/15/2026 6:27:20 PM
--------------------------------------------------*/

using AJM.Entities.Queries;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace AJM.DataAccessLogic.Queries
{
     public partial class QUOTEPIVOT_DAL
     {
        public List<QUOTEPIVOT> GetQUOTEPIVOT(DateTime? StartDate, DateTime? EndDate, string EmpType)
        {
            if (string.IsNullOrWhiteSpace(EmpType))
                throw new ArgumentException("Employee Type cannot be null.", nameof(EmpType));

            // Using ??= (Null-Coalescing Assignment)
            // If StartDate is null, assign it MinValue. If it has a value, do nothing.
            StartDate ??= DateTime.MinValue;
            EndDate ??= DateTime.MaxValue;

            if (StartDate > EndDate)
                throw new ArgumentException("Start Date cannot be later than End Date.");

            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"  SELECT
                                            i.Id AS InquiryId,
                                            cr.Country AS CountryName,
                                            el.EmpName AS EmployeeName,
                                            i.AreaPrefix,
                                            i.QuoteYear,
                                            i.HOQ_Number,
                                            i.HOQCode,
                                            i.QuoteRevision,
                                            i.QuoteReceivedDate,
                                            i.SALESMANAGERID,
                                            i.SALEENGINEERID,
                                            i.EstEngineerId,
                                            i.QuoteReleasedDate,
                                            i.InquiryType,
                                            i.InquiryStatus,
                                            i.ConvertedToJobCode
                                        FROM [PimProd].[dbo].[Inquiries] i
                                        INNER JOIN [PimProd].[dbo].[CountryRegions] cr
                                            ON i.AreaPrefix = cr.CountryCode
                                        INNER JOIN [PimProd].[dbo].[EmpLookups] el
                                            ON (CASE WHEN @EmpType = 'SalesManager' THEN i.SALESMANAGERID ELSE i.SALEENGINEERID END) = el.Id
                                        WHERE i.IsActive = 1
                                          AND el.IsActive = 1
                                          AND el.EmpType = @EmpType
                                          AND i.QuoteReceivedDate >= @StartDate
                                          AND i.QuoteReceivedDate <= @EndDate";

                cmd.Parameters.Add(new SqlParameter("@EmpType", SqlDbType.NVarChar, 50) { Value = EmpType });

                // Because of ??= above, StartDate and EndDate are guaranteed to have values here
                cmd.Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime2) { Value = StartDate });
                cmd.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime2) { Value = EndDate });

                return QUOTEPIVOT_DAL.Extract_Reader(cmd);
            }
        }      
    }
}
