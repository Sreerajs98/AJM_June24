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
    public partial class ROLESINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ROLESINFO> Select_All()
        {
            string query = "Select * from  XXS_ROLESINFO Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ROLESINFO SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public ROLESINFO SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_ROLESINFO where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<ROLESINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ROLESINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ROLESINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ROLESINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ROLESINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ROLESINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ROLESINFO> lst = null;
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
        
        private List<ROLESINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ROLESINFO> _rolesinfos = new  List<ROLESINFO>();
            ROLESINFO _rolesinfo;
            
            while (rdr.Read())
            {
   				_rolesinfo = new ROLESINFO();
				_rolesinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_rolesinfo.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_rolesinfo.NAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_rolesinfo.DESCRIPTION = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_rolesinfo.ISACTIVE = (rdr[3].ToString()=="Y")?true:false;
					if(!rdr.IsDBNull(4))
						if(!String.IsNullOrEmpty(rdr[4].ToString()))
							_rolesinfo.APPID = int.Parse(rdr[4].ToString());

				_rolesinfo.SuspendNotifications = false;
				_rolesinfos.Add(_rolesinfo);
            }
            rdr.Close();           
            return  _rolesinfos;             
        }

        #endregion
    }
}
