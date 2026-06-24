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
    public partial class RIGHTSINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<RIGHTSINFO> SelectByFK_Appid(int? inpAPPID)
        {
            string query = "Select * from XXS_RIGHTSINFO where APPID = @inpAPPID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpAPPID",inpAPPID);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<RIGHTSINFO> Select_All()
        {
            string query = "Select * from  XXS_RIGHTSINFO Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public RIGHTSINFO SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public RIGHTSINFO SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_RIGHTSINFO where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<RIGHTSINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<RIGHTSINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<RIGHTSINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<RIGHTSINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<RIGHTSINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<RIGHTSINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<RIGHTSINFO> lst = null;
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
        
        private List<RIGHTSINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<RIGHTSINFO> _rightsinfos = new  List<RIGHTSINFO>();
            RIGHTSINFO _rightsinfo;
            
            while (rdr.Read())
            {
   				_rightsinfo = new RIGHTSINFO();
				_rightsinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_rightsinfo.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_rightsinfo.FORMNAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_rightsinfo.CONTROLNAME = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_rightsinfo.CONTROLTYPE = rdr[3].ToString();
					if(!rdr.IsDBNull(4))
						if(!String.IsNullOrEmpty(rdr[4].ToString()))
							_rightsinfo.APPID = int.Parse(rdr[4].ToString());
					if(!rdr.IsDBNull(5))
						_rightsinfo.REMARKS = rdr[5].ToString();

				_rightsinfo.SuspendNotifications = false;
				_rightsinfos.Add(_rightsinfo);
            }
            rdr.Close();           
            return  _rightsinfos;             
        }

        #endregion
    }
}
