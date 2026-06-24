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
    public partial class USER_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static USER_DAL _singletonInstance = new USER_DAL();
        
        private USER_DAL ()
        {
        }
        
        public static USER_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(USER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_Users(NAME,PASSWORD,EMPNO,EMAIL,REMARKS,ISACTIVE)
									 Values (@inpNAME,@inpPASSWORD,@inpEMPNO,@inpEMAIL,@inpREMARKS,@inpISACTIVE)";
			cmd.CommandText += "SELECT @inpID = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpID",SqlDbType.Int);
			cmd.Parameters["@inpID"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpNAME",rec.NAME);
			cmd.Parameters.AddWithValue("@inpPASSWORD",rec.PASSWORD);
			cmd.Parameters.AddWithValue("@inpEMPNO",rec.EMPNO);
            cmd.Parameters.AddWithValue("@inpEMAIL", rec.EMAIL);
            cmd.Parameters.AddWithValue("@inpREMARKS", rec.REMARKS);            
			cmd.Parameters.AddWithValue("@inpISACTIVE",rec.ISACTIVE);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpID"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(USER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_Users
									 Set NAME= @inpNAME , PASSWORD= @inpPASSWORD , EMPNO= @inpEMPNO , EMAIL= @inpEMAIL, REMARKS= @inpREMARKS , ISACTIVE= @inpISACTIVE
									 Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",rec.ID);
			cmd.Parameters.AddWithValue("@inpNAME",rec.NAME);
			cmd.Parameters.AddWithValue("@inpPASSWORD",rec.PASSWORD);
			cmd.Parameters.AddWithValue("@inpEMPNO",rec.EMPNO);
            cmd.Parameters.AddWithValue("@inpEMAIL", rec.EMAIL);
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
			cmd.Parameters.AddWithValue("@inpISACTIVE",rec.ISACTIVE);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(USER  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_Users Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(USER rec ,DAL_MGR session)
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
