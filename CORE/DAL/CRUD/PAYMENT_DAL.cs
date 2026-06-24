/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:27 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class PAYMENT_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PAYMENT_DAL _singletonInstance = new PAYMENT_DAL();
        
        private PAYMENT_DAL ()
        {
        }
        
        public static PAYMENT_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PAYMENT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Payments(TransactionDate,CurrencyCode,CurrencyRate,TransactionAmount,FunctionalAmount,PurchaseOrder_Ref,Invoice_Ref,PaymentNotes,SubContractorId,PhaseCode,PhasePaymentRev,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpTransactionDate,@inpCurrencyCode,@inpCurrencyRate,@inpTransactionAmount,@inpFunctionalAmount,@inpPurchaseOrder_Ref,@inpInvoice_Ref,@inpPaymentNotes,@inpSubContractorId,@inpPhaseCode,@inpPhasePaymentRev,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpTransactionDate",rec.TRANSACTIONDATE);
			cmd.Parameters.AddWithValue("@inpCurrencyCode",rec.CURRENCYCODE);
			cmd.Parameters.AddWithValue("@inpCurrencyRate",rec.CURRENCYRATE);
			cmd.Parameters.AddWithValue("@inpTransactionAmount",rec.TRANSACTIONAMOUNT);
			cmd.Parameters.AddWithValue("@inpFunctionalAmount",rec.FUNCTIONALAMOUNT);
			cmd.Parameters.AddWithValue("@inpPurchaseOrder_Ref",rec.PURCHASEORDER_REF);
			cmd.Parameters.AddWithValue("@inpInvoice_Ref",rec.INVOICE_REF);
			cmd.Parameters.AddWithValue("@inpPaymentNotes",rec.PAYMENTNOTES);
			cmd.Parameters.AddWithValue("@inpSubContractorId",rec.SUBCONTRACTORID);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhasePaymentRev",rec.PHASEPAYMENTREV);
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
        
        private int Update(PAYMENT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Payments
									 Set TransactionDate= @inpTransactionDate , CurrencyCode= @inpCurrencyCode , CurrencyRate= @inpCurrencyRate , TransactionAmount= @inpTransactionAmount , FunctionalAmount= @inpFunctionalAmount , PurchaseOrder_Ref= @inpPurchaseOrder_Ref , Invoice_Ref= @inpInvoice_Ref , PaymentNotes= @inpPaymentNotes , SubContractorId= @inpSubContractorId , PhaseCode= @inpPhaseCode , PhasePaymentRev= @inpPhasePaymentRev , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpTransactionDate",rec.TRANSACTIONDATE);
			cmd.Parameters.AddWithValue("@inpCurrencyCode",rec.CURRENCYCODE);
			cmd.Parameters.AddWithValue("@inpCurrencyRate",rec.CURRENCYRATE);
			cmd.Parameters.AddWithValue("@inpTransactionAmount",rec.TRANSACTIONAMOUNT);
			cmd.Parameters.AddWithValue("@inpFunctionalAmount",rec.FUNCTIONALAMOUNT);
			cmd.Parameters.AddWithValue("@inpPurchaseOrder_Ref",rec.PURCHASEORDER_REF);
			cmd.Parameters.AddWithValue("@inpInvoice_Ref",rec.INVOICE_REF);
			cmd.Parameters.AddWithValue("@inpPaymentNotes",rec.PAYMENTNOTES);
			cmd.Parameters.AddWithValue("@inpSubContractorId",rec.SUBCONTRACTORID);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhasePaymentRev",rec.PHASEPAYMENTREV);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PAYMENT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Payments Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PAYMENT rec ,DAL_MGR session)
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
