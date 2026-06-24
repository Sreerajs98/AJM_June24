/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:28 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class PHASEENGINFO_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PHASEENGINFO_DAL _singletonInstance = new PHASEENGINFO_DAL();
        
        private PHASEENGINFO_DAL ()
        {
        }
        
        public static PHASEENGINFO_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PHASEENGINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO PhaseEngInfo(SPD_SchStartDate,SPD_ActRelDate,BOMWeight,PhaseEngNotes,PhaseCode,PhaseEngRev,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpSPD_SchStartDate,@inpSPD_ActRelDate,@inpBOMWeight,@inpPhaseEngNotes,@inpPhaseCode,@inpPhaseEngRev,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpSPD_SchStartDate",rec.SPD_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpSPD_ActRelDate",rec.SPD_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpBOMWeight",rec.BOMWEIGHT);
			cmd.Parameters.AddWithValue("@inpPhaseEngNotes",rec.PHASEENGNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseEngRev",rec.PHASEENGREV);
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
        
        private int Update(PHASEENGINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update PhaseEngInfo
									 Set SPD_SchStartDate= @inpSPD_SchStartDate , SPD_ActRelDate= @inpSPD_ActRelDate , BOMWeight= @inpBOMWeight , PhaseEngNotes= @inpPhaseEngNotes , PhaseCode= @inpPhaseCode , PhaseEngRev= @inpPhaseEngRev , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpSPD_SchStartDate",rec.SPD_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpSPD_ActRelDate",rec.SPD_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpBOMWeight",rec.BOMWEIGHT);
			cmd.Parameters.AddWithValue("@inpPhaseEngNotes",rec.PHASEENGNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseEngRev",rec.PHASEENGREV);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PHASEENGINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from PhaseEngInfo Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PHASEENGINFO rec ,DAL_MGR session)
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
