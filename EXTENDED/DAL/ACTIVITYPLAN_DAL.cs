/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using AJM.Entities;
using DevExpress.Xpo.DB.Helpers;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace AJM.DataAccessLogic
{
    public partial class ACTIVITYPLAN_DAL : BASEDAL
    {
        public ACTIVITYPLAN GetRecentActivityPlanStatus(string sourceCode, int OrderSeq)
        {
            string sqlQuery = @"    WITH RankedActivities AS (
                                SELECT 
                                    ap.*,
                                    ROW_NUMBER() OVER (PARTITION BY ap.SourceCode ORDER BY Id DESC) AS rn
                                FROM ActivityPlans ap where SourceCode =  @SourceCode  and TargetStatusId is not null 
                            )
                            SELECT 
                                ra.*
                            FROM RankedActivities ra
                            WHERE ra.rn = @OrderSeq";
            SqlCommand cmd = new SqlCommand(sqlQuery);
            cmd.Parameters.AddWithValue("@SourceCode", sourceCode);
            cmd.Parameters.AddWithValue("@OrderSeq", OrderSeq);
            List<ACTIVITYPLAN> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
                return null;
        }

        #region " Extended Functionalities."

        public int GetMaxBRF_RevNo(string SourceCode, int? SourceRev)
        {
            return GetMaxBRF_RevNo(SourceCode,SourceRev,DAL_MGR.CommonSession);
        }
        public int GetMaxBRF_RevNo(string SourceCode, int? SourceRev , DAL_MGR session)
        {
            string query = @"    SELECT isnull(Max(BRF_RevNo), 0) AS MaxBRF_RevNo
		                           FROM ActivityPlans
		                          WHERE SourceCode = @SourceCode
			                        AND SourceRev = @SourceRev";

            int ActivityMaxRevision = 0;
            using (SqlCommand cmd = session.CreateCommand())
            {
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@SourceCode", SourceCode);
                cmd.Parameters.AddWithValue("@SourceRev", SourceRev);
                ActivityMaxRevision = int.Parse(cmd.ExecuteScalar().ToString());
            }
            return ActivityMaxRevision;
        }
        public int DeActiviatePreviousActivityPlans(int? currentRevisionNo, string SourceCode, int? SourceRev, DAL_MGR session)
        {
            string query = @"    Update ActivityPlans
                                   set IsActive = 0
		                          WHERE SourceCode = @SourceCode
			                        AND SourceRev = @SourceRev
                                    AND ActivityRev <= @currentRevisionNo";

            int RowsAffected = 0;
            using (SqlCommand cmd = session.CreateCommand())
            {
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@SourceCode", SourceCode);
                cmd.Parameters.AddWithValue("@SourceRev", SourceRev);
                cmd.Parameters.AddWithValue("@currentRevisionNo", currentRevisionNo);
                RowsAffected = cmd.ExecuteNonQuery();
            }
            return RowsAffected;
        }

//        public int GetActivityMaxRevision(int? ActivityId, string SourceCode, int? SourceRev)
//        {
//            string query = @"    SELECT isnull(Max(ActivityRev), 0) AS ActivityMaxRev
//		                           FROM ActivityPlans
//		                          WHERE ActivityId = @ActivityId 
//                                    AND SourceCode = @SourceCode
//			                        AND SourceRev = @SourceRev";

//            int ActivityMaxRevision = 0;
//            using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
//            {
//                cmd.CommandText = query;
//                cmd.Parameters.AddWithValue("@ActivityId", ActivityId);
//                cmd.Parameters.AddWithValue("@SourceCode", SourceCode);
//                cmd.Parameters.AddWithValue("@SourceRev", SourceRev);
//                ActivityMaxRevision = int.Parse(cmd.ExecuteScalar().ToString());
//            }
//            return ActivityMaxRevision;
//        }

        public ACTIVITYPLAN Select_ExistingActivityPlan(int? ActivityId, string SourceCode, int? SourceRev)
        {
            string query = @"Select * from ActivityPlans 
                              where ActivityId = @ActivityId                               
                                and SourceCode = @SourceCode 
                                and SourceRev = @SourceRev 
                                and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@ActivityId", ActivityId);
            cmd.Parameters.AddWithValue("@SourceCode", SourceCode);
            cmd.Parameters.AddWithValue("@SourceRev", SourceRev);
            ValidateParameters(cmd.Parameters);
            List<ACTIVITYPLAN> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            if (_recs.Count == 0)
                return null;
            else
                if (_recs.Count == 1)
                    return _recs[0];
                else
                    throw new ApplicationException("Morethan one Activity plans found active, Please check");
        }

        public List<ACTIVITYPLAN> Get_SourceActivityPlans(string SourceCode)
        {
            string query = @"Select * from ActivityPlans 
                              where SourceCode = @SourceCode                                 
                                and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@SourceCode", SourceCode);
            List<ACTIVITYPLAN> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }
        public List<ACTIVITYPLAN> Get_SourceActivityPlans(string SourceCode , int? rev)
        {
            string query = @"Select * from ActivityPlans 
                              where SourceCode = @SourceCode
                                and SourceRev = @rev                                 
                                and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@SourceCode", SourceCode);
            cmd.Parameters.AddWithValue("@Rev", rev);
            List<ACTIVITYPLAN> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }

        public List<ACTIVITYPLAN> Get_AllPhasesActivityPlans(string BuildingCode)
        {
            string query = @"Select * from ActivityPlans 
                              where SourceCode like @SourceCode                                 
                                and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@SourceCode", (BuildingCode + "-%"));
            List<ACTIVITYPLAN> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }
        #endregion       
       
    }
}
