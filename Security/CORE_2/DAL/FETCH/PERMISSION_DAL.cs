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
    public partial class PERMISSION_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PERMISSION> Select_All()
        {
            string query = "Select * from  XXS_Permissions Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PERMISSION SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public PERMISSION SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_Permissions where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<PERMISSION> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PERMISSION> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PERMISSION> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PERMISSION> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PERMISSION> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PERMISSION> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PERMISSION> lst = null;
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
        
        private List<PERMISSION> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PERMISSION> _permissions = new  List<PERMISSION>();
            PERMISSION _permission;
            
            while (rdr.Read())
            {
   				_permission = new PERMISSION();
				_permission.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_permission.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_permission.FORMNAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_permission.CONTROLNAME = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_permission.CONTROLTYPE = rdr[3].ToString();
					if(!rdr.IsDBNull(4))
						if(!String.IsNullOrEmpty(rdr[4].ToString()))
							_permission.ROLEID = int.Parse(rdr[4].ToString());
					if(!rdr.IsDBNull(5))
						_permission.REMARKS = rdr[5].ToString();
					if(!rdr.IsDBNull(6))
						_permission.CREATEDBY = rdr[6].ToString();
					if(!rdr.IsDBNull(7))
						_permission.UPDATEDBY = rdr[7].ToString();
					if(!rdr.IsDBNull(8))
						_permission.CREATEDDATE= rdr.GetDateTime(8);
					if(!rdr.IsDBNull(9))
						_permission.UPDATEDDATE= rdr.GetDateTime(9);

				_permission.SuspendNotifications = false;
				_permissions.Add(_permission);
            }
            rdr.Close();           
            return  _permissions;             
        }

        #endregion
    }
}
