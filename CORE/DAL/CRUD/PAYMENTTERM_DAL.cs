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
    public partial class PAYMENTTERM_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PAYMENTTERM_DAL _singletonInstance = new PAYMENTTERM_DAL();
        
        private PAYMENTTERM_DAL ()
        {
        }
        
        public static PAYMENTTERM_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PAYMENTTERM  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO PaymentTerms(MileStone,PaymentModeId,Description,PaymentPercentage,PaymentValue,JobCode,JobRevision,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpMileStone,@inpPaymentModeId,@inpDescription,@inpPaymentPercentage,@inpPaymentValue,@inpJobCode,@inpJobRevision,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpMileStone",rec.MILESTONE);
			cmd.Parameters.AddWithValue("@inpPaymentModeId",rec.PAYMENTMODEID);
			cmd.Parameters.AddWithValue("@inpDescription",rec.DESCRIPTION);
			cmd.Parameters.AddWithValue("@inpPaymentPercentage",rec.PAYMENTPERCENTAGE);
			cmd.Parameters.AddWithValue("@inpPaymentValue",rec.PAYMENTVALUE);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRevision",rec.JOBREVISION);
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
        
        private int Update(PAYMENTTERM  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update PaymentTerms
									 Set MileStone= @inpMileStone , PaymentModeId= @inpPaymentModeId , Description= @inpDescription , PaymentPercentage= @inpPaymentPercentage , PaymentValue= @inpPaymentValue , JobCode= @inpJobCode , JobRevision= @inpJobRevision , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpMileStone",rec.MILESTONE);
			cmd.Parameters.AddWithValue("@inpPaymentModeId",rec.PAYMENTMODEID);
			cmd.Parameters.AddWithValue("@inpDescription",rec.DESCRIPTION);
			cmd.Parameters.AddWithValue("@inpPaymentPercentage",rec.PAYMENTPERCENTAGE);
			cmd.Parameters.AddWithValue("@inpPaymentValue",rec.PAYMENTVALUE);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRevision",rec.JOBREVISION);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PAYMENTTERM  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from PaymentTerms Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PAYMENTTERM rec ,DAL_MGR session)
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
