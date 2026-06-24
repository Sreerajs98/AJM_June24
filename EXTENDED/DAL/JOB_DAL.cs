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
    public partial class JOB_DAL : BASEDAL
    {
        public int? GetLastUsedJobNumber(string JobPrefix)
        {
            string query = @"GetLastUsedJobNumber";
            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@JobPrefix", JobPrefix);
                return int.Parse(MISC_DAL.GetByExecuteScaler(cmd).ToString());
            }
        }
        public string GetNextJobCode(string AreaPrefix, string JobPrefix, int? NextJobNo)
        {
            string query = @"SELECT CONCAT (
					                        @AreaPrefix
					                        ,'-'
					                        ,@JobPrefix
					                        ,Right('000' + CONCAT (
							                        @NextJobNo
							                        ,''
							                        ), 4)
					                        )";

            

            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Parameters.AddWithValue("@AreaPrefix", AreaPrefix);
                cmd.Parameters.AddWithValue("@JobPrefix", JobPrefix);
                cmd.Parameters.AddWithValue("@NextJobNo", (NextJobNo));
                string HOQCode = MISC_DAL.GetByExecuteScaler(cmd).ToString();
                return HOQCode;
            }
        }

        #region " Extended Functionalities."

        public JOB SelectBy_JobCode(string JobCode, int? JobRev)
        {
            return SelectBy_JobCode(JobCode, JobRev, DAL_MGR.CommonSession);
        }

        public JOB SelectBy_JobCode(string JobCode, int? JobRev, DAL_MGR dalSession)
        {
            string query = "Select * from Jobs where JobCode = @inpJobCode and JobRevision =  @inpJobRev";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", JobCode);
            cmd.Parameters.AddWithValue("@inpJobRev", JobRev);
            List<JOB> _recs = SelectByCommand(cmd, dalSession);
            if (_recs.Count > 1)
                throw new ApplicationException("Job Revision has multiple records. jobid" + _recs[0].ID.ToString());
            else
                if (_recs.Count > 0)
                    return _recs[0];
                else
                {
                    throw new ApplicationException("Searched Record Not Found in Database.");
                }
        }
        public List<JOB> SelectAllActiveJobs()
        {
            string query = "Select * from Jobs where IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);         
            List<JOB> _recs = SelectByCommand(cmd);
            return _recs;
        }
        public JOB SelectActiveJob_ByJobCode(string JobCode)
        {
            string query = "Select * from Jobs where JobCode = @inpJobCode and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", JobCode);
            List<JOB> _recs = SelectByCommand(cmd);
            if (_recs.Count > 1)
                throw new ApplicationException("Job Revision has multiple records. jobid" + _recs[0].ID.ToString());
            else
                if (_recs.Count > 0)
                    return _recs[0];
                else
                {
                    throw new ApplicationException("Searched Record Not Found in Database.");
                }
        }
        public bool IsJobExists(int? JobNumber)
        {
            bool IsJobExists = false;
            string query = "Select * from Jobs where JobNumber = @JobNumber";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@JobNumber", JobNumber);
            List<JOB> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                IsJobExists = true;
            else
                IsJobExists = false;
            return IsJobExists;
        }
//        public int GetJobBRFRevNo(string? sourcecode , string sourceType)
//        {

//            if (sourceType == AJM.Utils.SourceTypes.Phase.ToString())
//            {
//                string query = @"SELECT LEFT(@sourceCode, CHARINDEX('-', @sourceCode, CHARINDEX('-', @sourceCode) + 1) - 1) AS BRFRev";
               
//                SqlCommand cmd = new SqlCommand(query);
//                cmd.Parameters.AddWithValue("@JobNumber", sourcecode);
//                var BRFRevNo = MISC_DAL.GetByExecuteScaler(cmd);
//                return int.Parse(BRFRevNo.ToString());
              
//            }
//            else
//                return 0;
//        }   

//        private string? GetJobCode(string sourceCode, string sourceType)
//        {
//            if (!string.Equals(sourceType, AJM.Utils.SourceTypes.Phase.ToString(), StringComparison.OrdinalIgnoreCase))
//                return null;

//            if (string.IsNullOrWhiteSpace(sourceCode))
//                return null;

//            const string query = @"
//                SELECT 
//                    CASE 
//                        WHEN LEN(@sourceCode) - LEN(REPLACE(@sourceCode, '-', '')) >= 2
//                        THEN LEFT(@sourceCode, CHARINDEX('-', @sourceCode, CHARINDEX('-', @sourceCode) + 1) - 1)
//                        ELSE NULL
//                    END;
//            ";

//            var cmd = new SqlCommand(query);
//            cmd.Parameters.Add("@sourceCode", System.Data.SqlDbType.NVarChar, 50).Value = sourceCode;

//            var result = MISC_DAL.GetByExecuteScaler(cmd);

//            if (result == null || result == DBNull.Value)
//                return null;

//            var jobCode = Convert.ToString(result);
//            return string.IsNullOrWhiteSpace(jobCode) ? null : jobCode;
//        }

        public int GetJobBrfRevNoFromPhaseBuildingJobCode(string sourceCode)
        {
            if (string.IsNullOrWhiteSpace(sourceCode))
                return 0;

            if (sourceCode.Length < 8)
                return 0;

            const string sql = @" SELECT TOP (1) j.BRF_Rev
                                    FROM dbo.Jobs j
                                   WHERE j.JobCode = LEFT(@sourceCode, 8);";

            using (var cmd = new SqlCommand(sql))
            {
                cmd.Parameters.Add("@sourceCode", System.Data.SqlDbType.NVarChar, 50).Value = sourceCode;

                var result = MISC_DAL.GetByExecuteScaler(cmd);

                if (result == null || result == DBNull.Value)
                    return 0;

                int brfRev;
                return int.TryParse(Convert.ToString(result), out brfRev) ? brfRev : 0;
            }
        }


        #endregion       
       
    }
}
