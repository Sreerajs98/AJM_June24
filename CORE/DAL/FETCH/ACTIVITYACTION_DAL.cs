/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:18 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ACTIVITYACTION_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ACTIVITYACTION> Select_All()
        {
            string query = "Select * from  ActivityActions Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ACTIVITYACTION SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public ACTIVITYACTION SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from ActivityActions where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<ACTIVITYACTION> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ACTIVITYACTION> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ACTIVITYACTION> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ACTIVITYACTION> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ACTIVITYACTION> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ACTIVITYACTION> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ACTIVITYACTION> lst = null;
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
        
        private List<ACTIVITYACTION> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ACTIVITYACTION> _activityactions = new  List<ACTIVITYACTION>();
            ACTIVITYACTION _activityaction;
            
            while (rdr.Read())
            {
   				_activityaction = new ACTIVITYACTION();
				_activityaction.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_activityaction.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTIONNAME")))
						_activityaction.ACTIONNAME = rdr["ACTIONNAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_activityaction.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_activityaction.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_activityaction.SuspendNotifications = false;
				_activityactions.Add(_activityaction);
            }
            rdr.Close();           
            return  _activityactions;             
        }

        #endregion
    }
}
