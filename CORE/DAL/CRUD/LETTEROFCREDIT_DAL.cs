/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:26 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class LETTEROFCREDIT_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static LETTEROFCREDIT_DAL _singletonInstance = new LETTEROFCREDIT_DAL();
        
        private LETTEROFCREDIT_DAL ()
        {
        }
        
        public static LETTEROFCREDIT_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(LETTEROFCREDIT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO LetterofCredits(LC_Number,ReceivedDate,AmendedDate,LastShipmentDate,LCExpiryDate,ChargesTobeBornedBy,Remarks,JobCode,JobRevision,PaymentTermId,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpLC_Number,@inpReceivedDate,@inpAmendedDate,@inpLastShipmentDate,@inpLCExpiryDate,@inpChargesTobeBornedBy,@inpRemarks,@inpJobCode,@inpJobRevision,@inpPaymentTermId,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpLC_Number",rec.LC_NUMBER);
			cmd.Parameters.AddWithValue("@inpReceivedDate",rec.RECEIVEDDATE);
			cmd.Parameters.AddWithValue("@inpAmendedDate",rec.AMENDEDDATE);
			cmd.Parameters.AddWithValue("@inpLastShipmentDate",rec.LASTSHIPMENTDATE);
			cmd.Parameters.AddWithValue("@inpLCExpiryDate",rec.LCEXPIRYDATE);
			cmd.Parameters.AddWithValue("@inpChargesTobeBornedBy",rec.CHARGESTOBEBORNEDBY);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRevision",rec.JOBREVISION);
			cmd.Parameters.AddWithValue("@inpPaymentTermId",rec.PAYMENTTERMID);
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
        
        private int Update(LETTEROFCREDIT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update LetterofCredits
									 Set LC_Number= @inpLC_Number , ReceivedDate= @inpReceivedDate , AmendedDate= @inpAmendedDate , LastShipmentDate= @inpLastShipmentDate , LCExpiryDate= @inpLCExpiryDate , ChargesTobeBornedBy= @inpChargesTobeBornedBy , Remarks= @inpRemarks , JobCode= @inpJobCode , JobRevision= @inpJobRevision , PaymentTermId= @inpPaymentTermId , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpLC_Number",rec.LC_NUMBER);
			cmd.Parameters.AddWithValue("@inpReceivedDate",rec.RECEIVEDDATE);
			cmd.Parameters.AddWithValue("@inpAmendedDate",rec.AMENDEDDATE);
			cmd.Parameters.AddWithValue("@inpLastShipmentDate",rec.LASTSHIPMENTDATE);
			cmd.Parameters.AddWithValue("@inpLCExpiryDate",rec.LCEXPIRYDATE);
			cmd.Parameters.AddWithValue("@inpChargesTobeBornedBy",rec.CHARGESTOBEBORNEDBY);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRevision",rec.JOBREVISION);
			cmd.Parameters.AddWithValue("@inpPaymentTermId",rec.PAYMENTTERMID);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(LETTEROFCREDIT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from LetterofCredits Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(LETTEROFCREDIT rec ,DAL_MGR session)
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
