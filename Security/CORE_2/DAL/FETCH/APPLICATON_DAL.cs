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
    public partial class APPLICATON_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<APPLICATON> Select_All()
        {
            string query = "Select * from  XXS_Applicatons Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public APPLICATON SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public APPLICATON SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_Applicatons where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<APPLICATON> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<APPLICATON> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<APPLICATON> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<APPLICATON> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<APPLICATON> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<APPLICATON> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<APPLICATON> lst = null;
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
        
        private List<APPLICATON> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<APPLICATON> _applicatons = new  List<APPLICATON>();
            APPLICATON _applicaton;
            
            while (rdr.Read())
            {
   				_applicaton = new APPLICATON();
				_applicaton.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_applicaton.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						_applicaton.NAME = rdr[1].ToString();
					if(!rdr.IsDBNull(2))
						_applicaton.DESCRIPTION = rdr[2].ToString();
					if(!rdr.IsDBNull(3))
						_applicaton.ISACTIVE = bool.Parse(rdr[3].ToString());

				_applicaton.SuspendNotifications = false;
				_applicatons.Add(_applicaton);
            }
            rdr.Close();           
            return  _applicatons;             
        }

        #endregion
    }
}
