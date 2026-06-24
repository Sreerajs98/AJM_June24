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
    public partial class USERINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<USERINFO> Select_All()
        {
            string query = "Select * from  XXS_USERINFO Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public USERINFO SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public USERINFO SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_USERINFO where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<USERINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<USERINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<USERINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<USERINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<USERINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<USERINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<USERINFO> lst = null;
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
        
        private List<USERINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<USERINFO> _userinfos = new  List<USERINFO>();
            USERINFO _userinfo;
            
            while (rdr.Read())
            {
   				_userinfo = new USERINFO();
				_userinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_userinfo.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_userinfo.NAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_userinfo.PASSWORD = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_userinfo.EMPNO = rdr[3].ToString();
					if(!rdr.IsDBNull(4))
						_userinfo.ISACTIVE = (rdr[4].ToString()=="Y")?true:false;
					if(!rdr.IsDBNull(5))
						_userinfo.REMARKS = rdr[5].ToString();

				_userinfo.SuspendNotifications = false;
				_userinfos.Add(_userinfo);
            }
            rdr.Close();           
            return  _userinfos;             
        }

        #endregion
    }
}
