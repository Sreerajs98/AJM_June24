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
    public partial class USER_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<USER> Select_All()
        {
            string query = "Select * from  XXS_Users Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public USER SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public USER SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_Users where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<USER> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<USER> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<USER> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<USER> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<USER> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<USER> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<USER> lst = null;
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
        
        private List<USER> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<USER> _users = new  List<USER>();
            USER _user;
            
            while (rdr.Read())
            {
   				_user = new USER();
				_user.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_user.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_user.NAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_user.PASSWORD = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_user.EMPNO = rdr[3].ToString();
                    if (!rdr.IsDBNull(4))
                        _user.EMAIL = rdr[4].ToString();
					if(!rdr.IsDBNull(5))
						_user.REMARKS = rdr[5].ToString();
					if(!rdr.IsDBNull(6))
						_user.ISACTIVE = bool.Parse(rdr[6].ToString());

				_user.SuspendNotifications = false;
				_users.Add(_user);
            }
            rdr.Close();           
            return  _users;             
        }

        #endregion
    }
}
