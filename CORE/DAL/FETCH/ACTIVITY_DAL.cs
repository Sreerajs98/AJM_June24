/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:17 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ACTIVITY_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ACTIVITY> Select_All()
        {
            string query = "Select * from  Activities Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ACTIVITY SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public ACTIVITY SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Activities where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<ACTIVITY> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ACTIVITY> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ACTIVITY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ACTIVITY> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ACTIVITY> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ACTIVITY> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ACTIVITY> lst = null;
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
        
        private List<ACTIVITY> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ACTIVITY> _activities = new  List<ACTIVITY>();
            ACTIVITY _activity;
            
            while (rdr.Read())
            {
   				_activity = new ACTIVITY();
				_activity.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_activity.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIVITYNAME")))
						_activity.ACTIVITYNAME = rdr["ACTIVITYNAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_activity.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_activity.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_activity.SuspendNotifications = false;
				_activities.Add(_activity);
            }
            rdr.Close();           
            return  _activities;             
        }

        #endregion
    }
}
