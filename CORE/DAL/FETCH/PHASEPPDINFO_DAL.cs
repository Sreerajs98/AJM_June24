/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:29 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PHASEPPDINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PHASEPPDINFO> Select_All()
        {
            string query = "Select * from  PhasePPDInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PHASEPPDINFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PHASEPPDINFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from PhasePPDInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PHASEPPDINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PHASEPPDINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PHASEPPDINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PHASEPPDINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PHASEPPDINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PHASEPPDINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PHASEPPDINFO> lst = null;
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
        
        private List<PHASEPPDINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PHASEPPDINFO> _phaseppdinfos = new  List<PHASEPPDINFO>();
            PHASEPPDINFO _phaseppdinfo;
            
            while (rdr.Read())
            {
   				_phaseppdinfo = new PHASEPPDINFO();
				_phaseppdinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_phaseppdinfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FAB_SCHSTARTDATE")))
						_phaseppdinfo.FAB_SCHSTARTDATE=DateTime.Parse(rdr["FAB_SCHSTARTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FAB_ACTRELDATE")))
						_phaseppdinfo.FAB_ACTRELDATE=DateTime.Parse(rdr["FAB_ACTRELDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FAB_COMPSCHDATE")))
						_phaseppdinfo.FAB_COMPSCHDATE=DateTime.Parse(rdr["FAB_COMPSCHDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FAB_COMPACTDATE")))
						_phaseppdinfo.FAB_COMPACTDATE=DateTime.Parse(rdr["FAB_COMPACTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FABVARIANCEREASON")))
						_phaseppdinfo.FABVARIANCEREASON = rdr["FABVARIANCEREASON"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEPPDNOTES")))
						_phaseppdinfo.PHASEPPDNOTES = rdr["PHASEPPDNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASECODE")))
						_phaseppdinfo.PHASECODE = rdr["PHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEPPDREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASEPPDREV")].ToString()))
							_phaseppdinfo.PHASEPPDREV = int.Parse(rdr["PHASEPPDREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_phaseppdinfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_phaseppdinfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_phaseppdinfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_phaseppdinfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_phaseppdinfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_phaseppdinfo.SuspendNotifications = false;
				_phaseppdinfos.Add(_phaseppdinfo);
            }
            rdr.Close();           
            return  _phaseppdinfos;             
        }

        #endregion
    }
}
