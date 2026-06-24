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
    public partial class ACTIVITYPLAN_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ACTIVITYPLAN> Select_All()
        {
            string query = "Select * from  ActivityPlans Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ACTIVITYPLAN SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public ACTIVITYPLAN SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from ActivityPlans where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<ACTIVITYPLAN> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ACTIVITYPLAN> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ACTIVITYPLAN> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ACTIVITYPLAN> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ACTIVITYPLAN> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ACTIVITYPLAN> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ACTIVITYPLAN> lst = null;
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
        
        private List<ACTIVITYPLAN> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ACTIVITYPLAN> _activityplans = new  List<ACTIVITYPLAN>();
            ACTIVITYPLAN _activityplan;
            
            while (rdr.Read())
            {
   				_activityplan = new ACTIVITYPLAN();
				_activityplan.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_activityplan.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCETYPE")))
						_activityplan.SOURCETYPE = rdr["SOURCETYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCECODE")))
						_activityplan.SOURCECODE = rdr["SOURCECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCEREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SOURCEREV")].ToString()))
							_activityplan.SOURCEREV = int.Parse(rdr["SOURCEREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BRF_REVNO")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BRF_REVNO")].ToString()))
							_activityplan.BRF_REVNO = int.Parse(rdr["BRF_REVNO"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIVITYID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ACTIVITYID")].ToString()))
							_activityplan.ACTIVITYID = int.Parse(rdr["ACTIVITYID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIVITYACTIONID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ACTIVITYACTIONID")].ToString()))
							_activityplan.ACTIVITYACTIONID = int.Parse(rdr["ACTIVITYACTIONID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIONDATE")))
						_activityplan.ACTIONDATE=DateTime.Parse(rdr["ACTIONDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("INITIATINGDEPT")))
						_activityplan.INITIATINGDEPT = rdr["INITIATINGDEPT"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("TARGETSTATUSID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("TARGETSTATUSID")].ToString()))
							_activityplan.TARGETSTATUSID = int.Parse(rdr["TARGETSTATUSID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_activityplan.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_activityplan.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_activityplan.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_activityplan.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_activityplan.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_activityplan.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_activityplan.SuspendNotifications = false;
				_activityplans.Add(_activityplan);
            }
            rdr.Close();           
            return  _activityplans;             
        }

        #endregion
    }
}
