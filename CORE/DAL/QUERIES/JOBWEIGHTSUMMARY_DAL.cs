/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 5/15/2026 10:02:29 AM
--------------------------------------------------*/

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using AJM.Entities.Queries;
using System.Collections.Generic;

namespace AJM.DataAccessLogic.Queries
{
     public partial class JOBWEIGHTSUMMARY_DAL
     {
        #region "Singleton Implementation"

        private readonly static JOBWEIGHTSUMMARY_DAL _singletonInstance = new JOBWEIGHTSUMMARY_DAL();

        private JOBWEIGHTSUMMARY_DAL()
        {
        }

        public static JOBWEIGHTSUMMARY_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<JOBWEIGHTSUMMARY> GetJOBWEIGHTSUMMARY()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT BuildingCode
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
  ";  
                return JOBWEIGHTSUMMARY_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<JOBWEIGHTSUMMARY> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<JOBWEIGHTSUMMARY> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<JOBWEIGHTSUMMARY> _recs = new List<JOBWEIGHTSUMMARY>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<JOBWEIGHTSUMMARY> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<JOBWEIGHTSUMMARY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<JOBWEIGHTSUMMARY> _recs = new List<JOBWEIGHTSUMMARY>();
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
        
	public static List<JOBWEIGHTSUMMARY> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<JOBWEIGHTSUMMARY> recs = new List<JOBWEIGHTSUMMARY>();
		JOBWEIGHTSUMMARY rec ;
		while (rdr.Read())
		{
			rec = new JOBWEIGHTSUMMARY();
			if(!rdr.IsDBNull(0))
				rec.BUILDINGCODE = rdr[0].ToString();
			if(!rdr.IsDBNull(1))
				rec.PHASECODE = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.PHASESTATUS = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				rec.FINANCESTATUS = rdr[3].ToString();
			if(!rdr.IsDBNull(4))
				rec.PHASEDESCRIPTION = rdr[4].ToString();
			if(!rdr.IsDBNull(5))
				rec.MFGUNITCODE = rdr[5].ToString();
			if(!rdr.IsDBNull(6))
				if(!string.IsNullOrEmpty(rdr[6].ToString()))
					 rec.ESTIMATEDWEIGHT = decimal.Parse(rdr[6].ToString());
			if(!rdr.IsDBNull(7))
				if(!string.IsNullOrEmpty(rdr[7].ToString()))
					 rec.BOMWEIGHT = decimal.Parse(rdr[7].ToString());
			if(!rdr.IsDBNull(8))
				if(!string.IsNullOrEmpty(rdr[8].ToString()))
					 rec.SHIPPEDWEIGHT = decimal.Parse(rdr[8].ToString());
			if(!rdr.IsDBNull(9))
				rec.CURRENTAPPROVALSTATUS = rdr[9].ToString();
			if(!rdr.IsDBNull(10))
				if(!string.IsNullOrEmpty(rdr[10].ToString()))
					rec.REQUESTID = int.Parse(rdr[10].ToString());
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	