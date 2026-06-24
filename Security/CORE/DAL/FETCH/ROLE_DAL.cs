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
    public partial class ROLE_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ROLE> Select_All()
        {
            string query = "Select * from  XXS_Roles Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ROLE SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public ROLE SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_Roles where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<ROLE> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ROLE> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ROLE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ROLE> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ROLE> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ROLE> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ROLE> lst = null;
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
        
        private List<ROLE> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ROLE> _roles = new  List<ROLE>();
            ROLE _role;
            
            while (rdr.Read())
            {
   				_role = new ROLE();
				_role.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_role.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_role.NAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_role.DESCRIPTION = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						if(!String.IsNullOrEmpty(rdr[3].ToString()))
							_role.APPID = int.Parse(rdr[3].ToString());
					if(!rdr.IsDBNull(4))
						_role.ISACTIVE = bool.Parse(rdr[4].ToString());

				_role.SuspendNotifications = false;
				_roles.Add(_role);
            }
            rdr.Close();           
            return  _roles;             
        }

        #endregion
    }
}
