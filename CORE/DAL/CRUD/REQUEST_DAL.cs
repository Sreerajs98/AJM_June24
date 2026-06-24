/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:30 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class REQUEST_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static REQUEST_DAL _singletonInstance = new REQUEST_DAL();
        
        private REQUEST_DAL ()
        {
        }
        
        public static REQUEST_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(REQUEST  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Request(ApprovalStatus,RequestDate,RequestedPhaseStatus,RequestDesc,RequestorId,EmailGroupId,WorkflowId)
									 Values (@inpApprovalStatus,@inpRequestDate,@inpRequestedPhaseStatus,@inpRequestDesc,@inpRequestorId,@inpEmailGroupId,@inpWorkflowId)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpApprovalStatus",rec.APPROVALSTATUS);
			cmd.Parameters.AddWithValue("@inpRequestDate",rec.REQUESTDATE);
			cmd.Parameters.AddWithValue("@inpRequestedPhaseStatus",rec.REQUESTEDPHASESTATUS);
			cmd.Parameters.AddWithValue("@inpRequestDesc",rec.REQUESTDESC);
			cmd.Parameters.AddWithValue("@inpRequestorId",rec.REQUESTORID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(REQUEST  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Request
									 Set ApprovalStatus= @inpApprovalStatus , RequestDate= @inpRequestDate , RequestedPhaseStatus= @inpRequestedPhaseStatus , RequestDesc= @inpRequestDesc , RequestorId= @inpRequestorId , EmailGroupId= @inpEmailGroupId , WorkflowId= @inpWorkflowId
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpApprovalStatus",rec.APPROVALSTATUS);
			cmd.Parameters.AddWithValue("@inpRequestDate",rec.REQUESTDATE);
			cmd.Parameters.AddWithValue("@inpRequestedPhaseStatus",rec.REQUESTEDPHASESTATUS);
			cmd.Parameters.AddWithValue("@inpRequestDesc",rec.REQUESTDESC);
			cmd.Parameters.AddWithValue("@inpRequestorId",rec.REQUESTORID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(REQUEST  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Request Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(REQUEST rec ,DAL_MGR session)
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
