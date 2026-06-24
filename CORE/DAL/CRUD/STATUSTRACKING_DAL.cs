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
    public partial class STATUSTRACKING_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static STATUSTRACKING_DAL _singletonInstance = new STATUSTRACKING_DAL();
        
        private STATUSTRACKING_DAL ()
        {
        }
        
        public static STATUSTRACKING_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(STATUSTRACKING  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO StatusTrackings(PhaseCode,PhaseRev,BrfRev,StatusConfigId,ActivityStatusCode,ActionDate,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,ActivityPlanId,IsActive)
									 Values (@inpPhaseCode,@inpPhaseRev,@inpBrfRev,@inpStatusConfigId,@inpActivityStatusCode,@inpActionDate,@inpCreatedBy,@inpCreatedDate,@inpUpdatedBy,@inpUpdatedDate,@inpActivityPlanId,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseRev",rec.PHASEREV);
			cmd.Parameters.AddWithValue("@inpBrfRev",rec.BRFREV);
			cmd.Parameters.AddWithValue("@inpStatusConfigId",rec.STATUSCONFIGID);
			cmd.Parameters.AddWithValue("@inpActivityStatusCode",rec.ACTIVITYSTATUSCODE);
			cmd.Parameters.AddWithValue("@inpActionDate",rec.ACTIONDATE);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpActivityPlanId",rec.ACTIVITYPLANID);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(STATUSTRACKING  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update StatusTrackings
									 Set PhaseCode= @inpPhaseCode , PhaseRev= @inpPhaseRev , BrfRev= @inpBrfRev , StatusConfigId= @inpStatusConfigId , ActivityStatusCode= @inpActivityStatusCode , ActionDate= @inpActionDate , CreatedBy= @inpCreatedBy , CreatedDate= @inpCreatedDate , UpdatedBy= @inpUpdatedBy , UpdatedDate= @inpUpdatedDate , ActivityPlanId= @inpActivityPlanId , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseRev",rec.PHASEREV);
			cmd.Parameters.AddWithValue("@inpBrfRev",rec.BRFREV);
			cmd.Parameters.AddWithValue("@inpStatusConfigId",rec.STATUSCONFIGID);
			cmd.Parameters.AddWithValue("@inpActivityStatusCode",rec.ACTIVITYSTATUSCODE);
			cmd.Parameters.AddWithValue("@inpActionDate",rec.ACTIONDATE);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpActivityPlanId",rec.ACTIVITYPLANID);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(STATUSTRACKING  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from StatusTrackings Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(STATUSTRACKING rec ,DAL_MGR session)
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
