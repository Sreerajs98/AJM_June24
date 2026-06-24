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
    public partial class WORKFLOWDETAIL_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static WORKFLOWDETAIL_DAL _singletonInstance = new WORKFLOWDETAIL_DAL();
        
        private WORKFLOWDETAIL_DAL ()
        {
        }
        
        public static WORKFLOWDETAIL_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(WORKFLOWDETAIL  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO WorkflowDetails(ApprovalOrder,WorkflowDesc,ExpectedTAT,EscallationLevel,NextLevEscWfDtlId,EmailGroupId,WorkflowId,ApproverWFRoleId,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpApprovalOrder,@inpWorkflowDesc,@inpExpectedTAT,@inpEscallationLevel,@inpNextLevEscWfDtlId,@inpEmailGroupId,@inpWorkflowId,@inpApproverWFRoleId,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpApprovalOrder",rec.APPROVALORDER);
			cmd.Parameters.AddWithValue("@inpWorkflowDesc",rec.WORKFLOWDESC);
			cmd.Parameters.AddWithValue("@inpExpectedTAT",rec.EXPECTEDTAT);
			cmd.Parameters.AddWithValue("@inpEscallationLevel",rec.ESCALLATIONLEVEL);
			cmd.Parameters.AddWithValue("@inpNextLevEscWfDtlId",rec.NEXTLEVESCWFDTLID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
			cmd.Parameters.AddWithValue("@inpApproverWFRoleId",rec.APPROVERWFROLEID);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(WORKFLOWDETAIL  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update WorkflowDetails
									 Set ApprovalOrder= @inpApprovalOrder , WorkflowDesc= @inpWorkflowDesc , ExpectedTAT= @inpExpectedTAT , EscallationLevel= @inpEscallationLevel , NextLevEscWfDtlId= @inpNextLevEscWfDtlId , EmailGroupId= @inpEmailGroupId , WorkflowId= @inpWorkflowId , ApproverWFRoleId= @inpApproverWFRoleId , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpApprovalOrder",rec.APPROVALORDER);
			cmd.Parameters.AddWithValue("@inpWorkflowDesc",rec.WORKFLOWDESC);
			cmd.Parameters.AddWithValue("@inpExpectedTAT",rec.EXPECTEDTAT);
			cmd.Parameters.AddWithValue("@inpEscallationLevel",rec.ESCALLATIONLEVEL);
			cmd.Parameters.AddWithValue("@inpNextLevEscWfDtlId",rec.NEXTLEVESCWFDTLID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
			cmd.Parameters.AddWithValue("@inpApproverWFRoleId",rec.APPROVERWFROLEID);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(WORKFLOWDETAIL  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from WorkflowDetails Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(WORKFLOWDETAIL rec ,DAL_MGR session)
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
