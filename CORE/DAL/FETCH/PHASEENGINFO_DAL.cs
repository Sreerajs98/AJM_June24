/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:28 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PHASEENGINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PHASEENGINFO> Select_All()
        {
            string query = "Select * from  PhaseEngInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PHASEENGINFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PHASEENGINFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from PhaseEngInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PHASEENGINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PHASEENGINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PHASEENGINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PHASEENGINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PHASEENGINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PHASEENGINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PHASEENGINFO> lst = null;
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
        
        private List<PHASEENGINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PHASEENGINFO> _phaseenginfos = new  List<PHASEENGINFO>();
            PHASEENGINFO _phaseenginfo;
            
            while (rdr.Read())
            {
   				_phaseenginfo = new PHASEENGINFO();
				_phaseenginfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_phaseenginfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SPD_SCHSTARTDATE")))
						_phaseenginfo.SPD_SCHSTARTDATE=DateTime.Parse(rdr["SPD_SCHSTARTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SPD_ACTRELDATE")))
						_phaseenginfo.SPD_ACTRELDATE=DateTime.Parse(rdr["SPD_ACTRELDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BOMWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["BOMWEIGHT"].ToString()))
							_phaseenginfo.BOMWEIGHT = Decimal.Parse(rdr["BOMWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEENGNOTES")))
						_phaseenginfo.PHASEENGNOTES = rdr["PHASEENGNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASECODE")))
						_phaseenginfo.PHASECODE = rdr["PHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEENGREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASEENGREV")].ToString()))
							_phaseenginfo.PHASEENGREV = int.Parse(rdr["PHASEENGREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_phaseenginfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_phaseenginfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_phaseenginfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_phaseenginfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_phaseenginfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_phaseenginfo.SuspendNotifications = false;
				_phaseenginfos.Add(_phaseenginfo);
            }
            rdr.Close();           
            return  _phaseenginfos;             
        }

        #endregion
    }
}
