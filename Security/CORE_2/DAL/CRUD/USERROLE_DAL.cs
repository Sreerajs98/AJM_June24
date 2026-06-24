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
    public partial class USERROLE_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static USERROLE_DAL _singletonInstance = new USERROLE_DAL();
        
        private USERROLE_DAL ()
        {
        }
        
        public static USERROLE_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(USERROLE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_UserRoles(USERID,ROLEID,ASSIGNEDDATE,ISACTIVE,REMARKS)
									 Values (@inpUSERID,@inpROLEID,@inpASSIGNEDDATE,@inpISACTIVE,@inpREMARKS)";
			cmd.CommandText += "SELECT @inpID = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpID",SqlDbType.Int);
			cmd.Parameters["@inpID"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpUSERID",rec.USERID);
			cmd.Parameters.AddWithValue("@inpROLEID",rec.ROLEID);
			cmd.Parameters.AddWithValue("@inpASSIGNEDDATE",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpID"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(USERROLE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_UserRoles
									 Set USERID= @inpUSERID , ROLEID= @inpROLEID , ASSIGNEDDATE= @inpASSIGNEDDATE , ISACTIVE= @inpISACTIVE , REMARKS= @inpREMARKS
									 Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",rec.ID);
			cmd.Parameters.AddWithValue("@inpUSERID",rec.USERID);
			cmd.Parameters.AddWithValue("@inpROLEID",rec.ROLEID);
			cmd.Parameters.AddWithValue("@inpASSIGNEDDATE",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(USERROLE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_UserRoles Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(USERROLE rec ,DAL_MGR session)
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
