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
    public partial class PHASETYPE_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PHASETYPE_DAL _singletonInstance = new PHASETYPE_DAL();
        
        private PHASETYPE_DAL ()
        {
        }
        
        public static PHASETYPE_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PHASETYPE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO PhaseTypes(PhaseTypeCode,PhaseDesc,PhaseRange,RangeStart,RangeEnd,IsActive)
									 Values (@inpPhaseTypeCode,@inpPhaseDesc,@inpPhaseRange,@inpRangeStart,@inpRangeEnd,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpPhaseTypeCode",rec.PHASETYPECODE);
			cmd.Parameters.AddWithValue("@inpPhaseDesc",rec.PHASEDESC);
			cmd.Parameters.AddWithValue("@inpPhaseRange",rec.PHASERANGE);
			cmd.Parameters.AddWithValue("@inpRangeStart",rec.RANGESTART);
			cmd.Parameters.AddWithValue("@inpRangeEnd",rec.RANGEEND);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(PHASETYPE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update PhaseTypes
									 Set PhaseTypeCode= @inpPhaseTypeCode , PhaseDesc= @inpPhaseDesc , PhaseRange= @inpPhaseRange , RangeStart= @inpRangeStart , RangeEnd= @inpRangeEnd , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpPhaseTypeCode",rec.PHASETYPECODE);
			cmd.Parameters.AddWithValue("@inpPhaseDesc",rec.PHASEDESC);
			cmd.Parameters.AddWithValue("@inpPhaseRange",rec.PHASERANGE);
			cmd.Parameters.AddWithValue("@inpRangeStart",rec.RANGESTART);
			cmd.Parameters.AddWithValue("@inpRangeEnd",rec.RANGEEND);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PHASETYPE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from PhaseTypes Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PHASETYPE rec ,DAL_MGR session)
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
