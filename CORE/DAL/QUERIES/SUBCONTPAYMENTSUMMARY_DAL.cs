/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:03 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using AJM.Entities.Queries;
using System.Collections.Generic;

namespace AJM.DataAccessLogic.Queries
{
     public partial class SUBCONTPAYMENTSUMMARY_DAL
     {
        #region "Singleton Implementation"

        private readonly static SUBCONTPAYMENTSUMMARY_DAL _singletonInstance = new SUBCONTPAYMENTSUMMARY_DAL();

        private SUBCONTPAYMENTSUMMARY_DAL()
        {
        }

        public static SUBCONTPAYMENTSUMMARY_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<SUBCONTPAYMENTSUMMARY> GetSUBCONTPAYMENTSUMMARY()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    select * from SubContPaymentSummary
  ";  
                return SUBCONTPAYMENTSUMMARY_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<SUBCONTPAYMENTSUMMARY> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<SUBCONTPAYMENTSUMMARY> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<SUBCONTPAYMENTSUMMARY> _recs = new List<SUBCONTPAYMENTSUMMARY>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<SUBCONTPAYMENTSUMMARY> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<SUBCONTPAYMENTSUMMARY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<SUBCONTPAYMENTSUMMARY> _recs = new List<SUBCONTPAYMENTSUMMARY>();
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
        
	public static List<SUBCONTPAYMENTSUMMARY> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<SUBCONTPAYMENTSUMMARY> recs = new List<SUBCONTPAYMENTSUMMARY>();
		SUBCONTPAYMENTSUMMARY rec ;
		while (rdr.Read())
		{
			rec = new SUBCONTPAYMENTSUMMARY();
			if(!rdr.IsDBNull(0))
				rec.PHASECODE = rdr[0].ToString();
			if(!rdr.IsDBNull(1))
				rec.SUBCONTRACTORNAME = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.SUBCONTCURRENCY = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				if(!string.IsNullOrEmpty(rdr[3].ToString()))
					 rec.SUBCONTCURRENCYRATE = decimal.Parse(rdr[3].ToString());
			if(!rdr.IsDBNull(4))
				if(!string.IsNullOrEmpty(rdr[4].ToString()))
					 rec.SUBCONTRACTVALUE = decimal.Parse(rdr[4].ToString());
			if(!rdr.IsDBNull(5))
				if(!string.IsNullOrEmpty(rdr[5].ToString()))
					 rec.FUNCTIONALVALUE = decimal.Parse(rdr[5].ToString());
			if(!rdr.IsDBNull(6))
				if(!string.IsNullOrEmpty(rdr[6].ToString()))
					 rec.PAIDAMOUNT = decimal.Parse(rdr[6].ToString());
			if(!rdr.IsDBNull(7))
				if(!string.IsNullOrEmpty(rdr[7].ToString()))
					rec.SUBCONTRACTORID = int.Parse(rdr[7].ToString());
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	