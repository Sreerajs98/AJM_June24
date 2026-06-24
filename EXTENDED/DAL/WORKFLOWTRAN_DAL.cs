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
    public partial class WORKFLOWTRAN_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<WORKFLOWTRAN> SelectBy_RequestId(int? inpReqId)
        {
            string query = "Select * from workflowtrans where ReqId = @inpReqId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpReqId", inpReqId);
            List<WORKFLOWTRAN> recs = SelectByCommand(cmd);
            return recs;
        }
        public List<WORKFLOWTRAN> SelectBy_RequestId(int? inpReqId, DAL_MGR inpSession)
        {
            string query = "Select * from workflowtrans where ReqId = @inpReqId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpReqId", inpReqId);
            List<WORKFLOWTRAN> recs = SelectByCommand(cmd,inpSession);
            return recs;
        }
//        public List<WORKFLOWTRAN> Select_FinanceApprovals()
//        {
//            string query = @"Select * from workflowtrans aprTrans
//                                left join StatusActions actSts on actSts.Id = aprTrans.RequestedPhaseStatus
//                                where actSts.Department = 'FIN'";
//            SqlCommand cmd = new SqlCommand(query);
//            List<WORKFLOWTRAN> recs = SelectByCommand(cmd);
//            return recs;
//        }

//        public List<WORKFLOWTRAN> Select_PendingFINApprovals(int? UserId)
//        {
//            string query = @" SELECT aprTrans.*
//                                FROM workflowtrans aprTrans
//                                LEFT JOIN WorkflowUsers wfUsers ON wfUsers.WorkflowRoleId = aprTrans.ApproverWFRoleId
//                                WHERE (aprTrans.ReqId + '-' + aprTrans.ApprovalOrder) IN (
//		                                SELECT aprTrans.ReqId + '-' + Min(aprTrans.ApprovalOrder) MinApprovalOrder
//		                                FROM workflowtrans aprTrans
//		                                WHERE aprTrans.ApproverId IS NULL
//		                                GROUP BY aprTrans.ReqId
//		                                )
//	                                AND wfUsers.WorkflowUserId = 3";
//            SqlCommand cmd = new SqlCommand(query);
//            List<WORKFLOWTRAN> recs = SelectByCommand(cmd);
//            return recs;
//        }

        public List<WORKFLOWTRAN> Get_PendingApprovalsByUser(int? UserId)
        {
            string revisedQuery = @"   SELECT aprTrans.*
                                        FROM workflowtrans aprTrans  
                                        LEFT JOIN WorkflowUsers wfUsers ON wfUsers.WorkflowRoleId = aprTrans.ApproverWFRoleId
                                        WHERE CONCAT(aprTrans.ReqId , '-' , aprTrans.ApprovalOrder) IN (
		                                        SELECT CONCAT(apt.ReqId , '-' , Min(apt.ApprovalOrder)) MinApprovalOrder
		                                        FROM workflowtrans apt
		                                        WHERE apt.ApproverId IS NULL 
		                                        GROUP BY apt.ReqId
		                                        )
                                           AND aprTrans.ApprovalStatus is Null 
	                                       AND wfUsers.WorkflowUserId = " + UserId;

//            string query = @" SELECT aprTrans.*
//                                FROM workflowtrans aprTrans
//                                LEFT JOIN WorkflowUsers wfUsers ON wfUsers.WorkflowRoleId = aprTrans.ApproverWFRoleId
//                                WHERE (aprTrans.ReqId + '-' + aprTrans.ApprovalOrder) IN (
//		                                SELECT aprTrans.ReqId + '-' + Min(aprTrans.ApprovalOrder) MinApprovalOrder
//		                                FROM workflowtrans aprTrans
//		                                WHERE aprTrans.ApproverId IS NULL
//		                                GROUP BY aprTrans.ReqId
//		                                )
//	                                AND wfUsers.WorkflowUserId =" + UserId;
            SqlCommand cmd = new SqlCommand(revisedQuery);
            List<WORKFLOWTRAN> recs = SelectByCommand(cmd);
            return recs;
        }
        public List<WORKFLOWTRAN> Get_ApprovalsHistoryBySourceCode(string SourceCode)
        {
            string query = @"     SELECT *
                                    FROM workflowtrans aprTrans
                                    left join RequestDetails reqDtl on aprTrans.ReqId = reqDtl.RequestId
                                   where TargetPhaseCode = '" + SourceCode + @"'
                                order by reqid desc, ApprovalOrder asc";
            SqlCommand cmd = new SqlCommand(query);
            List<WORKFLOWTRAN> recs = SelectByCommand(cmd);
            return recs;
        }
        public List<WORKFLOWTRAN> Get_RequestApprovalsHistory(string SourceCode, int? RequestId)
        {
            string query = @"     SELECT *
                                    FROM workflowtrans aprTrans
                                    left join RequestDetails reqDtl on aprTrans.ReqId = reqDtl.RequestId
                                   where TargetPhaseCode = '" + SourceCode + @"' and RequestId = "+RequestId+@"
                                order by reqid desc, ApprovalOrder desc";
            SqlCommand cmd = new SqlCommand(query);
            List<WORKFLOWTRAN> recs = SelectByCommand(cmd);
            return recs;
        }   
       
       
        #endregion       
       
    }
}
