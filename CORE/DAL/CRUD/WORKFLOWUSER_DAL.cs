/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:32 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class WORKFLOWUSER_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static WORKFLOWUSER_DAL _singletonInstance = new WORKFLOWUSER_DAL();
        
        private WORKFLOWUSER_DAL ()
        {
        }
        
        public static WORKFLOWUSER_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(WORKFLOWUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO WorkflowUsers(WorkflowRoleId,WorkflowUserId,AssignedDate,Remarks,IsActive)
									 Values (@inpWorkflowRoleId,@inpWorkflowUserId,@inpAssignedDate,@inpRemarks,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpWorkflowRoleId",rec.WORKFLOWROLEID);
			cmd.Parameters.AddWithValue("@inpWorkflowUserId",rec.WORKFLOWUSERID);
			cmd.Parameters.AddWithValue("@inpAssignedDate",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(WORKFLOWUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update WorkflowUsers
									 Set WorkflowRoleId= @inpWorkflowRoleId , WorkflowUserId= @inpWorkflowUserId , AssignedDate= @inpAssignedDate , Remarks= @inpRemarks , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpWorkflowRoleId",rec.WORKFLOWROLEID);
			cmd.Parameters.AddWithValue("@inpWorkflowUserId",rec.WORKFLOWUSERID);
			cmd.Parameters.AddWithValue("@inpAssignedDate",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(WORKFLOWUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from WorkflowUsers Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(WORKFLOWUSER rec ,DAL_MGR session)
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
