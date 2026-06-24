/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:22 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class EMAILGROUPPARTICIPANT_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static EMAILGROUPPARTICIPANT_DAL _singletonInstance = new EMAILGROUPPARTICIPANT_DAL();
        
        private EMAILGROUPPARTICIPANT_DAL ()
        {
        }
        
        public static EMAILGROUPPARTICIPANT_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(EMAILGROUPPARTICIPANT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO EmailGroupParticipants(EmailAddress,DisplayName,DeliveryType,IsActive,EmailGroupId)
									 Values (@inpEmailAddress,@inpDisplayName,@inpDeliveryType,@inpIsActive,@inpEmailGroupId)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpEmailAddress",rec.EMAILADDRESS);
			cmd.Parameters.AddWithValue("@inpDisplayName",rec.DISPLAYNAME);
			cmd.Parameters.AddWithValue("@inpDeliveryType",rec.DELIVERYTYPE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(EMAILGROUPPARTICIPANT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update EmailGroupParticipants
									 Set EmailAddress= @inpEmailAddress , DisplayName= @inpDisplayName , DeliveryType= @inpDeliveryType , IsActive= @inpIsActive , EmailGroupId= @inpEmailGroupId
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpEmailAddress",rec.EMAILADDRESS);
			cmd.Parameters.AddWithValue("@inpDisplayName",rec.DISPLAYNAME);
			cmd.Parameters.AddWithValue("@inpDeliveryType",rec.DELIVERYTYPE);
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
			cmd.Parameters.AddWithValue("@inpEmailGroupId",rec.EMAILGROUPID);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(EMAILGROUPPARTICIPANT  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from EmailGroupParticipants Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(EMAILGROUPPARTICIPANT rec ,DAL_MGR session)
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
