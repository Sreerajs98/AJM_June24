/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:19 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ACTIVITYCONFIG_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ACTIVITYCONFIG> Select_All()
        {
            string query = "Select * from  ActivityConfig Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ACTIVITYCONFIG SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public ACTIVITYCONFIG SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from ActivityConfig where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<ACTIVITYCONFIG> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ACTIVITYCONFIG> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ACTIVITYCONFIG> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ACTIVITYCONFIG> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ACTIVITYCONFIG> SelectByQuery(string QueryString, DAL_MGR session)
        {
           using (SqlCommand cmd = session.CreateCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = QueryString;
                return SafeExtractReader(cmd, session);                
            }
        }        
        
        #endregion    
        
        #region "Processor Methods"

        private List<ACTIVITYCONFIG> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ACTIVITYCONFIG> lst = null;
            try
            {
                cmd.Transaction = session.ActiveTransaction;
                cmd.Connection = session.OpenConnection;
                lst = Extract_Reader(cmd);
                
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
            return lst;
        }           
        
        private List<ACTIVITYCONFIG> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ACTIVITYCONFIG> _activityconfigs = new  List<ACTIVITYCONFIG>();
            ACTIVITYCONFIG _activityconfig;
            
            while (rdr.Read())
            {
   				_activityconfig = new ACTIVITYCONFIG();
				_activityconfig.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_activityconfig.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIVITYID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ACTIVITYID")].ToString()))
							_activityconfig.ACTIVITYID = int.Parse(rdr["ACTIVITYID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIVITYACTIONID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ACTIVITYACTIONID")].ToString()))
							_activityconfig.ACTIVITYACTIONID = int.Parse(rdr["ACTIVITYACTIONID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCEDESIREDSTATUS")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SOURCEDESIREDSTATUS")].ToString()))
							_activityconfig.SOURCEDESIREDSTATUS = int.Parse(rdr["SOURCEDESIREDSTATUS"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_activityconfig.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SORTORDER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SORTORDER")].ToString()))
							_activityconfig.SORTORDER = int.Parse(rdr["SORTORDER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCETYPE")))
						_activityconfig.SOURCETYPE = rdr["SOURCETYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DEPARTMENT")))
						_activityconfig.DEPARTMENT = rdr["DEPARTMENT"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_activityconfig.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_activityconfig.SuspendNotifications = false;
				_activityconfigs.Add(_activityconfig);
            }
            rdr.Close();           
            return  _activityconfigs;             
        }

        #endregion
    }
}
