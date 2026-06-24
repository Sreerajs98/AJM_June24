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
    public partial class USERROLE_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<USERROLE> SelectByFK_Roleid(int? inpROLEID)
        {
            string query = "Select * from XXS_UserRoles where ROLEID = @inpROLEID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpROLEID",inpROLEID);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        public List<USERROLE> SelectByFK_Userid(int? inpUSERID)
        {
            string query = "Select * from XXS_UserRoles where USERID = @inpUSERID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpUSERID",inpUSERID);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<USERROLE> Select_All()
        {
            string query = "Select * from  XXS_UserRoles Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public USERROLE SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public USERROLE SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_UserRoles where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<USERROLE> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<USERROLE> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<USERROLE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<USERROLE> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<USERROLE> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<USERROLE> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<USERROLE> lst = null;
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
        
        private List<USERROLE> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<USERROLE> _userroles = new  List<USERROLE>();
            USERROLE _userrole;
            
            while (rdr.Read())
            {
   				_userrole = new USERROLE();
				_userrole.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_userrole.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						if(!String.IsNullOrEmpty(rdr[1].ToString()))
							_userrole.USERID = int.Parse(rdr[1].ToString());
					if(!rdr.IsDBNull(2))
						if(!String.IsNullOrEmpty(rdr[2].ToString()))
							_userrole.ROLEID = int.Parse(rdr[2].ToString());
					if(!rdr.IsDBNull(3))
						_userrole.ASSIGNEDDATE= rdr.GetDateTime(3);
					if(!rdr.IsDBNull(4))
						_userrole.ISACTIVE = bool.Parse(rdr[4].ToString());
					if(!rdr.IsDBNull(5))
						_userrole.REMARKS = rdr[5].ToString();

				_userrole.SuspendNotifications = false;
				_userroles.Add(_userrole);
            }
            rdr.Close();           
            return  _userroles;             
        }

        #endregion
    }
}
