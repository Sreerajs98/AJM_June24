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
    public partial class PHASEFININFO_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PHASEFININFO_DAL _singletonInstance = new PHASEFININFO_DAL();
        
        private PHASEFININFO_DAL ()
        {
        }
        
        public static PHASEFININFO_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PHASEFININFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO PhaseFinInfo(PC_RequestedDate,PC_GivenDate,SC_RequestedDate,SC_GivenDate,LastShipDate,PhaseFinNotes,PhaseCode,PhaseFinRev,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpPC_RequestedDate,@inpPC_GivenDate,@inpSC_RequestedDate,@inpSC_GivenDate,@inpLastShipDate,@inpPhaseFinNotes,@inpPhaseCode,@inpPhaseFinRev,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpPC_RequestedDate",rec.PC_REQUESTEDDATE);
			cmd.Parameters.AddWithValue("@inpPC_GivenDate",rec.PC_GIVENDATE);
			cmd.Parameters.AddWithValue("@inpSC_RequestedDate",rec.SC_REQUESTEDDATE);
			cmd.Parameters.AddWithValue("@inpSC_GivenDate",rec.SC_GIVENDATE);
			cmd.Parameters.AddWithValue("@inpLastShipDate",rec.LASTSHIPDATE);
			cmd.Parameters.AddWithValue("@inpPhaseFinNotes",rec.PHASEFINNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseFinRev",rec.PHASEFINREV);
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
        
        private int Update(PHASEFININFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update PhaseFinInfo
									 Set PC_RequestedDate= @inpPC_RequestedDate , PC_GivenDate= @inpPC_GivenDate , SC_RequestedDate= @inpSC_RequestedDate , SC_GivenDate= @inpSC_GivenDate , LastShipDate= @inpLastShipDate , PhaseFinNotes= @inpPhaseFinNotes , PhaseCode= @inpPhaseCode , PhaseFinRev= @inpPhaseFinRev , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpPC_RequestedDate",rec.PC_REQUESTEDDATE);
			cmd.Parameters.AddWithValue("@inpPC_GivenDate",rec.PC_GIVENDATE);
			cmd.Parameters.AddWithValue("@inpSC_RequestedDate",rec.SC_REQUESTEDDATE);
			cmd.Parameters.AddWithValue("@inpSC_GivenDate",rec.SC_GIVENDATE);
			cmd.Parameters.AddWithValue("@inpLastShipDate",rec.LASTSHIPDATE);
			cmd.Parameters.AddWithValue("@inpPhaseFinNotes",rec.PHASEFINNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseFinRev",rec.PHASEFINREV);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PHASEFININFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from PhaseFinInfo Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PHASEFININFO rec ,DAL_MGR session)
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
