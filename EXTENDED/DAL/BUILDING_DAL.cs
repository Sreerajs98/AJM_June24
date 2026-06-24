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
    public partial class BUILDING_DAL : BASEDAL
    {
        public string GetNextBuildingNumber(string JobCode)
        {
            string query = @"GetNextBuildingNumber";
            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@JobCode", JobCode);                
                return MISC_DAL.GetByExecuteScaler(cmd).ToString();
            }
        }
        public bool IsBuildingExists(string BuildingCode)
        {

            string query = "Select * from Buildings where BuildingCode = @inpBuildingCode";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpBuildingCode", BuildingCode);

            List<BUILDING> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return true;
            else
                return false;

        }
//        public string GetNextBuildingCode(string BuildingCode)
//        {
//            string query = @"SELECT CONCAT (
//					                        @BuildingCode
//					                        ,'-'					                       
//					                        ,Right('00' + CONCAT (
//							                        @NextBuildingNo
//							                        ,''
//							                        ), 2)
//					                        )";

//            using (SqlCommand cmd = new SqlCommand(query))
//            {
//                cmd.Parameters.AddWithValue("@BuildingCode", BuildingCode);
//                cmd.Parameters.AddWithValue("@NextBuildingNo", (GetLastUsedBuildingNumber(BuildingCode) + 1));
//                string NextBuildingCode = MISC_DAL.GetByExecuteScaler(cmd).ToString();
//                return NextBuildingCode;
//            }
//        }

        #region " Extended Functionalities."
        
//        public int? Get_NextBuildingSeqNo(string inpJobNumber)
//        {
//            string sql = @" SELECT (Max(t.MaxBuildingSeqNo) + 1) NextBuildingSeqNo
//                            FROM (
//	                            SELECT isnull(Max(bdg.BuildingSeqNo), 0) AS MaxBuildingSeqNo
//	                            FROM Buildings bdg 
//                                where bdg.JobNumber = " + inpJobNumber + @"
//	                            ) t";
//            var NextBuildingSeqNo = int.Parse(MISC_DAL.GetByExecuteScaler(sql).ToString());
//            return NextBuildingSeqNo;
//        }

        public List<BUILDING> SelectAllActiveBuildings()
        {
            string query = "Select * from Buildings where BuildingStatus != 4 and IsActive = 1";
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }

        public List<BUILDING> SelectByFK_JobCode(string inpJobCode)
        {
            string query = "Select * from Buildings where JobCode = @inpJobCode and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", inpJobCode);
            ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public BUILDING SelectCurrentBuilding(string BuildingCode)
        {
            return SelectCurrentBuilding(BuildingCode, DAL_MGR.CommonSession);
        }
        public BUILDING SelectCurrentBuilding(string BuildingCode, DAL_MGR session)
        {
            string query = "Select * from Buildings where buildingcode = @inpBuildingCode and IsActive= 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpBuildingCode", BuildingCode);
            List<BUILDING> _recs = SelectByCommand(cmd, session);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");
            }
        }
        public BUILDING SelectCurrentBuilding(string BuildingCode, int? BuildingRev)
        {
            return SelectCurrentBuilding(BuildingCode, BuildingRev, DAL_MGR.CommonSession);
        }
        public BUILDING SelectCurrentBuilding(string BuildingCode, int? BuildingRev, DAL_MGR session)
        {
            string query = "Select * from Buildings where Buildingcode = @inpBuildingCode and BuildingRevision = @inpBuildingRev";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpBuildingCode", BuildingCode);
            cmd.Parameters.AddWithValue("@inpBuildingRev", BuildingRev);

            List<BUILDING> _recs = SelectByCommand(cmd, session);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");
            }
        }

        public List<BUILDING> GetCandidateIdenticalBuildings(string JobCode)
        {
            string query = "Select * from Buildings where IdenticalToBdgId is null and JobCode = @inpJobCode and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", JobCode);
            List<BUILDING> _recs = SelectByCommand(cmd);
            return _recs;
        }
        #endregion       
       
    }
}
