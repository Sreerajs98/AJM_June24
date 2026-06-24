/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:31 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class WORKFLOWTRAN_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static WORKFLOWTRAN_DAL _singletonInstance = new WORKFLOWTRAN_DAL();
        
        private WORKFLOWTRAN_DAL ()
        {
        }
        
        public static WORKFLOWTRAN_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(WORKFLOWTRAN  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO WorkflowTrans(ReqId,WfDetailId,ApproverId,ApproverWFRoleId,ApprovalOrder,RequestDate,ApprovedDate,ExpectedTAT,ActualTAT,RequestingStatus,ApprovalStatus,EscallationLevel,NextLevEscWfDtlId,EmailGroupId,ApproverRemarks,RequestedPhaseStatus)
									 Values (@inpReqId,@inpWfDetailId,@inpApproverId,@inpApproverWFRoleId,@inpApprovalOrder,@inpRequestDate,@inpApprovedDate,@inpExpectedTAT,@inpActualTAT,@inpRequestingStatus,@inpApprovalStatus,@inpEscallationLevel,@inpNextLevEscWfDtlId,@inpEmailGroupId,@inpApproverRemarks,@inpRequestedPhaseStatus)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpReqId",rec.REQID);
			cmd.Parameters.AddWithValue("@inpWfDetailId",rec.WFDETAILID);
			cmd.Parameters.AddWithValue("@inpApproverId",rec.APPROVERID);
			cmd.Parameters.AddWithValue("@inpApproverWFRoleId",rec.APPROVERWFROLEID);
			cmd.Parameters.AddWithValue("@inpApprovalOrder",rec.APPROVALORDER);
			cmd.Parameters.AddWithValue("@inpRequestDate",rec.REQUESTDATE);
			cmd.Parameters.AddWithValue("@inpApprovedDate",rec.APPROVEDDATE);
			cmd.Parameters.AddWithValue("@inpExpectedTAT",rec.EXPECTEDTAT);
			cmd.Parameters.AddWithValue("@inpActualTAT",rec.ACTUALTAT);
			cmd.Parameters.AddWithValue("@inpRequestingStatus",rec.REQUESTINGSTATUS);
			cmd.Parameters.AddWithValue("@inpApprovalStatus",rec.APPROVALSTATUS);
			cmd.Parameters.AddWithValue("@inpEscallationLevel",rec.ESCALLATIONLEVEL);
			cmd.Parameters.AddWithValue("@inpNextLevEscWfDtlId",rec.NEXTLEVESCWFDTLID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpApproverRemarks",rec.APPROVERREMARKS);
			cmd.Parameters.AddWithValue("@inpRequestedPhaseStatus",rec.REQUESTEDPHASESTATUS);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(WORKFLOWTRAN  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update WorkflowTrans
									 Set ReqId= @inpReqId , WfDetailId= @inpWfDetailId , ApproverId= @inpApproverId , ApproverWFRoleId= @inpApproverWFRoleId , ApprovalOrder= @inpApprovalOrder , RequestDate= @inpRequestDate , ApprovedDate= @inpApprovedDate , ExpectedTAT= @inpExpectedTAT , ActualTAT= @inpActualTAT , RequestingStatus= @inpRequestingStatus , ApprovalStatus= @inpApprovalStatus , EscallationLevel= @inpEscallationLevel , NextLevEscWfDtlId= @inpNextLevEscWfDtlId , EmailGroupId= @inpEmailGroupId , ApproverRemarks= @inpApproverRemarks , RequestedPhaseStatus= @inpRequestedPhaseStatus
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpReqId",rec.REQID);
			cmd.Parameters.AddWithValue("@inpWfDetailId",rec.WFDETAILID);
			cmd.Parameters.AddWithValue("@inpApproverId",rec.APPROVERID);
			cmd.Parameters.AddWithValue("@inpApproverWFRoleId",rec.APPROVERWFROLEID);
			cmd.Parameters.AddWithValue("@inpApprovalOrder",rec.APPROVALORDER);
			cmd.Parameters.AddWithValue("@inpRequestDate",rec.REQUESTDATE);
			cmd.Parameters.AddWithValue("@inpApprovedDate",rec.APPROVEDDATE);
			cmd.Parameters.AddWithValue("@inpExpectedTAT",rec.EXPECTEDTAT);
			cmd.Parameters.AddWithValue("@inpActualTAT",rec.ACTUALTAT);
			cmd.Parameters.AddWithValue("@inpRequestingStatus",rec.REQUESTINGSTATUS);
			cmd.Parameters.AddWithValue("@inpApprovalStatus",rec.APPROVALSTATUS);
			cmd.Parameters.AddWithValue("@inpEscallationLevel",rec.ESCALLATIONLEVEL);
			cmd.Parameters.AddWithValue("@inpNextLevEscWfDtlId",rec.NEXTLEVESCWFDTLID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpApproverRemarks",rec.APPROVERREMARKS);
			cmd.Parameters.AddWithValue("@inpRequestedPhaseStatus",rec.REQUESTEDPHASESTATUS);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(WORKFLOWTRAN  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from WorkflowTrans Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(WORKFLOWTRAN rec ,DAL_MGR session)
        {
            int RowsAffected = 0;
            try
            {
                using (SqlCommand cmd = session.CreateCommand())
                {
                    if (rec.CurrentState == RECORDSTATE.Record_Added)
                        RowsAffected = Insert(rec, cmd);
                    else
                        if (rec.CurrentState == RECORDSTATE.Record_Deleted)
                            RowsAffected = Delete(rec, cmd);
                        else
                            if (rec.CurrentState == RECORDSTATE.Record_Updated)
                                RowsAffected = Update(rec, cmd);
                            else
                                throw (new ApplicationException("No Changes Found to Save"));
                                
                    // rec.CurrentState = RECORDSTATE.Record_UnChanged;
                }
            }
            catch (Exception ee)
            {
                session.Rollback();
                session.LogDataAccessErrors(ee);
                throw ee;
            }
            return RowsAffected;
        }       
    }
}
