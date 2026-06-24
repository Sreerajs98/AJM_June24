/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 6/15/2026 6:27:20 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using AJM.Entities.Queries;
using System.Collections.Generic;

namespace AJM.DataAccessLogic.Queries
{
     public partial class QUOTEPIVOT_DAL
     {
        #region "Singleton Implementation"

        private readonly static QUOTEPIVOT_DAL _singletonInstance = new QUOTEPIVOT_DAL();

        private QUOTEPIVOT_DAL()
        {
        }

        public static QUOTEPIVOT_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion

        /*
        public List<QUOTEPIVOT> GetQUOTEPIVOT()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
		SELECT 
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
              AND i.QuoteReceivedDate <= @EndDate
		";  
                return QUOTEPIVOT_DAL.Extract_Reader(cmd);
            }
        }
        */

        public static List<QUOTEPIVOT> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<QUOTEPIVOT> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<QUOTEPIVOT> _recs = new List<QUOTEPIVOT>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<QUOTEPIVOT> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<QUOTEPIVOT> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<QUOTEPIVOT> _recs = new List<QUOTEPIVOT>();
             try
             {
                 cmd.Connection = session.OpenConnection;
                 cmd.Transaction = session.ActiveTransaction;
                 _recs = Extract_Reader(cmd);
                 if (!(session.IsTransaction))
                 {
                     session.Commit();
                 }
             }
             catch (Exception ee)
             {
                 session.Rollback();
                 session.LogDataAccessErrors(ee);
                 throw ee;
             }
             return _recs;
         }
        
	public static List<QUOTEPIVOT> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<QUOTEPIVOT> recs = new List<QUOTEPIVOT>();
		QUOTEPIVOT rec ;
		while (rdr.Read())
		{
			rec = new QUOTEPIVOT();
			if(!rdr.IsDBNull(0))
				if(!string.IsNullOrEmpty(rdr[0].ToString()))
					rec.INQUIRYID = int.Parse(rdr[0].ToString());
			if(!rdr.IsDBNull(1))
				rec.COUNTRYNAME = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.EMPLOYEENAME = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				rec.AREAPREFIX = rdr[3].ToString();
			if(!rdr.IsDBNull(4))
				if(!string.IsNullOrEmpty(rdr[4].ToString()))
					rec.QUOTEYEAR = int.Parse(rdr[4].ToString());
			if(!rdr.IsDBNull(5))
				if(!string.IsNullOrEmpty(rdr[5].ToString()))
					rec.HOQ_NUMBER = int.Parse(rdr[5].ToString());
			if(!rdr.IsDBNull(6))
				rec.HOQCODE = rdr[6].ToString();
			if(!rdr.IsDBNull(7))
				if(!string.IsNullOrEmpty(rdr[7].ToString()))
					rec.QUOTEREVISION = int.Parse(rdr[7].ToString());
			if(!rdr.IsDBNull(8))
				rec.QUOTERECEIVEDDATE= rdr.GetDateTime(8);
			if(!rdr.IsDBNull(9))
				if(!string.IsNullOrEmpty(rdr[9].ToString()))
					rec.SALESMANAGERID = int.Parse(rdr[9].ToString());
			if(!rdr.IsDBNull(10))
				if(!string.IsNullOrEmpty(rdr[10].ToString()))
					rec.SALEENGINEERID = int.Parse(rdr[10].ToString());
			if(!rdr.IsDBNull(11))
				if(!string.IsNullOrEmpty(rdr[11].ToString()))
					rec.ESTENGINEERID = int.Parse(rdr[11].ToString());
			if(!rdr.IsDBNull(12))
				rec.QUOTERELEASEDDATE= rdr.GetDateTime(12);
			if(!rdr.IsDBNull(13))
				rec.INQUIRYTYPE = rdr[13].ToString();
			if(!rdr.IsDBNull(14))
				rec.INQUIRYSTATUS = rdr[14].ToString();
			if(!rdr.IsDBNull(15))
				rec.CONVERTEDTOJOBCODE = rdr[15].ToString();
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	