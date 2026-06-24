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
    public partial class PHASESHPINFO_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PHASESHPINFO_DAL _singletonInstance = new PHASESHPINFO_DAL();
        
        private PHASESHPINFO_DAL ()
        {
        }
        
        public static PHASESHPINFO_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PHASESHPINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO PhaseShpInfo(SHP_SchStartDate,SHP_ActualStartDate,SHP_SchCompDate,SHP_ActualCompDate,ShippedWeight,PhaseShpNotes,PhaseCode,PhaseShpRev,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpSHP_SchStartDate,@inpSHP_ActualStartDate,@inpSHP_SchCompDate,@inpSHP_ActualCompDate,@inpShippedWeight,@inpPhaseShpNotes,@inpPhaseCode,@inpPhaseShpRev,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpSHP_SchStartDate",rec.SHP_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpSHP_ActualStartDate",rec.SHP_ACTUALSTARTDATE);
			cmd.Parameters.AddWithValue("@inpSHP_SchCompDate",rec.SHP_SCHCOMPDATE);
			cmd.Parameters.AddWithValue("@inpSHP_ActualCompDate",rec.SHP_ACTUALCOMPDATE);
			cmd.Parameters.AddWithValue("@inpShippedWeight",rec.SHIPPEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpPhaseShpNotes",rec.PHASESHPNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseShpRev",rec.PHASESHPREV);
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
        
        private int Update(PHASESHPINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update PhaseShpInfo
									 Set SHP_SchStartDate= @inpSHP_SchStartDate , SHP_ActualStartDate= @inpSHP_ActualStartDate , SHP_SchCompDate= @inpSHP_SchCompDate , SHP_ActualCompDate= @inpSHP_ActualCompDate , ShippedWeight= @inpShippedWeight , PhaseShpNotes= @inpPhaseShpNotes , PhaseCode= @inpPhaseCode , PhaseShpRev= @inpPhaseShpRev , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpSHP_SchStartDate",rec.SHP_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpSHP_ActualStartDate",rec.SHP_ACTUALSTARTDATE);
			cmd.Parameters.AddWithValue("@inpSHP_SchCompDate",rec.SHP_SCHCOMPDATE);
			cmd.Parameters.AddWithValue("@inpSHP_ActualCompDate",rec.SHP_ACTUALCOMPDATE);
			cmd.Parameters.AddWithValue("@inpShippedWeight",rec.SHIPPEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpPhaseShpNotes",rec.PHASESHPNOTES);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseShpRev",rec.PHASESHPREV);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PHASESHPINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from PhaseShpInfo Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PHASESHPINFO rec ,DAL_MGR session)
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
