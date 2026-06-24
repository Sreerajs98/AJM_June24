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
    public partial class APPLICATIONUSER_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static APPLICATIONUSER_DAL _singletonInstance = new APPLICATIONUSER_DAL();
        
        private APPLICATIONUSER_DAL ()
        {
        }
        
        public static APPLICATIONUSER_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(APPLICATIONUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_APPLICATIONUSER(ID,APPID,USERID,ASSIGNEDDATE,ISACTIVE,REMARKS)
									 Values (@inpID,@inpAPPID,@inpUSERID,@inpASSIGNEDDATE,@inpISACTIVE,@inpREMARKS)";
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
        
        private int Update(APPLICATIONUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_APPLICATIONUSER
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
       
        private int Delete(APPLICATIONUSER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_APPLICATIONUSER Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(APPLICATIONUSER rec ,DAL_MGR session)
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
