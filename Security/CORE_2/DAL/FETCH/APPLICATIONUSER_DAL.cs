/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities;

namespace Securities.DataAccessLogic
{
    public partial class APPLICATIONUSER_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<APPLICATIONUSER> SelectByFK_Userid(int? inpUSERID)
        {
            string query = "Select * from XXS_APPLICATIONUSER where USERID = @inpUSERID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpUSERID",inpUSERID);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<APPLICATIONUSER> Select_All()
        {
            string query = "Select * from  XXS_APPLICATIONUSER Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public APPLICATIONUSER SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public APPLICATIONUSER SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_APPLICATIONUSER where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<APPLICATIONUSER> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<APPLICATIONUSER> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<APPLICATIONUSER> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<APPLICATIONUSER> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<APPLICATIONUSER> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<APPLICATIONUSER> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<APPLICATIONUSER> lst = null;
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
        
        private List<APPLICATIONUSER> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<APPLICATIONUSER> _applicationusers = new  List<APPLICATIONUSER>();
            APPLICATIONUSER _applicationuser;
            
            while (rdr.Read())
            {
   				_applicationuser = new APPLICATIONUSER();
				_applicationuser.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_applicationuser.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						if(!String.IsNullOrEmpty(rdr[1].ToString()))
							_applicationuser.APPID = int.Parse(rdr[1].ToString());
					if(!rdr.IsDBNull(2))
						if(!String.IsNullOrEmpty(rdr[2].ToString()))
							_applicationuser.USERID = int.Parse(rdr[2].ToString());
					if(!rdr.IsDBNull(3))
						_applicationuser.ASSIGNEDDATE= rdr.GetDateTime(3);
					if(!rdr.IsDBNull(4))
						_applicationuser.ISACTIVE = (rdr[4].ToString()=="Y")?true:false;
					if(!rdr.IsDBNull(5))
						_applicationuser.REMARKS = rdr[5].ToString();

				_applicationuser.SuspendNotifications = false;
				_applicationusers.Add(_applicationuser);
            }
            rdr.Close();           
            return  _applicationusers;             
        }

        #endregion
    }
}
