/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:01 PM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class ACTIVITYPLAN_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static ACTIVITYPLAN_DAL _singletonInstance = new ACTIVITYPLAN_DAL();
        
        private ACTIVITYPLAN_DAL ()
        {
        }
        
        public static ACTIVITYPLAN_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(ACTIVITYPLAN  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO ActivityPlans(SourceType,SourceCode,SourceRev,BRF_RevNo,ActivityId,ActivityActionId,ActionDate,InitiatingDept,TargetStatusId,Remarks,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpSourceType,@inpSourceCode,@inpSourceRev,@inpBRF_RevNo,@inpActivityId,@inpActivityActionId,@inpActionDate,@inpInitiatingDept,@inpTargetStatusId,@inpRemarks,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpSourceCode",rec.SOURCECODE);
			cmd.Parameters.AddWithValue("@inpSourceRev",rec.SOURCEREV);
			cmd.Parameters.AddWithValue("@inpBRF_RevNo",rec.BRF_REVNO);
			cmd.Parameters.AddWithValue("@inpActivityId",rec.ACTIVITYID);
			cmd.Parameters.AddWithValue("@inpActivityActionId",rec.ACTIVITYACTIONID);
			cmd.Parameters.AddWithValue("@inpActionDate",rec.ACTIONDATE);
			cmd.Parameters.AddWithValue("@inpInitiatingDept",rec.INITIATINGDEPT);
			cmd.Parameters.AddWithValue("@inpTargetStatusId",rec.TARGETSTATUSID);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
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
        
        private int Update(ACTIVITYPLAN  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update ActivityPlans
									 Set SourceType= @inpSourceType , SourceCode= @inpSourceCode , SourceRev= @inpSourceRev , BRF_RevNo= @inpBRF_RevNo , ActivityId= @inpActivityId , ActivityActionId= @inpActivityActionId , ActionDate= @inpActionDate , InitiatingDept= @inpInitiatingDept , TargetStatusId= @inpTargetStatusId , Remarks= @inpRemarks , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpSourceCode",rec.SOURCECODE);
			cmd.Parameters.AddWithValue("@inpSourceRev",rec.SOURCEREV);
			cmd.Parameters.AddWithValue("@inpBRF_RevNo",rec.BRF_REVNO);
			cmd.Parameters.AddWithValue("@inpActivityId",rec.ACTIVITYID);
			cmd.Parameters.AddWithValue("@inpActivityActionId",rec.ACTIVITYACTIONID);
			cmd.Parameters.AddWithValue("@inpActionDate",rec.ACTIONDATE);
			cmd.Parameters.AddWithValue("@inpInitiatingDept",rec.INITIATINGDEPT);
			cmd.Parameters.AddWithValue("@inpTargetStatusId",rec.TARGETSTATUSID);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(ACTIVITYPLAN  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from ActivityPlans Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(ACTIVITYPLAN rec ,DAL_MGR session)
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
