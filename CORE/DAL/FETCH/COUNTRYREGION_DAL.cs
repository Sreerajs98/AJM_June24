/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:22 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class COUNTRYREGION_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<COUNTRYREGION> Select_All()
        {
            string query = "Select * from  CountryRegions Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public COUNTRYREGION SelectBy_PK(string inpCountryCode)
        {
            return SelectBy_PK(inpCountryCode , DAL_MGR.CommonSession);
        }       
        public COUNTRYREGION SelectBy_PK(string inpCountryCode,DAL_MGR commonSession)
        {
            string query = "Select * from CountryRegions where CountryCode = @inpCountryCode";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpCountryCode",inpCountryCode);
			           
            List<COUNTRYREGION> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<COUNTRYREGION> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<COUNTRYREGION> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<COUNTRYREGION> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<COUNTRYREGION> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<COUNTRYREGION> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<COUNTRYREGION> lst = null;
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
        
        private List<COUNTRYREGION> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<COUNTRYREGION> _countryregions = new  List<COUNTRYREGION>();
            COUNTRYREGION _countryregion;
            
            while (rdr.Read())
            {
   				_countryregion = new COUNTRYREGION();
				_countryregion.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("COUNTRYCODE")))
						_countryregion.COUNTRYCODE = rdr["COUNTRYCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("COUNTRY")))
						_countryregion.COUNTRY = rdr["COUNTRY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("AREA")))
						_countryregion.AREA = rdr["AREA"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REGION")))
						_countryregion.REGION = rdr["REGION"].ToString();

				_countryregion.SuspendNotifications = false;
				_countryregions.Add(_countryregion);
            }
            rdr.Close();           
            return  _countryregions;             
        }

        #endregion
    }
}
