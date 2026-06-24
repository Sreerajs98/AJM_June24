/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:23 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class FREIGHTMODE_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<FREIGHTMODE> Select_All()
        {
            string query = "Select * from  FreightMode Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public FREIGHTMODE SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public FREIGHTMODE SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from FreightMode where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<FREIGHTMODE> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<FREIGHTMODE> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<FREIGHTMODE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<FREIGHTMODE> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<FREIGHTMODE> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<FREIGHTMODE> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<FREIGHTMODE> lst = null;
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
        
        private List<FREIGHTMODE> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<FREIGHTMODE> _freightmodes = new  List<FREIGHTMODE>();
            FREIGHTMODE _freightmode;
            
            while (rdr.Read())
            {
   				_freightmode = new FREIGHTMODE();
				_freightmode.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_freightmode.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("NAME")))
						_freightmode.NAME = rdr["NAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CODE")))
						_freightmode.CODE = rdr["CODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("NOTES")))
						_freightmode.NOTES = rdr["NOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_freightmode.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_freightmode.SuspendNotifications = false;
				_freightmodes.Add(_freightmode);
            }
            rdr.Close();           
            return  _freightmodes;             
        }

        #endregion
    }
}
