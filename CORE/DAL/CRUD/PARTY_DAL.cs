/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 12/29/2025 4:27:40 PM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class PARTY_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static PARTY_DAL _singletonInstance = new PARTY_DAL();
        
        private PARTY_DAL ()
        {
        }
        
        public static PARTY_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(PARTY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Parties(Name,OraCustId,TRN_Number,EmailAddress,WebSite,ContactNo,IsCustomer,IsSupplier,IsSubContractor,IsActive)
									 Values (@inpName,@inpOraCustId,@inpTRN_Number,@inpEmailAddress,@inpWebSite,@inpContactNo,@inpIsCustomer,@inpIsSupplier,@inpIsSubContractor,@inpIsActive)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpName",rec.NAME);
			cmd.Parameters.AddWithValue("@inpOraCustId",rec.ORACUSTID);
			cmd.Parameters.AddWithValue("@inpTRN_Number",rec.TRN_NUMBER);
			cmd.Parameters.AddWithValue("@inpEmailAddress",rec.EMAILADDRESS);
			cmd.Parameters.AddWithValue("@inpWebSite",rec.WEBSITE);
			cmd.Parameters.AddWithValue("@inpContactNo",rec.CONTACTNO);
			cmd.Parameters.AddWithValue("@inpIsCustomer",((rec.ISCUSTOMER== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsSupplier",((rec.ISSUPPLIER== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsSubContractor",((rec.ISSUBCONTRACTOR== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(PARTY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Parties
									 Set Name= @inpName , OraCustId= @inpOraCustId , TRN_Number= @inpTRN_Number , EmailAddress= @inpEmailAddress , WebSite= @inpWebSite , ContactNo= @inpContactNo , IsCustomer= @inpIsCustomer , IsSupplier= @inpIsSupplier , IsSubContractor= @inpIsSubContractor , IsActive= @inpIsActive
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpName",rec.NAME);
			cmd.Parameters.AddWithValue("@inpOraCustId",rec.ORACUSTID);
			cmd.Parameters.AddWithValue("@inpTRN_Number",rec.TRN_NUMBER);
			cmd.Parameters.AddWithValue("@inpEmailAddress",rec.EMAILADDRESS);
			cmd.Parameters.AddWithValue("@inpWebSite",rec.WEBSITE);
			cmd.Parameters.AddWithValue("@inpContactNo",rec.CONTACTNO);
			cmd.Parameters.AddWithValue("@inpIsCustomer",((rec.ISCUSTOMER== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsSupplier",((rec.ISSUPPLIER== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsSubContractor",((rec.ISSUBCONTRACTOR== true)?1:0));
			cmd.Parameters.AddWithValue("@inpIsActive",((rec.ISACTIVE== true)?1:0));
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(PARTY  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Parties Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(PARTY rec ,DAL_MGR session)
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
