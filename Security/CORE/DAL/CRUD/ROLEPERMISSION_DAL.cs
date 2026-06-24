/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Securities.Entities;
using Securities.UtilityClasses;

namespace Securities.DataAccessLogic
{
    public partial class ROLEPERMISSION_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static ROLEPERMISSION_DAL _singletonInstance = new ROLEPERMISSION_DAL();
        
        private ROLEPERMISSION_DAL ()
        {
        }
        
        public static ROLEPERMISSION_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(ROLEPERMISSION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_RolePermissions(FORMNAME,CONTROLNAME,CONTROLTYPE,ROLEID,REMARKS,CreatedBy,UpdatedBy,CreatedDate,UpdatedDate)
									 Values (@inpFORMNAME,@inpCONTROLNAME,@inpCONTROLTYPE,@inpROLEID,@inpREMARKS,@inpCreatedBy,@inpUpdatedBy,@inpCreatedDate,@inpUpdatedDate)";
			cmd.CommandText += "SELECT @inpID = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpID",SqlDbType.Int);
			cmd.Parameters["@inpID"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpFORMNAME",rec.FORMNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLNAME",rec.CONTROLNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLTYPE",rec.CONTROLTYPE);
			cmd.Parameters.AddWithValue("@inpROLEID",rec.ROLEID);
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpID"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(ROLEPERMISSION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_RolePermissions
									 Set FORMNAME= @inpFORMNAME , CONTROLNAME= @inpCONTROLNAME , CONTROLTYPE= @inpCONTROLTYPE , ROLEID= @inpROLEID , REMARKS= @inpREMARKS , CreatedBy= @inpCreatedBy , UpdatedBy= @inpUpdatedBy , CreatedDate= @inpCreatedDate , UpdatedDate= @inpUpdatedDate
									 Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",rec.ID);
			cmd.Parameters.AddWithValue("@inpFORMNAME",rec.FORMNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLNAME",rec.CONTROLNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLTYPE",rec.CONTROLTYPE);
			cmd.Parameters.AddWithValue("@inpROLEID",rec.ROLEID);
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpCreatedBy",rec.CREATEDBY);
			cmd.Parameters.AddWithValue("@inpUpdatedBy",rec.UPDATEDBY);
			cmd.Parameters.AddWithValue("@inpCreatedDate",rec.CREATEDDATE);
			cmd.Parameters.AddWithValue("@inpUpdatedDate",rec.UPDATEDDATE);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(ROLEPERMISSION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_RolePermissions Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(ROLEPERMISSION rec ,DAL_MGR session)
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
