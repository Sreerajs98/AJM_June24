/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:21 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class CHANGEHISTORY_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static CHANGEHISTORY_DAL _singletonInstance = new CHANGEHISTORY_DAL();
        
        private CHANGEHISTORY_DAL ()
        {
        }
        
        public static CHANGEHISTORY_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(CHANGEHISTORY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO ChangeHistory(PriorStateId,NewStateId,StateChangeDate,RequestorId,WorkflowId,Remarks,SourceType,SourceCode,SourceRev,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpPriorStateId,@inpNewStateId,@inpStateChangeDate,@inpRequestorId,@inpWorkflowId,@inpRemarks,@inpSourceType,@inpSourceCode,@inpSourceRev,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpPriorStateId",rec.PRIORSTATEID);
			cmd.Parameters.AddWithValue("@inpNewStateId",rec.NEWSTATEID);
			cmd.Parameters.AddWithValue("@inpStateChangeDate",rec.STATECHANGEDATE);
			cmd.Parameters.AddWithValue("@inpRequestorId",rec.REQUESTORID);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpSourceCode",rec.SOURCECODE);
			cmd.Parameters.AddWithValue("@inpSourceRev",rec.SOURCEREV);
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
        
        private int Update(CHANGEHISTORY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update ChangeHistory
									 Set PriorStateId= @inpPriorStateId , NewStateId= @inpNewStateId , StateChangeDate= @inpStateChangeDate , RequestorId= @inpRequestorId , WorkflowId= @inpWorkflowId , Remarks= @inpRemarks , SourceType= @inpSourceType , SourceCode= @inpSourceCode , SourceRev= @inpSourceRev , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpPriorStateId",rec.PRIORSTATEID);
			cmd.Parameters.AddWithValue("@inpNewStateId",rec.NEWSTATEID);
			cmd.Parameters.AddWithValue("@inpStateChangeDate",rec.STATECHANGEDATE);
			cmd.Parameters.AddWithValue("@inpRequestorId",rec.REQUESTORID);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpSourceCode",rec.SOURCECODE);
			cmd.Parameters.AddWithValue("@inpSourceRev",rec.SOURCEREV);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(CHANGEHISTORY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from ChangeHistory Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(CHANGEHISTORY rec ,DAL_MGR session)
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
