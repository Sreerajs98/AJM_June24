/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 5/15/2026 10:02:23 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PHASE_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<PHASE> SelectByFK_PhaseTypeId(int? inpPhaseTypeId)
        {
            string query = "Select * from Phases where PhaseTypeId = @inpPhaseTypeId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseTypeId",inpPhaseTypeId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PHASE> Select_All()
        {
            string query = "Select * from  Phases Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PHASE SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PHASE SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Phases where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PHASE> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PHASE> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PHASE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PHASE> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PHASE> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PHASE> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PHASE> lst = null;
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
        
        private List<PHASE> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PHASE> _phases = new  List<PHASE>();
            PHASE _phase;
            
            while (rdr.Read())
            {
   				_phase = new PHASE();
				_phase.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_phase.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGCODE")))
						_phase.BUILDINGCODE = rdr["BUILDINGCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BUILDINGREV")].ToString()))
							_phase.BUILDINGREV = int.Parse(rdr["BUILDINGREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASECODE")))
						_phase.PHASECODE = rdr["PHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASENUMBER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASENUMBER")].ToString()))
							_phase.PHASENUMBER = int.Parse(rdr["PHASENUMBER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASETYPEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASETYPEID")].ToString()))
							_phase.PHASETYPEID = int.Parse(rdr["PHASETYPEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEDETAILS")))
						_phase.PHASEDETAILS = rdr["PHASEDETAILS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEREVISION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASEREVISION")].ToString()))
							_phase.PHASEREVISION = int.Parse(rdr["PHASEREVISION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASESTATUS")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASESTATUS")].ToString()))
							_phase.PHASESTATUS = int.Parse(rdr["PHASESTATUS"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASESTATUSCHANGE")))
						_phase.PHASESTATUSCHANGE=DateTime.Parse(rdr["PHASESTATUSCHANGE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FINANCESTATUS")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("FINANCESTATUS")].ToString()))
							_phase.FINANCESTATUS = int.Parse(rdr["FINANCESTATUS"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FINANCESTATUSCHANGE")))
						_phase.FINANCESTATUSCHANGE=DateTime.Parse(rdr["FINANCESTATUSCHANGE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ESTIMATEDWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["ESTIMATEDWEIGHT"].ToString()))
							_phase.ESTIMATEDWEIGHT = Decimal.Parse(rdr["ESTIMATEDWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BOMWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["BOMWEIGHT"].ToString()))
							_phase.BOMWEIGHT = Decimal.Parse(rdr["BOMWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHIPPEDWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["SHIPPEDWEIGHT"].ToString()))
							_phase.SHIPPEDWEIGHT = Decimal.Parse(rdr["SHIPPEDWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SUBCONTRACTORID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SUBCONTRACTORID")].ToString()))
							_phase.SUBCONTRACTORID = int.Parse(rdr["SUBCONTRACTORID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SUBCONTRACTVALUE")))
						if(!String.IsNullOrEmpty(rdr["SUBCONTRACTVALUE"].ToString()))
							_phase.SUBCONTRACTVALUE = Decimal.Parse(rdr["SUBCONTRACTVALUE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SUBCONTCURRENCY")))
						_phase.SUBCONTCURRENCY = rdr["SUBCONTCURRENCY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SUBCONTCURRENCYRATE")))
						if(!String.IsNullOrEmpty(rdr["SUBCONTCURRENCYRATE"].ToString()))
							_phase.SUBCONTCURRENCYRATE = Decimal.Parse(rdr["SUBCONTCURRENCYRATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SUBCONTNOTES")))
						_phase.SUBCONTNOTES = rdr["SUBCONTNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISOUTSOURCED")))
						_phase.ISOUTSOURCED = ( rdr["ISOUTSOURCED"].ToString()== "1" || rdr["ISOUTSOURCED"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("NOTES")))
						_phase.NOTES = rdr["NOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROCESSINGSTATUS")))
						_phase.PROCESSINGSTATUS = rdr["PROCESSINGSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REVISIONSTATUS")))
						_phase.REVISIONSTATUS = rdr["REVISIONSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEDESCRIPTION")))
						_phase.PHASEDESCRIPTION = rdr["PHASEDESCRIPTION"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_phase.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_phase.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_phase.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_phase.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_phase.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("INITIALESTWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["INITIALESTWEIGHT"].ToString()))
							_phase.INITIALESTWEIGHT = Decimal.Parse(rdr["INITIALESTWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("MFGUNITID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("MFGUNITID")].ToString()))
							_phase.MFGUNITID = int.Parse(rdr["MFGUNITID"].ToString());

				_phase.SuspendNotifications = false;
				_phases.Add(_phase);
            }
            rdr.Close();           
            return  _phases;             
        }

        #endregion
    }
}
