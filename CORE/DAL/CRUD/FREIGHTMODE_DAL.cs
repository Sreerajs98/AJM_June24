/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:23 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class FREIGHTMODE_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static FREIGHTMODE_DAL _singletonInstance = new FREIGHTMODE_DAL();
        
        private FREIGHTMODE_DAL ()
        {
        }
        
        public static FREIGHTMODE_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(FREIGHTMODE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO FreightMode(Name,Code,Notes,IsActive)
									 Values (@inpName,@inpCode,@inpNotes,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpName",rec.NAME);
			cmd.Parameters.AddWithValue("@inpCode",rec.CODE);
			cmd.Parameters.AddWithValue("@inpNotes",rec.NOTES);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(FREIGHTMODE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update FreightMode
									 Set Name= @inpName , Code= @inpCode , Notes= @inpNotes , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpName",rec.NAME);
			cmd.Parameters.AddWithValue("@inpCode",rec.CODE);
			cmd.Parameters.AddWithValue("@inpNotes",rec.NOTES);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(FREIGHTMODE  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from FreightMode Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(FREIGHTMODE rec ,DAL_MGR session)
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
