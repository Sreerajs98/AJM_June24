/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using System.Data;
using System.Data.SqlClient;
using Securities.Entities;
using Securities.UtilityClasses;

namespace Securities.DataAccessLogic
{
    public partial class APPUSER_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static APPUSER_DAL _singletonInstance = new APPUSER_DAL();
        
        private APPUSER_DAL ()
        {
        }
        
        public static APPUSER_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(APPUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_AppUsers(APPID,USERID,ASSIGNEDDATE,ISACTIVE,REMARKS)
									 Values (@inpAPPID,@inpUSERID,@inpASSIGNEDDATE,@inpISACTIVE,@inpREMARKS)";
			cmd.CommandText += "SELECT @inpID = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpID",SqlDbType.Int);
			cmd.Parameters["@inpID"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpAPPID",rec.APPID);
			cmd.Parameters.AddWithValue("@inpUSERID",rec.USERID);
			cmd.Parameters.AddWithValue("@inpASSIGNEDDATE",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpID"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(APPUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_AppUsers
									 Set APPID= @inpAPPID , USERID= @inpUSERID , ASSIGNEDDATE= @inpASSIGNEDDATE , ISACTIVE= @inpISACTIVE , REMARKS= @inpREMARKS
									 Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",rec.ID);
			cmd.Parameters.AddWithValue("@inpAPPID",rec.APPID);
			cmd.Parameters.AddWithValue("@inpUSERID",rec.USERID);
			cmd.Parameters.AddWithValue("@inpASSIGNEDDATE",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(APPUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_AppUsers Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(APPUSER rec ,DAL_MGR session)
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
