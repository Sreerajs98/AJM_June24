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
    public partial class APP_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<APP> Select_All()
        {
            string query = "Select * from  XXS_Apps Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public APP SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public APP SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_Apps where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<APP> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<APP> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<APP> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<APP> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<APP> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<APP> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<APP> lst = null;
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
        
        private List<APP> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<APP> _apps = new  List<APP>();
            APP _app;
            
            while (rdr.Read())
            {
   				_app = new APP();
				_app.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_app.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_app.NAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_app.DESCRIPTION = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_app.ISACTIVE = bool.Parse(rdr[3].ToString());

				_app.SuspendNotifications = false;
				_apps.Add(_app);
            }
            rdr.Close();           
            return  _apps;             
        }

        #endregion
    }
}
