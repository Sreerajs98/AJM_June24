/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:19 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class ADDRESS_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static ADDRESS_DAL _singletonInstance = new ADDRESS_DAL();
        
        private ADDRESS_DAL ()
        {
        }
        
        public static ADDRESS_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(ADDRESS  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Addresses(OfficeTitle,FlatNumber,Street,Emirate,State,Country,ContactNo,ContactPerson,AddressType,PartyId)
									 Values (@inpOfficeTitle,@inpFlatNumber,@inpStreet,@inpEmirate,@inpState,@inpCountry,@inpContactNo,@inpContactPerson,@inpAddressType,@inpPartyId)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpOfficeTitle",rec.OFFICETITLE);
			cmd.Parameters.AddWithValue("@inpFlatNumber",rec.FLATNUMBER);
			cmd.Parameters.AddWithValue("@inpStreet",rec.STREET);
			cmd.Parameters.AddWithValue("@inpEmirate",rec.EMIRATE);
			cmd.Parameters.AddWithValue("@inpState",rec.STATE);
			cmd.Parameters.AddWithValue("@inpCountry",rec.COUNTRY);
			cmd.Parameters.AddWithValue("@inpContactNo",rec.CONTACTNO);
			cmd.Parameters.AddWithValue("@inpContactPerson",rec.CONTACTPERSON);
			cmd.Parameters.AddWithValue("@inpAddressType",rec.ADDRESSTYPE);
			cmd.Parameters.AddWithValue("@inpPartyId",rec.PARTYID);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(ADDRESS  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update Addresses
									 Set OfficeTitle= @inpOfficeTitle , FlatNumber= @inpFlatNumber , Street= @inpStreet , Emirate= @inpEmirate , State= @inpState , Country= @inpCountry , ContactNo= @inpContactNo , ContactPerson= @inpContactPerson , AddressType= @inpAddressType , PartyId= @inpPartyId
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpOfficeTitle",rec.OFFICETITLE);
			cmd.Parameters.AddWithValue("@inpFlatNumber",rec.FLATNUMBER);
			cmd.Parameters.AddWithValue("@inpStreet",rec.STREET);
			cmd.Parameters.AddWithValue("@inpEmirate",rec.EMIRATE);
			cmd.Parameters.AddWithValue("@inpState",rec.STATE);
			cmd.Parameters.AddWithValue("@inpCountry",rec.COUNTRY);
			cmd.Parameters.AddWithValue("@inpContactNo",rec.CONTACTNO);
			cmd.Parameters.AddWithValue("@inpContactPerson",rec.CONTACTPERSON);
			cmd.Parameters.AddWithValue("@inpAddressType",rec.ADDRESSTYPE);
			cmd.Parameters.AddWithValue("@inpPartyId",rec.PARTYID);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(ADDRESS  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from Addresses Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(ADDRESS rec ,DAL_MGR session)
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
