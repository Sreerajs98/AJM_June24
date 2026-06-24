/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:30 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PIMCONFIG_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PIMCONFIG> Select_All()
        {
            string query = "Select * from  PIMConfigs Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PIMCONFIG SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PIMCONFIG SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from PIMConfigs where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PIMCONFIG> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PIMCONFIG> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PIMCONFIG> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PIMCONFIG> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PIMCONFIG> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PIMCONFIG> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PIMCONFIG> lst = null;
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
        
        private List<PIMCONFIG> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PIMCONFIG> _pimconfigs = new  List<PIMCONFIG>();
            PIMCONFIG _pimconfig;
            
            while (rdr.Read())
            {
   				_pimconfig = new PIMCONFIG();
				_pimconfig.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_pimconfig.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("QUOTATIONSTARTNO")))
						_pimconfig.QUOTATIONSTARTNO = rdr["QUOTATIONSTARTNO"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBSTARTNO")))
						_pimconfig.JOBSTARTNO = rdr["JOBSTARTNO"].ToString();

				_pimconfig.SuspendNotifications = false;
				_pimconfigs.Add(_pimconfig);
            }
            rdr.Close();           
            return  _pimconfigs;             
        }

        #endregion
    }
}
