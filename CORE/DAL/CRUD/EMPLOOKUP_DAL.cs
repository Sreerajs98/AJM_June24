/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:22 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class EMPLOOKUP_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static EMPLOOKUP_DAL _singletonInstance = new EMPLOOKUP_DAL();
        
        private EMPLOOKUP_DAL ()
        {
        }
        
        public static EMPLOOKUP_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(EMPLOOKUP  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO EmpLookups(EmpName,EmpDetails,EmpType,UserId,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate,IsActive)
									 Values (@inpEmpName,@inpEmpDetails,@inpEmpType,@inpUserId,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpEmpName",rec.EMPNAME);
			cmd.Parameters.AddWithValue("@inpEmpDetails",rec.EMPDETAILS);
			cmd.Parameters.AddWithValue("@inpEmpType",rec.EMPTYPE);
			cmd.Parameters.AddWithValue("@inpUserId",rec.USERID);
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
        
        private int Update(EMPLOOKUP  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update EmpLookups
									 Set EmpName= @inpEmpName , EmpDetails= @inpEmpDetails , EmpType= @inpEmpType , UserId= @inpUserId , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpEmpName",rec.EMPNAME);
			cmd.Parameters.AddWithValue("@inpEmpDetails",rec.EMPDETAILS);
			cmd.Parameters.AddWithValue("@inpEmpType",rec.EMPTYPE);
			cmd.Parameters.AddWithValue("@inpUserId",rec.USERID);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(EMPLOOKUP  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from EmpLookups Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(EMPLOOKUP rec ,DAL_MGR session)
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
