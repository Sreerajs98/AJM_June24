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
    public partial class PHASESHPINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PHASESHPINFO> Select_All()
        {
            string query = "Select * from  PhaseShpInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PHASESHPINFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PHASESHPINFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from PhaseShpInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PHASESHPINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PHASESHPINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PHASESHPINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PHASESHPINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PHASESHPINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PHASESHPINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PHASESHPINFO> lst = null;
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
        
        private List<PHASESHPINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PHASESHPINFO> _phaseshpinfos = new  List<PHASESHPINFO>();
            PHASESHPINFO _phaseshpinfo;
            
            while (rdr.Read())
            {
   				_phaseshpinfo = new PHASESHPINFO();
				_phaseshpinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_phaseshpinfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHP_SCHSTARTDATE")))
						_phaseshpinfo.SHP_SCHSTARTDATE=DateTime.Parse(rdr["SHP_SCHSTARTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHP_ACTUALSTARTDATE")))
						_phaseshpinfo.SHP_ACTUALSTARTDATE=DateTime.Parse(rdr["SHP_ACTUALSTARTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHP_SCHCOMPDATE")))
						_phaseshpinfo.SHP_SCHCOMPDATE=DateTime.Parse(rdr["SHP_SCHCOMPDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHP_ACTUALCOMPDATE")))
						_phaseshpinfo.SHP_ACTUALCOMPDATE=DateTime.Parse(rdr["SHP_ACTUALCOMPDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHIPPEDWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["SHIPPEDWEIGHT"].ToString()))
							_phaseshpinfo.SHIPPEDWEIGHT = Decimal.Parse(rdr["SHIPPEDWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASESHPNOTES")))
						_phaseshpinfo.PHASESHPNOTES = rdr["PHASESHPNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASECODE")))
						_phaseshpinfo.PHASECODE = rdr["PHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASESHPREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASESHPREV")].ToString()))
							_phaseshpinfo.PHASESHPREV = int.Parse(rdr["PHASESHPREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_phaseshpinfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_phaseshpinfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_phaseshpinfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_phaseshpinfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_phaseshpinfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_phaseshpinfo.SuspendNotifications = false;
				_phaseshpinfos.Add(_phaseshpinfo);
            }
            rdr.Close();           
            return  _phaseshpinfos;             
        }

        #endregion
    }
}
