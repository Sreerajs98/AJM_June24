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
    public partial class ROLEPERMISSION_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ROLEPERMISSION> Select_All()
        {
            string query = "Select * from  XXS_RolePermissions Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ROLEPERMISSION SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public ROLEPERMISSION SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_RolePermissions where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<ROLEPERMISSION> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ROLEPERMISSION> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ROLEPERMISSION> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ROLEPERMISSION> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ROLEPERMISSION> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ROLEPERMISSION> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ROLEPERMISSION> lst = null;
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
        
        private List<ROLEPERMISSION> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ROLEPERMISSION> _rolepermissions = new  List<ROLEPERMISSION>();
            ROLEPERMISSION _rolepermission;
            
            while (rdr.Read())
            {
   				_rolepermission = new ROLEPERMISSION();
				_rolepermission.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_rolepermission.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_rolepermission.FORMNAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_rolepermission.CONTROLNAME = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_rolepermission.CONTROLTYPE = rdr[3].ToString();
					if(!rdr.IsDBNull(4))
						if(!String.IsNullOrEmpty(rdr[4].ToString()))
							_rolepermission.ROLEID = int.Parse(rdr[4].ToString());
					if(!rdr.IsDBNull(5))
						_rolepermission.REMARKS = rdr[5].ToString();
					if(!rdr.IsDBNull(6))
						_rolepermission.CREATEDBY = rdr[6].ToString();
					if(!rdr.IsDBNull(7))
						_rolepermission.UPDATEDBY = rdr[7].ToString();
					if(!rdr.IsDBNull(8))
						_rolepermission.CREATEDDATE= rdr.GetDateTime(8);
					if(!rdr.IsDBNull(9))
						_rolepermission.UPDATEDDATE= rdr.GetDateTime(9);

				_rolepermission.SuspendNotifications = false;
				_rolepermissions.Add(_rolepermission);
            }
            rdr.Close();           
            return  _rolepermissions;             
        }

        #endregion
    }
}
