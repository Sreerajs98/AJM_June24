/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:01 PM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class JOB_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static JOB_DAL _singletonInstance = new JOB_DAL();
        
        private JOB_DAL ()
        {
        }
        
        public static JOB_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(JOB  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Jobs(AreaPrefix,JobPrefix,JobNumber,JobCode,JobRevision,IsJobCodeManual,JobStatus,JobEnteredDate,PMDEngineerId,Remarks,FreightModeId,JobOrderType,IsPayerDifferent,AlternatePayerName,IsDeclarationReceived,PaymentNotes,ProjectName,ProjectType,ProjCurrencyCode,ProjCurrencyRate,ProjectValue,ProjectFunctionalValue,PanaltyApplicable,PanaltyNotes,InspectionRequired,InspectionNotes,SpecialPaintReqd,SpecialPaintNotes,SteelColor,SheetColor,DeliveryWeeks,ContractLapseDate,ProcessingStatus,RevisionStatus,CycleStartDate,CycleEndDate,SumOfPaymentReceived,MTR_Visibility,HOQID,CustomerId,ContPOsignedDate,ContAprDdlnDate,ContAprDdlnWeeks,FabTrigrDdlnDate,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive,ContSignToFIC,ContSignToOFA,ContSignToSIC,DICtoFIC,DIPtoDIC,EngDeadLineDate,FabCompDdlnDate,LDSAsPerPC,PaymentRcvdPercntage,SBOSheetETADt,SBOSheetPRRaisedDt,TriggerDate,BRF_Date,BRF_Rev)
									 Values (@inpAreaPrefix,@inpJobPrefix,@inpJobNumber,@inpJobCode,@inpJobRevision,@inpIsJobCodeManual,@inpJobStatus,@inpJobEnteredDate,@inpPMDEngineerId,@inpRemarks,@inpFreightModeId,@inpJobOrderType,@inpIsPayerDifferent,@inpAlternatePayerName,@inpIsDeclarationReceived,@inpPaymentNotes,@inpProjectName,@inpProjectType,@inpProjCurrencyCode,@inpProjCurrencyRate,@inpProjectValue,@inpProjectFunctionalValue,@inpPanaltyApplicable,@inpPanaltyNotes,@inpInspectionRequired,@inpInspectionNotes,@inpSpecialPaintReqd,@inpSpecialPaintNotes,@inpSteelColor,@inpSheetColor,@inpDeliveryWeeks,@inpContractLapseDate,@inpProcessingStatus,@inpRevisionStatus,@inpCycleStartDate,@inpCycleEndDate,@inpSumOfPaymentReceived,@inpMTR_Visibility,@inpHOQID,@inpCustomerId,@inpContPOsignedDate,@inpContAprDdlnDate,@inpContAprDdlnWeeks,@inpFabTrigrDdlnDate,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive,@inpContSignToFIC,@inpContSignToOFA,@inpContSignToSIC,@inpDICtoFIC,@inpDIPtoDIC,@inpEngDeadLineDate,@inpFabCompDdlnDate,@inpLDSAsPerPC,@inpPaymentRcvdPercntage,@inpSBOSheetETADt,@inpSBOSheetPRRaisedDt,@inpTriggerDate,@inpBRF_Date,@inpBRF_Rev)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpAreaPrefix",rec.AREAPREFIX);
			cmd.Parameters.AddWithValue("@inpJobPrefix",rec.JOBPREFIX);
			cmd.Parameters.AddWithValue("@inpJobNumber",rec.JOBNUMBER);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRevision",rec.JOBREVISION);
			cmd.Parameters.AddWithValue("@inpIsJobCodeManual",((rec.ISJOBCODEMANUAL== true)?1:0));
			cmd.Parameters.AddWithValue("@inpJobStatus",rec.JOBSTATUS);
			cmd.Parameters.AddWithValue("@inpJobEnteredDate",rec.JOBENTEREDDATE);
			cmd.Parameters.AddWithValue("@inpPMDEngineerId",rec.PMDENGINEERID);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpFreightModeId",rec.FREIGHTMODEID);
			cmd.Parameters.AddWithValue("@inpJobOrderType",rec.JOBORDERTYPE);
			cmd.Parameters.AddWithValue("@inpIsPayerDifferent",((rec.ISPAYERDIFFERENT== true)?1:0));
			cmd.Parameters.AddWithValue("@inpAlternatePayerName",rec.ALTERNATEPAYERNAME);
			cmd.Parameters.AddWithValue("@inpIsDeclarationReceived",((rec.ISDECLARATIONRECEIVED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpPaymentNotes",rec.PAYMENTNOTES);
			cmd.Parameters.AddWithValue("@inpProjectName",rec.PROJECTNAME);
			cmd.Parameters.AddWithValue("@inpProjectType",rec.PROJECTTYPE);
			cmd.Parameters.AddWithValue("@inpProjCurrencyCode",rec.PROJCURRENCYCODE);
			cmd.Parameters.AddWithValue("@inpProjCurrencyRate",rec.PROJCURRENCYRATE);
			cmd.Parameters.AddWithValue("@inpProjectValue",rec.PROJECTVALUE);
			cmd.Parameters.AddWithValue("@inpProjectFunctionalValue",rec.PROJECTFUNCTIONALVALUE);
			cmd.Parameters.AddWithValue("@inpPanaltyApplicable",((rec.PANALTYAPPLICABLE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpPanaltyNotes",rec.PANALTYNOTES);
			cmd.Parameters.AddWithValue("@inpInspectionRequired",((rec.INSPECTIONREQUIRED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpInspectionNotes",rec.INSPECTIONNOTES);
			cmd.Parameters.AddWithValue("@inpSpecialPaintReqd",((rec.SPECIALPAINTREQD== true)?1:0));
			cmd.Parameters.AddWithValue("@inpSpecialPaintNotes",rec.SPECIALPAINTNOTES);
			cmd.Parameters.AddWithValue("@inpSteelColor",rec.STEELCOLOR);
			cmd.Parameters.AddWithValue("@inpSheetColor",rec.SHEETCOLOR);
			cmd.Parameters.AddWithValue("@inpDeliveryWeeks",rec.DELIVERYWEEKS);
			cmd.Parameters.AddWithValue("@inpContractLapseDate",rec.CONTRACTLAPSEDATE);
			cmd.Parameters.AddWithValue("@inpProcessingStatus",rec.PROCESSINGSTATUS);
			cmd.Parameters.AddWithValue("@inpRevisionStatus",rec.REVISIONSTATUS);
			cmd.Parameters.AddWithValue("@inpCycleStartDate",rec.CYCLESTARTDATE);
			cmd.Parameters.AddWithValue("@inpCycleEndDate",rec.CYCLEENDDATE);
			cmd.Parameters.AddWithValue("@inpSumOfPaymentReceived",rec.SUMOFPAYMENTRECEIVED);
			cmd.Parameters.AddWithValue("@inpMTR_Visibility",((rec.MTR_VISIBILITY== true)?1:0));
			cmd.Parameters.AddWithValue("@inpHOQID",rec.HOQID);
			cmd.Parameters.AddWithValue("@inpCustomerId",rec.CUSTOMERID);
			cmd.Parameters.AddWithValue("@inpContPOsignedDate",rec.CONTPOSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpContAprDdlnDate",rec.CONTAPRDDLNDATE);
			cmd.Parameters.AddWithValue("@inpContAprDdlnWeeks",rec.CONTAPRDDLNWEEKS);
			cmd.Parameters.AddWithValue("@inpFabTrigrDdlnDate",rec.FABTRIGRDDLNDATE);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpContSignToFIC",rec.CONTSIGNTOFIC);
			cmd.Parameters.AddWithValue("@inpContSignToOFA",rec.CONTSIGNTOOFA);
			cmd.Parameters.AddWithValue("@inpContSignToSIC",rec.CONTSIGNTOSIC);
			cmd.Parameters.AddWithValue("@inpDICtoFIC",rec.DICTOFIC);
			cmd.Parameters.AddWithValue("@inpDIPtoDIC",rec.DIPTODIC);
			cmd.Parameters.AddWithValue("@inpEngDeadLineDate",rec.ENGDEADLINEDATE);
			cmd.Parameters.AddWithValue("@inpFabCompDdlnDate",rec.FABCOMPDDLNDATE);
			cmd.Parameters.AddWithValue("@inpLDSAsPerPC",rec.LDSASPERPC);
			cmd.Parameters.AddWithValue("@inpPaymentRcvdPercntage",rec.PAYMENTRCVDPERCNTAGE);
			cmd.Parameters.AddWithValue("@inpSBOSheetETADt",rec.SBOSHEETETADT);
			cmd.Parameters.AddWithValue("@inpSBOSheetPRRaisedDt",rec.SBOSHEETPRRAISEDDT);
			cmd.Parameters.AddWithValue("@inpTriggerDate",rec.TRIGGERDATE);
			cmd.Parameters.AddWithValue("@inpBRF_Date",rec.BRF_DATE);
			cmd.Parameters.AddWithValue("@inpBRF_Rev",rec.BRF_REV);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(JOB  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Jobs
									 Set AreaPrefix= @inpAreaPrefix , JobPrefix= @inpJobPrefix , JobNumber= @inpJobNumber , JobCode= @inpJobCode , JobRevision= @inpJobRevision , IsJobCodeManual= @inpIsJobCodeManual , JobStatus= @inpJobStatus , JobEnteredDate= @inpJobEnteredDate , PMDEngineerId= @inpPMDEngineerId , Remarks= @inpRemarks , FreightModeId= @inpFreightModeId , JobOrderType= @inpJobOrderType , IsPayerDifferent= @inpIsPayerDifferent , AlternatePayerName= @inpAlternatePayerName , IsDeclarationReceived= @inpIsDeclarationReceived , PaymentNotes= @inpPaymentNotes , ProjectName= @inpProjectName , ProjectType= @inpProjectType , ProjCurrencyCode= @inpProjCurrencyCode , ProjCurrencyRate= @inpProjCurrencyRate , ProjectValue= @inpProjectValue , ProjectFunctionalValue= @inpProjectFunctionalValue , PanaltyApplicable= @inpPanaltyApplicable , PanaltyNotes= @inpPanaltyNotes , InspectionRequired= @inpInspectionRequired , InspectionNotes= @inpInspectionNotes , SpecialPaintReqd= @inpSpecialPaintReqd , SpecialPaintNotes= @inpSpecialPaintNotes , SteelColor= @inpSteelColor , SheetColor= @inpSheetColor , DeliveryWeeks= @inpDeliveryWeeks , ContractLapseDate= @inpContractLapseDate , ProcessingStatus= @inpProcessingStatus , RevisionStatus= @inpRevisionStatus , CycleStartDate= @inpCycleStartDate , CycleEndDate= @inpCycleEndDate , SumOfPaymentReceived= @inpSumOfPaymentReceived , MTR_Visibility= @inpMTR_Visibility , HOQID= @inpHOQID , CustomerId= @inpCustomerId , ContPOsignedDate= @inpContPOsignedDate , ContAprDdlnDate= @inpContAprDdlnDate , ContAprDdlnWeeks= @inpContAprDdlnWeeks , FabTrigrDdlnDate= @inpFabTrigrDdlnDate , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive , ContSignToFIC= @inpContSignToFIC , ContSignToOFA= @inpContSignToOFA , ContSignToSIC= @inpContSignToSIC , DICtoFIC= @inpDICtoFIC , DIPtoDIC= @inpDIPtoDIC , EngDeadLineDate= @inpEngDeadLineDate , FabCompDdlnDate= @inpFabCompDdlnDate , LDSAsPerPC= @inpLDSAsPerPC , PaymentRcvdPercntage= @inpPaymentRcvdPercntage , SBOSheetETADt= @inpSBOSheetETADt , SBOSheetPRRaisedDt= @inpSBOSheetPRRaisedDt , TriggerDate= @inpTriggerDate , BRF_Date= @inpBRF_Date , BRF_Rev= @inpBRF_Rev
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpAreaPrefix",rec.AREAPREFIX);
			cmd.Parameters.AddWithValue("@inpJobPrefix",rec.JOBPREFIX);
			cmd.Parameters.AddWithValue("@inpJobNumber",rec.JOBNUMBER);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRevision",rec.JOBREVISION);
			cmd.Parameters.AddWithValue("@inpIsJobCodeManual",((rec.ISJOBCODEMANUAL== true)?1:0));
			cmd.Parameters.AddWithValue("@inpJobStatus",rec.JOBSTATUS);
			cmd.Parameters.AddWithValue("@inpJobEnteredDate",rec.JOBENTEREDDATE);
			cmd.Parameters.AddWithValue("@inpPMDEngineerId",rec.PMDENGINEERID);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpFreightModeId",rec.FREIGHTMODEID);
			cmd.Parameters.AddWithValue("@inpJobOrderType",rec.JOBORDERTYPE);
			cmd.Parameters.AddWithValue("@inpIsPayerDifferent",((rec.ISPAYERDIFFERENT== true)?1:0));
			cmd.Parameters.AddWithValue("@inpAlternatePayerName",rec.ALTERNATEPAYERNAME);
			cmd.Parameters.AddWithValue("@inpIsDeclarationReceived",((rec.ISDECLARATIONRECEIVED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpPaymentNotes",rec.PAYMENTNOTES);
			cmd.Parameters.AddWithValue("@inpProjectName",rec.PROJECTNAME);
			cmd.Parameters.AddWithValue("@inpProjectType",rec.PROJECTTYPE);
			cmd.Parameters.AddWithValue("@inpProjCurrencyCode",rec.PROJCURRENCYCODE);
			cmd.Parameters.AddWithValue("@inpProjCurrencyRate",rec.PROJCURRENCYRATE);
			cmd.Parameters.AddWithValue("@inpProjectValue",rec.PROJECTVALUE);
			cmd.Parameters.AddWithValue("@inpProjectFunctionalValue",rec.PROJECTFUNCTIONALVALUE);
			cmd.Parameters.AddWithValue("@inpPanaltyApplicable",((rec.PANALTYAPPLICABLE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpPanaltyNotes",rec.PANALTYNOTES);
			cmd.Parameters.AddWithValue("@inpInspectionRequired",((rec.INSPECTIONREQUIRED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpInspectionNotes",rec.INSPECTIONNOTES);
			cmd.Parameters.AddWithValue("@inpSpecialPaintReqd",((rec.SPECIALPAINTREQD== true)?1:0));
			cmd.Parameters.AddWithValue("@inpSpecialPaintNotes",rec.SPECIALPAINTNOTES);
			cmd.Parameters.AddWithValue("@inpSteelColor",rec.STEELCOLOR);
			cmd.Parameters.AddWithValue("@inpSheetColor",rec.SHEETCOLOR);
			cmd.Parameters.AddWithValue("@inpDeliveryWeeks",rec.DELIVERYWEEKS);
			cmd.Parameters.AddWithValue("@inpContractLapseDate",rec.CONTRACTLAPSEDATE);
			cmd.Parameters.AddWithValue("@inpProcessingStatus",rec.PROCESSINGSTATUS);
			cmd.Parameters.AddWithValue("@inpRevisionStatus",rec.REVISIONSTATUS);
			cmd.Parameters.AddWithValue("@inpCycleStartDate",rec.CYCLESTARTDATE);
			cmd.Parameters.AddWithValue("@inpCycleEndDate",rec.CYCLEENDDATE);
			cmd.Parameters.AddWithValue("@inpSumOfPaymentReceived",rec.SUMOFPAYMENTRECEIVED);
			cmd.Parameters.AddWithValue("@inpMTR_Visibility",((rec.MTR_VISIBILITY== true)?1:0));
			cmd.Parameters.AddWithValue("@inpHOQID",rec.HOQID);
			cmd.Parameters.AddWithValue("@inpCustomerId",rec.CUSTOMERID);
			cmd.Parameters.AddWithValue("@inpContPOsignedDate",rec.CONTPOSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpContAprDdlnDate",rec.CONTAPRDDLNDATE);
			cmd.Parameters.AddWithValue("@inpContAprDdlnWeeks",rec.CONTAPRDDLNWEEKS);
			cmd.Parameters.AddWithValue("@inpFabTrigrDdlnDate",rec.FABTRIGRDDLNDATE);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpContSignToFIC",rec.CONTSIGNTOFIC);
			cmd.Parameters.AddWithValue("@inpContSignToOFA",rec.CONTSIGNTOOFA);
			cmd.Parameters.AddWithValue("@inpContSignToSIC",rec.CONTSIGNTOSIC);
			cmd.Parameters.AddWithValue("@inpDICtoFIC",rec.DICTOFIC);
			cmd.Parameters.AddWithValue("@inpDIPtoDIC",rec.DIPTODIC);
			cmd.Parameters.AddWithValue("@inpEngDeadLineDate",rec.ENGDEADLINEDATE);
			cmd.Parameters.AddWithValue("@inpFabCompDdlnDate",rec.FABCOMPDDLNDATE);
			cmd.Parameters.AddWithValue("@inpLDSAsPerPC",rec.LDSASPERPC);
			cmd.Parameters.AddWithValue("@inpPaymentRcvdPercntage",rec.PAYMENTRCVDPERCNTAGE);
			cmd.Parameters.AddWithValue("@inpSBOSheetETADt",rec.SBOSHEETETADT);
			cmd.Parameters.AddWithValue("@inpSBOSheetPRRaisedDt",rec.SBOSHEETPRRAISEDDT);
			cmd.Parameters.AddWithValue("@inpTriggerDate",rec.TRIGGERDATE);
			cmd.Parameters.AddWithValue("@inpBRF_Date",rec.BRF_DATE);
			cmd.Parameters.AddWithValue("@inpBRF_Rev",rec.BRF_REV);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(JOB  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Jobs Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(JOB rec ,DAL_MGR session)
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
