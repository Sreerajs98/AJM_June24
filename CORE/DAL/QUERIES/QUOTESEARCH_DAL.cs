/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:06 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using AJM.Entities.Queries;
using System.Collections.Generic;

namespace AJM.DataAccessLogic.Queries
{
     public partial class QUOTESEARCH_DAL
     {
        #region "Singleton Implementation"

        private readonly static QUOTESEARCH_DAL _singletonInstance = new QUOTESEARCH_DAL();

        private QUOTESEARCH_DAL()
        {
        }

        public static QUOTESEARCH_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<QUOTESEARCH> GetQUOTESEARCH()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT Q.Id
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
    order by id desc
  ";  
                return QUOTESEARCH_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<QUOTESEARCH> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<QUOTESEARCH> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<QUOTESEARCH> _recs = new List<QUOTESEARCH>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<QUOTESEARCH> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<QUOTESEARCH> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<QUOTESEARCH> _recs = new List<QUOTESEARCH>();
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
        
	public static List<QUOTESEARCH> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<QUOTESEARCH> recs = new List<QUOTESEARCH>();
		QUOTESEARCH rec ;
		while (rdr.Read())
		{
			rec = new QUOTESEARCH();
			if(!rdr.IsDBNull(0))
				if(!string.IsNullOrEmpty(rdr[0].ToString()))
					rec.ID = int.Parse(rdr[0].ToString());
			if(!rdr.IsDBNull(1))
				rec.HOQCODE = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.INQUIRYSTATUS = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				if(!string.IsNullOrEmpty(rdr[3].ToString()))
					rec.QUOTEREVISION = int.Parse(rdr[3].ToString());
			if(!rdr.IsDBNull(4))
				rec.SALESENGINEER = rdr[4].ToString();
			if(!rdr.IsDBNull(5))
				rec.QUOTERECEIVEDDATE= rdr.GetDateTime(5);
			if(!rdr.IsDBNull(6))
				rec.REVISIONNOTES = rdr[6].ToString();
			if(!rdr.IsDBNull(7))
				rec.SALESOFFICE = rdr[7].ToString();
			if(!rdr.IsDBNull(8))
				rec.REGIONALOFFICE = rdr[8].ToString();
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	