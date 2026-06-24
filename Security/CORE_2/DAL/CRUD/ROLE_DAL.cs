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
    public partial class ROLE_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static ROLE_DAL _singletonInstance = new ROLE_DAL();
        
        private ROLE_DAL ()
        {
        }
        
        public static ROLE_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(ROLE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_Roles(NAME,DESCRIPTION,ISACTIVE,APPID)
									 Values (@inpNAME,@inpDESCRIPTION,@inpISACTIVE,@inpAPPID)";
			cmd.CommandText += "SELECT @inpID = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpID",SqlDbType.Int);
			cmd.Parameters["@inpID"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpNAME",rec.NAME);
			cmd.Parameters.AddWithValue("@inpDESCRIPTION",rec.DESCRIPTION);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpAPPID",rec.APPID);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpID"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(ROLE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_Roles
									 Set NAME= @inpNAME , DESCRIPTION= @inpDESCRIPTION , ISACTIVE= @inpISACTIVE , APPID= @inpAPPID
									 Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",rec.ID);
			cmd.Parameters.AddWithValue("@inpNAME",rec.NAME);
			cmd.Parameters.AddWithValue("@inpDESCRIPTION",rec.DESCRIPTION);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpAPPID",rec.APPID);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(ROLE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_Roles Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(ROLE rec ,DAL_MGR session)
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
