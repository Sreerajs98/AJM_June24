/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:18 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class ACTIVITYCONFIG_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static ACTIVITYCONFIG_DAL _singletonInstance = new ACTIVITYCONFIG_DAL();
        
        private ACTIVITYCONFIG_DAL ()
        {
        }
        
        public static ACTIVITYCONFIG_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(ACTIVITYCONFIG  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO ActivityConfig(ActivityId,ActivityActionId,SourceDesiredStatus,Remarks,SortOrder,SourceType,Department,IsActive)
									 Values (@inpActivityId,@inpActivityActionId,@inpSourceDesiredStatus,@inpRemarks,@inpSortOrder,@inpSourceType,@inpDepartment,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpActivityId",rec.ACTIVITYID);
			cmd.Parameters.AddWithValue("@inpActivityActionId",rec.ACTIVITYACTIONID);
			cmd.Parameters.AddWithValue("@inpSourceDesiredStatus",rec.SOURCEDESIREDSTATUS);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpSortOrder",rec.SORTORDER);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpDepartment",rec.DEPARTMENT);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(ACTIVITYCONFIG  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update ActivityConfig
									 Set ActivityId= @inpActivityId , ActivityActionId= @inpActivityActionId , SourceDesiredStatus= @inpSourceDesiredStatus , Remarks= @inpRemarks , SortOrder= @inpSortOrder , SourceType= @inpSourceType , Department= @inpDepartment , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpActivityId",rec.ACTIVITYID);
			cmd.Parameters.AddWithValue("@inpActivityActionId",rec.ACTIVITYACTIONID);
			cmd.Parameters.AddWithValue("@inpSourceDesiredStatus",rec.SOURCEDESIREDSTATUS);
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpSortOrder",rec.SORTORDER);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpDepartment",rec.DEPARTMENT);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(ACTIVITYCONFIG  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from ActivityConfig Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(ACTIVITYCONFIG rec ,DAL_MGR session)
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
