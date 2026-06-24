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
     public partial class APPROVALWEIGHTSUMMARY_DAL
     {
        #region "Singleton Implementation"

        private readonly static APPROVALWEIGHTSUMMARY_DAL _singletonInstance = new APPROVALWEIGHTSUMMARY_DAL();

        private APPROVALWEIGHTSUMMARY_DAL()
        {
        }

        public static APPROVALWEIGHTSUMMARY_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<APPROVALWEIGHTSUMMARY> GetAPPROVALWEIGHTSUMMARY()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT  ph.BuildingCode
    ,ph.PhaseCode
    ,ph.PhaseRevision
    ,ph.EstimatedWeight
    ,pheng.BOMWeight
    FROM  WorkflowTrans rwfTrans
    Left join Request req on rwfTrans.ReqId = req.Id
    Left join RequestDetails reqDtl on req.Id = reqDtl.RequestId
    Left join Phases ph on ph.PhaseCode = reqDtl.TargetPhaseCode and ph.PhaseRevision = reqDtl.TargetPhaseRev
    LEFT JOIN PhaseEngInfo pheng ON ph.PhaseCode = pheng.PhaseCode
    AND ph.PhaseRevision = pheng.PhaseEngRev
    --WHERE rwfTrans.Id = 309
  ";  
                return APPROVALWEIGHTSUMMARY_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<APPROVALWEIGHTSUMMARY> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<APPROVALWEIGHTSUMMARY> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<APPROVALWEIGHTSUMMARY> _recs = new List<APPROVALWEIGHTSUMMARY>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<APPROVALWEIGHTSUMMARY> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<APPROVALWEIGHTSUMMARY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<APPROVALWEIGHTSUMMARY> _recs = new List<APPROVALWEIGHTSUMMARY>();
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
        
	public static List<APPROVALWEIGHTSUMMARY> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<APPROVALWEIGHTSUMMARY> recs = new List<APPROVALWEIGHTSUMMARY>();
		APPROVALWEIGHTSUMMARY rec ;
		while (rdr.Read())
		{
			rec = new APPROVALWEIGHTSUMMARY();
			if(!rdr.IsDBNull(0))
				rec.BUILDINGCODE = rdr[0].ToString();
			if(!rdr.IsDBNull(1))
				rec.PHASECODE = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				if(!string.IsNullOrEmpty(rdr[2].ToString()))
					rec.PHASEREVISION = int.Parse(rdr[2].ToString());
			if(!rdr.IsDBNull(3))
				if(!string.IsNullOrEmpty(rdr[3].ToString()))
					 rec.ESTIMATEDWEIGHT = decimal.Parse(rdr[3].ToString());
			if(!rdr.IsDBNull(4))
				if(!string.IsNullOrEmpty(rdr[4].ToString()))
					 rec.BOMWEIGHT = decimal.Parse(rdr[4].ToString());
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	