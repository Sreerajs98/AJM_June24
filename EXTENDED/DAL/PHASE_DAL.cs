/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PHASE_DAL : BASEDAL
    {
        public List<PHASE> SelectByFK_BuildingCode(string buildingCode, DAL_MGR session)
        {
            string query = "Select * from Phases where BuildingCode = @buildingCode";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@buildingCode", buildingCode);
            ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd, session);
        }

        public List<PHASE> SelectByFK_BuildingCode(string buildingCode)
        {
            return SelectByFK_BuildingCode(buildingCode, DAL_MGR.CommonSession);
        }

        public string GetNextPhaseNumber(string BuildingCode, int PhaseTypeId)
        {
            string query = @"GetNextPhaseNumber";
            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BuildingCode", BuildingCode);
                cmd.Parameters.AddWithValue("@PhaseTypeId", PhaseTypeId);
                return MISC_DAL.GetByExecuteScaler(cmd).ToString();
            }
        }
        public string GetNextPhaseCode(string BuildingCode, int PhaseTypeId)
        {
            string query = @"SELECT CONCAT (
					                        @BuildingCode
					                        ,'-'					                       
					                        ,Right('000' + CONCAT (
							                        @NextPhaseNo
							                        ,''
							                        ), 3)
					                        )";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Parameters.AddWithValue("@BuildingCode", BuildingCode);
                cmd.Parameters.AddWithValue("@PhaseTypeId", PhaseTypeId);
                cmd.Parameters.AddWithValue("@NextPhaseNo", (GetNextPhaseNumber(BuildingCode, PhaseTypeId) + 1));
                string NextPhaseCode = MISC_DAL.GetByExecuteScaler(cmd).ToString();
                return NextPhaseCode;
            }
        }

        #region " Extended Functionalities."

        public bool DeletePhase(string PhaseCode, int? RevNo)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "DeletePhase";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PhaseCode", PhaseCode);
            cmd.Parameters.AddWithValue("@RevNo", RevNo);
            try
            {
                object rowsAffeced = MISC_DAL.ExecuteNonQuery(cmd);
                return bool.Parse(rowsAffeced.ToString());
            }
            catch (Exception ee)
            {
                throw ee;
            }
        }

        public bool IsPhaseExists(string PhaseCode)
        {

            string query = "Select * from Phases where phasecode = @inpPhaseCode";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseCode", PhaseCode);

            List<PHASE> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return true;
            else
                return false;

        }
        public PHASE SelectCurrentPhase(string PhaseCode)
        {
            return SelectCurrentPhase(PhaseCode, DAL_MGR.CommonSession);
        }
        public PHASE SelectCurrentPhase(string PhaseCode, DAL_MGR session)
        {
            string query = "Select * from Phases where phasecode = @inpPhaseCode and IsActive= 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseCode", PhaseCode);

            List<PHASE> _recs = SelectByCommand(cmd, session);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");
            }
        }
        public PHASE SelectCurrentPhase(string PhaseCode, int? PhaseRev)
        {
            return SelectCurrentPhase(PhaseCode, PhaseRev, DAL_MGR.CommonSession);
        }
        public PHASE SelectCurrentPhase(string PhaseCode, int? PhaseRev, DAL_MGR session)
        {
            string query = "Select * from Phases where phasecode = @inpPhaseCode and PhaseRevision = @inpPhaseRev";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseCode", PhaseCode);
            cmd.Parameters.AddWithValue("@inpPhaseRev", PhaseRev);

            List<PHASE> _recs = SelectByCommand(cmd, session);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");
            }
        }
        public List<PHASE> SelectAllActivePhases()
        {
            string query = "Select * from Phases where IsActive = 1 and PhaseStatus != 4";
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }
        public List<PHASE> SelectPhasesforRequestRaising()
        {
            string query = "  Select * from Phases where IsActive = 1 and ProcessingStatus in ('ENTERED' , 'Ready') and PhaseStatus != 4";
            return SelectByQuery(query, DAL_MGR.CommonSession);

        }
        public List<PHASE> SelectPhasesforBulkStatusChangeRequest()
        {
            string query = "  Select * from Phases where IsActive = 1 and PhaseStatus != 4";
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }

        public List<PHASE> SelectBuildingActivePhases(string inpBuildingCode)
        {
            string query = "Select * from Phases where BuildingCode = @inpBuildingCode and IsActive = 1 and PhaseStatus != 4";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpBuildingCode", inpBuildingCode);
            ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PHASE> SelectBuildingActivePhases(string inpBuildingCode, bool excludeShipped)
        {
            string query = @"Select * from Phases where BuildingCode = @inpBuildingCode and IsActive = 1 and PhaseStatus != 4" + (excludeShipped ? " and PhaseStatus != 16" : "");
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpBuildingCode", inpBuildingCode);
            ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }

        public List<PHASE> SelectJobActivePhases(string JobCode)
        {
            string query = "Select * from Phases where BuildingCode like '" + JobCode + "%' and IsActive = 1 and PhaseStatus != 4";
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }

        //public List<PHASE> SelectByFK_BuildingCode(string inpBuildingCode)
        //{
        //    string query = "Select * from Phases where BuildingCode = @inpBuildingCode and IsActive = 1";
        //    SqlCommand cmd = new SqlCommand(query);
        //    cmd.Parameters.AddWithValue("@inpBuildingCode", inpBuildingCode);
        //    ValidateParameters(cmd.Parameters);
        //    return SelectByCommand(cmd, DAL_MGR.CommonSession);
        //}

        public List<PHASE> SelectByFK_SubContractInfo(string inpJobCode)
        {
            string query = @"Select ph.* from Phases ph, buildings bg, jobs jb 
                            where jb.JobCode = bg.JobCode and jb.IsActive = 1 and bg.IsActive = 1
                            and bg.BuildingCode = ph.BuildingCode and ph.isActive = 1
                            and jb.JobCode = @inpJobCode and ph.IsOutSourced = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", inpJobCode);
            ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }


        #endregion

    }
}
