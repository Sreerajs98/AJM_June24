/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:04 PM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using AJM.Entities.Queries;
using System.Collections.Generic;

namespace AJM.DataAccessLogic.Queries
{
     public partial class ENQUIRYSCHEDULE_DAL
     {
        #region "Singleton Implementation"

        private readonly static ENQUIRYSCHEDULE_DAL _singletonInstance = new ENQUIRYSCHEDULE_DAL();

        private ENQUIRYSCHEDULE_DAL()
        {
        }

        public static ENQUIRYSCHEDULE_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<ENQUIRYSCHEDULE> GetENQUIRYSCHEDULE()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    select * from EnquirySchedule
  ";  
                return ENQUIRYSCHEDULE_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<ENQUIRYSCHEDULE> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<ENQUIRYSCHEDULE> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<ENQUIRYSCHEDULE> _recs = new List<ENQUIRYSCHEDULE>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<ENQUIRYSCHEDULE> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<ENQUIRYSCHEDULE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<ENQUIRYSCHEDULE> _recs = new List<ENQUIRYSCHEDULE>();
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
        
	public static List<ENQUIRYSCHEDULE> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<ENQUIRYSCHEDULE> recs = new List<ENQUIRYSCHEDULE>();
		ENQUIRYSCHEDULE rec ;
		while (rdr.Read())
		{
			rec = new ENQUIRYSCHEDULE();
			if(!rdr.IsDBNull(0))
				rec.DESIGNENGINEER = rdr[0].ToString();
			if(!rdr.IsDBNull(1))
				rec.HOQCODE = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.COUNTRYCODE = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				rec.NUMBEROFBUILDINGS = rdr[3].ToString();
			if(!rdr.IsDBNull(4))
				if(!string.IsNullOrEmpty(rdr[4].ToString()))
					rec.QUOTEREVISION = int.Parse(rdr[4].ToString());
			if(!rdr.IsDBNull(5))
				rec.SALESMANAGER = rdr[5].ToString();
			if(!rdr.IsDBNull(6))
				rec.SALESENGINEER = rdr[6].ToString();
			if(!rdr.IsDBNull(7))
				rec.QUOTERECEIVEDDATE= rdr.GetDateTime(7);
			if(!rdr.IsDBNull(8))
				if(!string.IsNullOrEmpty(rdr[8].ToString()))
					rec.NOOFDAYS = int.Parse(rdr[8].ToString());
			if(!rdr.IsDBNull(9))
				rec.QUOTESCHEDULEDDATE= rdr.GetDateTime(9);
			if(!rdr.IsDBNull(10))
				rec.PROGRESSSTATUS = rdr[10].ToString();
			if(!rdr.IsDBNull(11))
				rec.QUOTERELEASEDDATE= rdr.GetDateTime(11);
			if(!rdr.IsDBNull(12))
				rec.ESTIMATIONNOTES = rdr[12].ToString();
			if(!rdr.IsDBNull(13))
				rec.CONVERTEDTOJOBCODE = rdr[13].ToString();
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	