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
    public partial class APPLICATIONINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<APPLICATIONINFO> Select_All()
        {
            string query = "Select * from  XXS_APPLICATIONINFO Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public APPLICATIONINFO SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public APPLICATIONINFO SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_APPLICATIONINFO where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<APPLICATIONINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<APPLICATIONINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<APPLICATIONINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<APPLICATIONINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<APPLICATIONINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<APPLICATIONINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<APPLICATIONINFO> lst = null;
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
        
        private List<APPLICATIONINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<APPLICATIONINFO> _applicationinfos = new  List<APPLICATIONINFO>();
            APPLICATIONINFO _applicationinfo;
            
            while (rdr.Read())
            {
   				_applicationinfo = new APPLICATIONINFO();
				_applicationinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_applicationinfo.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_applicationinfo.NAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_applicationinfo.DESCRIPTION = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_applicationinfo.ISACTIVE = (rdr[3].ToString()=="Y")?true:false;

				_applicationinfo.SuspendNotifications = false;
				_applicationinfos.Add(_applicationinfo);
            }
            rdr.Close();           
            return  _applicationinfos;             
        }

        #endregion
    }
}
