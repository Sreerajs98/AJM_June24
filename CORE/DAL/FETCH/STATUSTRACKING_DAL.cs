/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:01 PM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class STATUSTRACKING_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<STATUSTRACKING> SelectByFK_ActivityPlanId(int? inpActivityPlanId)
        {
            string query = "Select * from StatusTrackings where ActivityPlanId = @inpActivityPlanId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpActivityPlanId",inpActivityPlanId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<STATUSTRACKING> Select_All()
        {
            string query = "Select * from  StatusTrackings Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public STATUSTRACKING SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public STATUSTRACKING SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from StatusTrackings where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<STATUSTRACKING> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<STATUSTRACKING> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<STATUSTRACKING> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<STATUSTRACKING> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<STATUSTRACKING> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<STATUSTRACKING> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<STATUSTRACKING> lst = null;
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
        
        private List<STATUSTRACKING> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<STATUSTRACKING> _statustrackings = new  List<STATUSTRACKING>();
            STATUSTRACKING _statustracking;
            
            while (rdr.Read())
            {
   				_statustracking = new STATUSTRACKING();
				_statustracking.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_statustracking.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASECODE")))
						_statustracking.PHASECODE = rdr["PHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASEREV")].ToString()))
							_statustracking.PHASEREV = int.Parse(rdr["PHASEREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BRFREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BRFREV")].ToString()))
							_statustracking.BRFREV = int.Parse(rdr["BRFREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("STATUSCONFIGID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("STATUSCONFIGID")].ToString()))
							_statustracking.STATUSCONFIGID = int.Parse(rdr["STATUSCONFIGID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIVITYSTATUSCODE")))
						_statustracking.ACTIVITYSTATUSCODE = rdr["ACTIVITYSTATUSCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIONDATE")))
						_statustracking.ACTIONDATE=DateTime.Parse(rdr["ACTIONDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_statustracking.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_statustracking.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_statustracking.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_statustracking.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIVITYPLANID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ACTIVITYPLANID")].ToString()))
							_statustracking.ACTIVITYPLANID = int.Parse(rdr["ACTIVITYPLANID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_statustracking.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_statustracking.SuspendNotifications = false;
				_statustrackings.Add(_statustracking);
            }
            rdr.Close();           
            return  _statustrackings;             
        }

        #endregion
    }
}
