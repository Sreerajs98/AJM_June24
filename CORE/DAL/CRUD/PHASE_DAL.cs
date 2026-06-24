/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 5/15/2026 10:02:23 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class PHASE_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PHASE_DAL _singletonInstance = new PHASE_DAL();
        
        private PHASE_DAL ()
        {
        }
        
        public static PHASE_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PHASE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Phases(BuildingCode,BuildingRev,PhaseCode,PhaseNumber,PhaseTypeId,PhaseDetails,PhaseRevision,PhaseStatus,PhaseStatusChange,FinanceStatus,FinanceStatusChange,EstimatedWeight,BOMWeight,ShippedWeight,SubContractorId,SubContractValue,SubcontCurrency,SubcontCurrencyRate,SubcontNotes,IsOutSourced,Notes,ProcessingStatus,RevisionStatus,PhaseDescription,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive,InitialEstWeight,MfgUnitId)
									 Values (@inpBuildingCode,@inpBuildingRev,@inpPhaseCode,@inpPhaseNumber,@inpPhaseTypeId,@inpPhaseDetails,@inpPhaseRevision,@inpPhaseStatus,@inpPhaseStatusChange,@inpFinanceStatus,@inpFinanceStatusChange,@inpEstimatedWeight,@inpBOMWeight,@inpShippedWeight,@inpSubContractorId,@inpSubContractValue,@inpSubcontCurrency,@inpSubcontCurrencyRate,@inpSubcontNotes,@inpIsOutSourced,@inpNotes,@inpProcessingStatus,@inpRevisionStatus,@inpPhaseDescription,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive,@inpInitialEstWeight,@inpMfgUnitId)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpBuildingCode",rec.BUILDINGCODE);
			cmd.Parameters.AddWithValue("@inpBuildingRev",rec.BUILDINGREV);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseNumber",rec.PHASENUMBER);
			cmd.Parameters.AddWithValue("@inpPhaseTypeId",rec.PHASETYPEID);
			cmd.Parameters.AddWithValue("@inpPhaseDetails",rec.PHASEDETAILS);
			cmd.Parameters.AddWithValue("@inpPhaseRevision",rec.PHASEREVISION);
			cmd.Parameters.AddWithValue("@inpPhaseStatus",rec.PHASESTATUS);
			cmd.Parameters.AddWithValue("@inpPhaseStatusChange",rec.PHASESTATUSCHANGE);
			cmd.Parameters.AddWithValue("@inpFinanceStatus",rec.FINANCESTATUS);
			cmd.Parameters.AddWithValue("@inpFinanceStatusChange",rec.FINANCESTATUSCHANGE);
			cmd.Parameters.AddWithValue("@inpEstimatedWeight",rec.ESTIMATEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpBOMWeight",rec.BOMWEIGHT);
			cmd.Parameters.AddWithValue("@inpShippedWeight",rec.SHIPPEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpSubContractorId",rec.SUBCONTRACTORID);
			cmd.Parameters.AddWithValue("@inpSubContractValue",rec.SUBCONTRACTVALUE);
			cmd.Parameters.AddWithValue("@inpSubcontCurrency",rec.SUBCONTCURRENCY);
			cmd.Parameters.AddWithValue("@inpSubcontCurrencyRate",rec.SUBCONTCURRENCYRATE);
			cmd.Parameters.AddWithValue("@inpSubcontNotes",rec.SUBCONTNOTES);
			cmd.Parameters.AddWithValue("@inpIsOutSourced",((rec.ISOUTSOURCED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpNotes",rec.NOTES);
			cmd.Parameters.AddWithValue("@inpProcessingStatus",rec.PROCESSINGSTATUS);
			cmd.Parameters.AddWithValue("@inpRevisionStatus",rec.REVISIONSTATUS);
			cmd.Parameters.AddWithValue("@inpPhaseDescription",rec.PHASEDESCRIPTION);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpInitialEstWeight",rec.INITIALESTWEIGHT);
			cmd.Parameters.AddWithValue("@inpMfgUnitId",rec.MFGUNITID);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(PHASE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Phases
									 Set BuildingCode= @inpBuildingCode , BuildingRev= @inpBuildingRev , PhaseCode= @inpPhaseCode , PhaseNumber= @inpPhaseNumber , PhaseTypeId= @inpPhaseTypeId , PhaseDetails= @inpPhaseDetails , PhaseRevision= @inpPhaseRevision , PhaseStatus= @inpPhaseStatus , PhaseStatusChange= @inpPhaseStatusChange , FinanceStatus= @inpFinanceStatus , FinanceStatusChange= @inpFinanceStatusChange , EstimatedWeight= @inpEstimatedWeight , BOMWeight= @inpBOMWeight , ShippedWeight= @inpShippedWeight , SubContractorId= @inpSubContractorId , SubContractValue= @inpSubContractValue , SubcontCurrency= @inpSubcontCurrency , SubcontCurrencyRate= @inpSubcontCurrencyRate , SubcontNotes= @inpSubcontNotes , IsOutSourced= @inpIsOutSourced , Notes= @inpNotes , ProcessingStatus= @inpProcessingStatus , RevisionStatus= @inpRevisionStatus , PhaseDescription= @inpPhaseDescription , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive , InitialEstWeight= @inpInitialEstWeight , MfgUnitId= @inpMfgUnitId
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpBuildingCode",rec.BUILDINGCODE);
			cmd.Parameters.AddWithValue("@inpBuildingRev",rec.BUILDINGREV);
			cmd.Parameters.AddWithValue("@inpPhaseCode",rec.PHASECODE);
			cmd.Parameters.AddWithValue("@inpPhaseNumber",rec.PHASENUMBER);
			cmd.Parameters.AddWithValue("@inpPhaseTypeId",rec.PHASETYPEID);
			cmd.Parameters.AddWithValue("@inpPhaseDetails",rec.PHASEDETAILS);
			cmd.Parameters.AddWithValue("@inpPhaseRevision",rec.PHASEREVISION);
			cmd.Parameters.AddWithValue("@inpPhaseStatus",rec.PHASESTATUS);
			cmd.Parameters.AddWithValue("@inpPhaseStatusChange",rec.PHASESTATUSCHANGE);
			cmd.Parameters.AddWithValue("@inpFinanceStatus",rec.FINANCESTATUS);
			cmd.Parameters.AddWithValue("@inpFinanceStatusChange",rec.FINANCESTATUSCHANGE);
			cmd.Parameters.AddWithValue("@inpEstimatedWeight",rec.ESTIMATEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpBOMWeight",rec.BOMWEIGHT);
			cmd.Parameters.AddWithValue("@inpShippedWeight",rec.SHIPPEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpSubContractorId",rec.SUBCONTRACTORID);
			cmd.Parameters.AddWithValue("@inpSubContractValue",rec.SUBCONTRACTVALUE);
			cmd.Parameters.AddWithValue("@inpSubcontCurrency",rec.SUBCONTCURRENCY);
			cmd.Parameters.AddWithValue("@inpSubcontCurrencyRate",rec.SUBCONTCURRENCYRATE);
			cmd.Parameters.AddWithValue("@inpSubcontNotes",rec.SUBCONTNOTES);
			cmd.Parameters.AddWithValue("@inpIsOutSourced",((rec.ISOUTSOURCED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpNotes",rec.NOTES);
			cmd.Parameters.AddWithValue("@inpProcessingStatus",rec.PROCESSINGSTATUS);
			cmd.Parameters.AddWithValue("@inpRevisionStatus",rec.REVISIONSTATUS);
			cmd.Parameters.AddWithValue("@inpPhaseDescription",rec.PHASEDESCRIPTION);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpInitialEstWeight",rec.INITIALESTWEIGHT);
			cmd.Parameters.AddWithValue("@inpMfgUnitId",rec.MFGUNITID);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PHASE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Phases Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PHASE rec ,DAL_MGR session)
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
