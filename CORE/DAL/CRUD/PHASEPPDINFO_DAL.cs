/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:29 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class PHASEPPDINFO_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PHASEPPDINFO_DAL _singletonInstance = new PHASEPPDINFO_DAL();
        
        private PHASEPPDINFO_DAL ()
        {
        }
        
        public static PHASEPPDINFO_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PHASEPPDINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO PhasePPDInfo(FAB_SchStartDate,FAB_ActRelDate,FAB_CompSchDate,FAB_CompActDate,FabVarianceReason,PhasePPDNotes,PhaseCode,PhasePPDRev,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpFAB_SchStartDate,@inpFAB_ActRelDate,@inpFAB_CompSchDate,@inpFAB_CompActDate,@inpFabVarianceReason,@inpPhasePPDNotes,@inpPhaseCode,@inpPhasePPDRev,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpFAB_SchStartDate",rec.FAB_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpFAB_ActRelDate",rec.FAB_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpFAB_CompSchDate",rec.FAB_COMPSCHDATE);
			cmd.Parameters.AddWithValue("@inpFAB_CompActDate",rec.FAB_COMPACTDATE);
			cmd.Parameters.AddWithValue("@inpFabVarianceReason",rec.FABVARIANCEREASON);
			cmd.Parameters.AddWithValue("@inpPhasePPDNotes",rec.PHASEPPDNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhasePPDRev",rec.PHASEPPDREV);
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
        
        private int Update(PHASEPPDINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update PhasePPDInfo
									 Set FAB_SchStartDate= @inpFAB_SchStartDate , FAB_ActRelDate= @inpFAB_ActRelDate , FAB_CompSchDate= @inpFAB_CompSchDate , FAB_CompActDate= @inpFAB_CompActDate , FabVarianceReason= @inpFabVarianceReason , PhasePPDNotes= @inpPhasePPDNotes , PhaseCode= @inpPhaseCode , PhasePPDRev= @inpPhasePPDRev , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpFAB_SchStartDate",rec.FAB_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpFAB_ActRelDate",rec.FAB_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpFAB_CompSchDate",rec.FAB_COMPSCHDATE);
			cmd.Parameters.AddWithValue("@inpFAB_CompActDate",rec.FAB_COMPACTDATE);
			cmd.Parameters.AddWithValue("@inpFabVarianceReason",rec.FABVARIANCEREASON);
			cmd.Parameters.AddWithValue("@inpPhasePPDNotes",rec.PHASEPPDNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhasePPDRev",rec.PHASEPPDREV);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PHASEPPDINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from PhasePPDInfo Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PHASEPPDINFO rec ,DAL_MGR session)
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
