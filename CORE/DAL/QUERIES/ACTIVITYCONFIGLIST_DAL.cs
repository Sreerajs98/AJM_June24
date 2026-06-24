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
     public partial class ACTIVITYCONFIGLIST_DAL
     {
        #region "Singleton Implementation"

        private readonly static ACTIVITYCONFIGLIST_DAL _singletonInstance = new ACTIVITYCONFIGLIST_DAL();

        private ACTIVITYCONFIGLIST_DAL()
        {
        }

        public static ACTIVITYCONFIGLIST_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }

        #endregion
        
        /*
        public List<ACTIVITYCONFIGLIST> GetACTIVITYCONFIGLIST()
        {
            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
            {
                cmd.CommandText = @"
    SELECT actConfg.Id
    ,act.ActivityName
    ,actActn.ActionName
    ,stsActn.StatusCode AS SourceDesiredStatus
    ,actConfg.Department
    ,actConfg.SourceType
    FROM ActivityConfig actConfg
    LEFT JOIN Activities act ON actConfg.ActivityId = act.Id
    LEFT JOIN ActivityActions actActn ON actConfg.ActivityActionId = actActn.Id
    LEFT JOIN StatusConfig stsActn ON actConfg.SourceDesiredStatus = stsActn.Id
    AND actConfg.IsActive = stsActn.IsActive
    WHERE actConfg.IsActive = 1
    ORDER BY act.ActivityName , actConfg.SortOrder
  ";  
                return ACTIVITYCONFIGLIST_DAL.Extract_Reader(cmd);
            }
        }
        */
        
         public static List<ACTIVITYCONFIGLIST> SelectByQuery(string QueryString)
         {
             return SelectByQuery(QueryString, DAL_MGR.CommonSession);
         }
         public static List<ACTIVITYCONFIGLIST> SelectByQuery(string QueryString, DAL_MGR session)
         {
             List<ACTIVITYCONFIGLIST> _recs = new List<ACTIVITYCONFIGLIST>();
             using (SqlCommand cmd = session.CreateCommand())
             {
                 cmd.CommandType = CommandType.Text;
                 cmd.CommandText = QueryString;
                 _recs = SelectByCommand(cmd, session);
             }
             return _recs;
         }
         public static List<ACTIVITYCONFIGLIST> SelectByCommand(SqlCommand cmd)
         {
             return SelectByCommand(cmd, DAL_MGR.CommonSession);
         }
         public static List<ACTIVITYCONFIGLIST> SelectByCommand(SqlCommand cmd, DAL_MGR session)
         {
             List<ACTIVITYCONFIGLIST> _recs = new List<ACTIVITYCONFIGLIST>();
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
        
	public static List<ACTIVITYCONFIGLIST> Extract_Reader(SqlCommand cmd)
	{
		SqlDataReader rdr = cmd.ExecuteReader();
		List<ACTIVITYCONFIGLIST> recs = new List<ACTIVITYCONFIGLIST>();
		ACTIVITYCONFIGLIST rec ;
		while (rdr.Read())
		{
			rec = new ACTIVITYCONFIGLIST();
			if(!rdr.IsDBNull(0))
				if(!string.IsNullOrEmpty(rdr[0].ToString()))
					rec.ID = int.Parse(rdr[0].ToString());
			if(!rdr.IsDBNull(1))
				rec.ACTIVITYNAME = rdr[1].ToString();
			if(!rdr.IsDBNull(2))
				rec.ACTIONNAME = rdr[2].ToString();
			if(!rdr.IsDBNull(3))
				rec.SOURCEDESIREDSTATUS = rdr[3].ToString();
			if(!rdr.IsDBNull(4))
				rec.DEPARTMENT = rdr[4].ToString();
			if(!rdr.IsDBNull(5))
				rec.SOURCETYPE = rdr[5].ToString();
			recs.Add(rec);
			}
			rdr.Close();
			cmd.Connection.Close();
			return recs;
		}
    }
}
	