/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:21 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class BUILDING_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static BUILDING_DAL _singletonInstance = new BUILDING_DAL();
        
        private BUILDING_DAL ()
        {
        }
        
        public static BUILDING_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(BUILDING  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Buildings(JobCode,JobRev,BuildingNumber,BuildingCode,BuildingDetails,SiteInfo,Quantity,BuildingRevision,EstimatedWeight,BOMWeight,ShippedWeight,BuildingStatus,IsOutSourced,ProcessingStatus,RevisionStatus,IdenticalToBdgId,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpJobCode,@inpJobRev,@inpBuildingNumber,@inpBuildingCode,@inpBuildingDetails,@inpSiteInfo,@inpQuantity,@inpBuildingRevision,@inpEstimatedWeight,@inpBOMWeight,@inpShippedWeight,@inpBuildingStatus,@inpIsOutSourced,@inpProcessingStatus,@inpRevisionStatus,@inpIdenticalToBdgId,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRev",rec.JOBREV);
			cmd.Parameters.AddWithValue("@inpBuildingNumber",rec.BUILDINGNUMBER);
			cmd.Parameters.AddWithValue("@inpBuildingCode",rec.BUILDINGCODE);
			cmd.Parameters.AddWithValue("@inpBuildingDetails",rec.BUILDINGDETAILS);
			cmd.Parameters.AddWithValue("@inpSiteInfo",rec.SITEINFO);
			cmd.Parameters.AddWithValue("@inpQuantity",rec.QUANTITY);
			cmd.Parameters.AddWithValue("@inpBuildingRevision",rec.BUILDINGREVISION);
			cmd.Parameters.AddWithValue("@inpEstimatedWeight",rec.ESTIMATEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpBOMWeight",rec.BOMWEIGHT);
			cmd.Parameters.AddWithValue("@inpShippedWeight",rec.SHIPPEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpBuildingStatus",rec.BUILDINGSTATUS);
			cmd.Parameters.AddWithValue("@inpIsOutSourced",((rec.ISOUTSOURCED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpProcessingStatus",rec.PROCESSINGSTATUS);
			cmd.Parameters.AddWithValue("@inpRevisionStatus",rec.REVISIONSTATUS);
			cmd.Parameters.AddWithValue("@inpIdenticalToBdgId",rec.IDENTICALTOBDGID);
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
        
        private int Update(BUILDING  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Buildings
									 Set JobCode= @inpJobCode , JobRev= @inpJobRev , BuildingNumber= @inpBuildingNumber , BuildingCode= @inpBuildingCode , BuildingDetails= @inpBuildingDetails , SiteInfo= @inpSiteInfo , Quantity= @inpQuantity , BuildingRevision= @inpBuildingRevision , EstimatedWeight= @inpEstimatedWeight , BOMWeight= @inpBOMWeight , ShippedWeight= @inpShippedWeight , BuildingStatus= @inpBuildingStatus , IsOutSourced= @inpIsOutSourced , ProcessingStatus= @inpProcessingStatus , RevisionStatus= @inpRevisionStatus , IdenticalToBdgId= @inpIdenticalToBdgId , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpJobCode",rec.JOBCODE);
			cmd.Parameters.AddWithValue("@inpJobRev",rec.JOBREV);
			cmd.Parameters.AddWithValue("@inpBuildingNumber",rec.BUILDINGNUMBER);
			cmd.Parameters.AddWithValue("@inpBuildingCode",rec.BUILDINGCODE);
			cmd.Parameters.AddWithValue("@inpBuildingDetails",rec.BUILDINGDETAILS);
			cmd.Parameters.AddWithValue("@inpSiteInfo",rec.SITEINFO);
			cmd.Parameters.AddWithValue("@inpQuantity",rec.QUANTITY);
			cmd.Parameters.AddWithValue("@inpBuildingRevision",rec.BUILDINGREVISION);
			cmd.Parameters.AddWithValue("@inpEstimatedWeight",rec.ESTIMATEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpBOMWeight",rec.BOMWEIGHT);
			cmd.Parameters.AddWithValue("@inpShippedWeight",rec.SHIPPEDWEIGHT);
			cmd.Parameters.AddWithValue("@inpBuildingStatus",rec.BUILDINGSTATUS);
			cmd.Parameters.AddWithValue("@inpIsOutSourced",((rec.ISOUTSOURCED== true)?1:0));
			cmd.Parameters.AddWithValue("@inpProcessingStatus",rec.PROCESSINGSTATUS);
			cmd.Parameters.AddWithValue("@inpRevisionStatus",rec.REVISIONSTATUS);
			cmd.Parameters.AddWithValue("@inpIdenticalToBdgId",rec.IDENTICALTOBDGID);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(BUILDING  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Buildings Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(BUILDING rec ,DAL_MGR session)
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
