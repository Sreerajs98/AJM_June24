/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:23 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class INQUIRY_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static INQUIRY_DAL _singletonInstance = new INQUIRY_DAL();
        
        private INQUIRY_DAL ()
        {
        }
        
        public static INQUIRY_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(INQUIRY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Inquiries(AreaPrefix,QuoteYear,HOQ_Number,HOQCode,ManualHOQCode,QuoteRevision,QuoteReceivedDate,QuoteScheduledDate,QuoteReleasedDate,SalesManagerId,SaleEngineerId,EstEngineerId,SalesOfficeId,RegionalOfficeId,EstimationNotes,InquiryType,InquiryStatus,ConvertedToJobCode,RevisionNotes,BRF_Revision,NumberOfBuildings,ProgressStatus,BatchId,IsUnPostedDraft,PostingError,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpAreaPrefix,@inpQuoteYear,@inpHOQ_Number,@inpHOQCode,@inpManualHOQCode,@inpQuoteRevision,@inpQuoteReceivedDate,@inpQuoteScheduledDate,@inpQuoteReleasedDate,@inpSalesManagerId,@inpSaleEngineerId,@inpEstEngineerId,@inpSalesOfficeId,@inpRegionalOfficeId,@inpEstimationNotes,@inpInquiryType,@inpInquiryStatus,@inpConvertedToJobCode,@inpRevisionNotes,@inpBRF_Revision,@inpNumberOfBuildings,@inpProgressStatus,@inpBatchId,@inpIsUnPostedDraft,@inpPostingError,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpAreaPrefix",rec.AREAPREFIX);
			cmd.Parameters.AddWithValue("@inpQuoteYear",rec.QUOTEYEAR);
			cmd.Parameters.AddWithValue("@inpHOQ_Number",rec.HOQ_NUMBER);
			cmd.Parameters.AddWithValue("@inpHOQCode",rec.HOQCODE);
			cmd.Parameters.AddWithValue("@inpManualHOQCode",rec.MANUALHOQCODE);
			cmd.Parameters.AddWithValue("@inpQuoteRevision",rec.QUOTEREVISION);
			cmd.Parameters.AddWithValue("@inpQuoteReceivedDate",rec.QUOTERECEIVEDDATE);
			cmd.Parameters.AddWithValue("@inpQuoteScheduledDate",rec.QUOTESCHEDULEDDATE);
			cmd.Parameters.AddWithValue("@inpQuoteReleasedDate",rec.QUOTERELEASEDDATE);
			cmd.Parameters.AddWithValue("@inpSalesManagerId",rec.SALESMANAGERID);
			cmd.Parameters.AddWithValue("@inpSaleEngineerId",rec.SALEENGINEERID);
			cmd.Parameters.AddWithValue("@inpEstEngineerId",rec.ESTENGINEERID);
			cmd.Parameters.AddWithValue("@inpSalesOfficeId",rec.SALESOFFICEID);
			cmd.Parameters.AddWithValue("@inpRegionalOfficeId",rec.REGIONALOFFICEID);
			cmd.Parameters.AddWithValue("@inpEstimationNotes",rec.ESTIMATIONNOTES);
			cmd.Parameters.AddWithValue("@inpInquiryType",rec.INQUIRYTYPE);
			cmd.Parameters.AddWithValue("@inpInquiryStatus",rec.INQUIRYSTATUS);
			cmd.Parameters.AddWithValue("@inpConvertedToJobCode",rec.CONVERTEDTOJOBCODE);
			cmd.Parameters.AddWithValue("@inpRevisionNotes",rec.REVISIONNOTES);
			cmd.Parameters.AddWithValue("@inpBRF_Revision",rec.BRF_REVISION);
			cmd.Parameters.AddWithValue("@inpNumberOfBuildings",rec.NUMBEROFBUILDINGS);
			cmd.Parameters.AddWithValue("@inpProgressStatus",rec.PROGRESSSTATUS);
			cmd.Parameters.AddWithValue("@inpBatchId",rec.BATCHID);
			cmd.Parameters.AddWithValue("@inpIsUnPostedDraft",((rec.ISUNPOSTEDDRAFT== true)?1:0));
			cmd.Parameters.AddWithValue("@inpPostingError",rec.POSTINGERROR);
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
        
        private int Update(INQUIRY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Inquiries
									 Set AreaPrefix= @inpAreaPrefix , QuoteYear= @inpQuoteYear , HOQ_Number= @inpHOQ_Number , HOQCode= @inpHOQCode , ManualHOQCode= @inpManualHOQCode , QuoteRevision= @inpQuoteRevision , QuoteReceivedDate= @inpQuoteReceivedDate , QuoteScheduledDate= @inpQuoteScheduledDate , QuoteReleasedDate= @inpQuoteReleasedDate , SalesManagerId= @inpSalesManagerId , SaleEngineerId= @inpSaleEngineerId , EstEngineerId= @inpEstEngineerId , SalesOfficeId= @inpSalesOfficeId , RegionalOfficeId= @inpRegionalOfficeId , EstimationNotes= @inpEstimationNotes , InquiryType= @inpInquiryType , InquiryStatus= @inpInquiryStatus , ConvertedToJobCode= @inpConvertedToJobCode , RevisionNotes= @inpRevisionNotes , BRF_Revision= @inpBRF_Revision , NumberOfBuildings= @inpNumberOfBuildings , ProgressStatus= @inpProgressStatus , BatchId= @inpBatchId , IsUnPostedDraft= @inpIsUnPostedDraft , PostingError= @inpPostingError , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpAreaPrefix",rec.AREAPREFIX);
			cmd.Parameters.AddWithValue("@inpQuoteYear",rec.QUOTEYEAR);
			cmd.Parameters.AddWithValue("@inpHOQ_Number",rec.HOQ_NUMBER);
			cmd.Parameters.AddWithValue("@inpHOQCode",rec.HOQCODE);
			cmd.Parameters.AddWithValue("@inpManualHOQCode",rec.MANUALHOQCODE);
			cmd.Parameters.AddWithValue("@inpQuoteRevision",rec.QUOTEREVISION);
			cmd.Parameters.AddWithValue("@inpQuoteReceivedDate",rec.QUOTERECEIVEDDATE);
			cmd.Parameters.AddWithValue("@inpQuoteScheduledDate",rec.QUOTESCHEDULEDDATE);
			cmd.Parameters.AddWithValue("@inpQuoteReleasedDate",rec.QUOTERELEASEDDATE);
			cmd.Parameters.AddWithValue("@inpSalesManagerId",rec.SALESMANAGERID);
			cmd.Parameters.AddWithValue("@inpSaleEngineerId",rec.SALEENGINEERID);
			cmd.Parameters.AddWithValue("@inpEstEngineerId",rec.ESTENGINEERID);
			cmd.Parameters.AddWithValue("@inpSalesOfficeId",rec.SALESOFFICEID);
			cmd.Parameters.AddWithValue("@inpRegionalOfficeId",rec.REGIONALOFFICEID);
			cmd.Parameters.AddWithValue("@inpEstimationNotes",rec.ESTIMATIONNOTES);
			cmd.Parameters.AddWithValue("@inpInquiryType",rec.INQUIRYTYPE);
			cmd.Parameters.AddWithValue("@inpInquiryStatus",rec.INQUIRYSTATUS);
			cmd.Parameters.AddWithValue("@inpConvertedToJobCode",rec.CONVERTEDTOJOBCODE);
			cmd.Parameters.AddWithValue("@inpRevisionNotes",rec.REVISIONNOTES);
			cmd.Parameters.AddWithValue("@inpBRF_Revision",rec.BRF_REVISION);
			cmd.Parameters.AddWithValue("@inpNumberOfBuildings",rec.NUMBEROFBUILDINGS);
			cmd.Parameters.AddWithValue("@inpProgressStatus",rec.PROGRESSSTATUS);
			cmd.Parameters.AddWithValue("@inpBatchId",rec.BATCHID);
			cmd.Parameters.AddWithValue("@inpIsUnPostedDraft",((rec.ISUNPOSTEDDRAFT== true)?1:0));
			cmd.Parameters.AddWithValue("@inpPostingError",rec.POSTINGERROR);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(INQUIRY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Inquiries Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(INQUIRY rec ,DAL_MGR session)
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
