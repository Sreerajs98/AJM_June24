/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities;

namespace Securities.DataAccessLogic
{
    public partial class APPUSER_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<APPUSER> SelectByFK_Userid(int? inpUSERID)
        {
            string query = "Select * from XXS_AppUsers where USERID = @inpUSERID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpUSERID",inpUSERID);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<APPUSER> Select_All()
        {
            string query = "Select * from  XXS_AppUsers Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public APPUSER SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public APPUSER SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_AppUsers where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<APPUSER> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<APPUSER> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<APPUSER> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<APPUSER> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<APPUSER> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<APPUSER> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<APPUSER> lst = null;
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
        
        private List<APPUSER> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<APPUSER> _appusers = new  List<APPUSER>();
            APPUSER _appuser;
            
            while (rdr.Read())
            {
   				_appuser = new APPUSER();
				_appuser.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_appuser.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						if(!String.IsNullOrEmpty(rdr[1].ToString()))
							_appuser.APPID = int.Parse(rdr[1].ToString());
					if(!rdr.IsDBNull(2))
						if(!String.IsNullOrEmpty(rdr[2].ToString()))
							_appuser.USERID = int.Parse(rdr[2].ToString());
					if(!rdr.IsDBNull(3))
						_appuser.ASSIGNEDDATE= rdr.GetDateTime(3);
					if(!rdr.IsDBNull(4))
						_appuser.REMARKS = rdr[4].ToString();
					if(!rdr.IsDBNull(5))
						_appuser.ISACTIVE = bool.Parse(rdr[5].ToString());

				_appuser.SuspendNotifications = false;
				_appusers.Add(_appuser);
            }
            rdr.Close();           
            return  _appusers;             
        }

        #endregion
    }
}
