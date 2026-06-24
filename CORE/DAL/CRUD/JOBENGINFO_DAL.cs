/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:24 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class JOBENGINFO_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static JOBENGINFO_DAL _singletonInstance = new JOBENGINFO_DAL();
        
        private JOBENGINFO_DAL ()
        {
        }
        
        public static JOBENGINFO_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(JOBENGINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO JobEngInfo(ApprovalEngGroupId,DetailingEngGroupId,APD_SchStartDate,APD_ActRelDate,ERD_SchStartDate,ERD_ActRelDate,JobEngNotes,JobCode,JobEngRev,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpApprovalEngGroupId,@inpDetailingEngGroupId,@inpAPD_SchStartDate,@inpAPD_ActRelDate,@inpERD_SchStartDate,@inpERD_ActRelDate,@inpJobEngNotes,@inpJobCode,@inpJobEngRev,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpApprovalEngGroupId",rec.APPROVALENGGROUPID);
			cmd.Parameters.AddWithValue("@inpDetailingEngGroupId",rec.DETAILINGENGGROUPID);
			cmd.Parameters.AddWithValue("@inpAPD_SchStartDate",rec.APD_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpAPD_ActRelDate",rec.APD_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpERD_SchStartDate",rec.ERD_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpERD_ActRelDate",rec.ERD_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpJobEngNotes",rec.JOBENGNOTES);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobEngRev",rec.JOBENGREV);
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
        
        private int Update(JOBENGINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update JobEngInfo
									 Set ApprovalEngGroupId= @inpApprovalEngGroupId , DetailingEngGroupId= @inpDetailingEngGroupId , APD_SchStartDate= @inpAPD_SchStartDate , APD_ActRelDate= @inpAPD_ActRelDate , ERD_SchStartDate= @inpERD_SchStartDate , ERD_ActRelDate= @inpERD_ActRelDate , JobEngNotes= @inpJobEngNotes , JobCode= @inpJobCode , JobEngRev= @inpJobEngRev , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpApprovalEngGroupId",rec.APPROVALENGGROUPID);
			cmd.Parameters.AddWithValue("@inpDetailingEngGroupId",rec.DETAILINGENGGROUPID);
			cmd.Parameters.AddWithValue("@inpAPD_SchStartDate",rec.APD_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpAPD_ActRelDate",rec.APD_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpERD_SchStartDate",rec.ERD_SCHSTARTDATE);
			cmd.Parameters.AddWithValue("@inpERD_ActRelDate",rec.ERD_ACTRELDATE);
			cmd.Parameters.AddWithValue("@inpJobEngNotes",rec.JOBENGNOTES);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobEngRev",rec.JOBENGREV);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(JOBENGINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from JobEngInfo Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(JOBENGINFO rec ,DAL_MGR session)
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
