/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:31 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class STATUSCONFIG_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static STATUSCONFIG_DAL _singletonInstance = new STATUSCONFIG_DAL();
        
        private STATUSCONFIG_DAL ()
        {
        }
        
        public static STATUSCONFIG_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(STATUSCONFIG  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO StatusConfig(StatusCode,StatusDesc,Department,SourceType,WorkflowId,EmailGroupId,UserSelectable,IsActive)
									 Values (@inpStatusCode,@inpStatusDesc,@inpDepartment,@inpSourceType,@inpWorkflowId,@inpEmailGroupId,@inpUserSelectable,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpStatusCode",rec.STATUSCODE);
			cmd.Parameters.AddWithValue("@inpStatusDesc",rec.STATUSDESC);
			cmd.Parameters.AddWithValue("@inpDepartment",rec.DEPARTMENT);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpUserSelectable",((rec.USERSELECTABLE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(STATUSCONFIG  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update StatusConfig
									 Set StatusCode= @inpStatusCode , StatusDesc= @inpStatusDesc , Department= @inpDepartment , SourceType= @inpSourceType , WorkflowId= @inpWorkflowId , EmailGroupId= @inpEmailGroupId , UserSelectable= @inpUserSelectable , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpStatusCode",rec.STATUSCODE);
			cmd.Parameters.AddWithValue("@inpStatusDesc",rec.STATUSDESC);
			cmd.Parameters.AddWithValue("@inpDepartment",rec.DEPARTMENT);
			cmd.Parameters.AddWithValue("@inpSourceType",rec.SOURCETYPE);
			cmd.Parameters.AddWithValue("@inpWorkflowId",rec.WORKFLOWID);
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
			cmd.Parameters.AddWithValue("@inpUserSelectable",((rec.USERSELECTABLE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(STATUSCONFIG  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from StatusConfig Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(STATUSCONFIG rec ,DAL_MGR session)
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
