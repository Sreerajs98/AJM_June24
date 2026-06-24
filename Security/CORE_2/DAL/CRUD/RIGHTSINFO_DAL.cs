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
    public partial class RIGHTSINFO_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static RIGHTSINFO_DAL _singletonInstance = new RIGHTSINFO_DAL();
        
        private RIGHTSINFO_DAL ()
        {
        }
        
        public static RIGHTSINFO_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(RIGHTSINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_RIGHTSINFO(FORMNAME,CONTROLNAME,CONTROLTYPE,APPID,REMARKS)
									 Values (@inpFORMNAME,@inpCONTROLNAME,@inpCONTROLTYPE,@inpAPPID,@inpREMARKS)";
			cmd.CommandText += "SELECT @inpID = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpID",SqlDbType.Int);
			cmd.Parameters["@inpID"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpFORMNAME",rec.FORMNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLNAME",rec.CONTROLNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLTYPE",rec.CONTROLTYPE);
			cmd.Parameters.AddWithValue("@inpAPPID",rec.APPID);
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpID"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(RIGHTSINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_RIGHTSINFO
									 Set FORMNAME= @inpFORMNAME , CONTROLNAME= @inpCONTROLNAME , CONTROLTYPE= @inpCONTROLTYPE , APPID= @inpAPPID , REMARKS= @inpREMARKS
									 Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",rec.ID);
			cmd.Parameters.AddWithValue("@inpFORMNAME",rec.FORMNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLNAME",rec.CONTROLNAME);
			cmd.Parameters.AddWithValue("@inpCONTROLTYPE",rec.CONTROLTYPE);
			cmd.Parameters.AddWithValue("@inpAPPID",rec.APPID);
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(RIGHTSINFO  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_RIGHTSINFO Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(RIGHTSINFO rec ,DAL_MGR session)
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
