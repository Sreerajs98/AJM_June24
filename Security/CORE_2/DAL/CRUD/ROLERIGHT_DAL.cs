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
    public partial class ROLERIGHT_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static ROLERIGHT_DAL _singletonInstance = new ROLERIGHT_DAL();
        
        private ROLERIGHT_DAL ()
        {
        }
        
        public static ROLERIGHT_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(ROLERIGHT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO XXS_ROLERIGHTS(ROLEID,RIGHTID,ASSIGNEDDATE,ISACTIVE,REMARKS)
									 Values (@inpROLEID,@inpRIGHTID,@inpASSIGNEDDATE,@inpISACTIVE,@inpREMARKS)";
			cmd.CommandText += "SELECT @inpID = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpID",SqlDbType.Int);
			cmd.Parameters["@inpID"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpROLEID",rec.ROLEID);
			cmd.Parameters.AddWithValue("@inpRIGHTID",rec.RIGHTID);
			cmd.Parameters.AddWithValue("@inpASSIGNEDDATE",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpID"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(ROLERIGHT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update XXS_ROLERIGHTS
									 Set ROLEID= @inpROLEID , RIGHTID= @inpRIGHTID , ASSIGNEDDATE= @inpASSIGNEDDATE , ISACTIVE= @inpISACTIVE , REMARKS= @inpREMARKS
									 Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",rec.ID);
			cmd.Parameters.AddWithValue("@inpROLEID",rec.ROLEID);
			cmd.Parameters.AddWithValue("@inpRIGHTID",rec.RIGHTID);
			cmd.Parameters.AddWithValue("@inpASSIGNEDDATE",rec.ASSIGNEDDATE);
			cmd.Parameters.AddWithValue("@inpISACTIVE",((rec.ISACTIVE)?"Y":"N"));
			cmd.Parameters.AddWithValue("@inpREMARKS",rec.REMARKS);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(ROLERIGHT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from XXS_ROLERIGHTS Where ID= @inpID;";
			cmd.Parameters.AddWithValue("@inpID",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(ROLERIGHT rec ,DAL_MGR session)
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
