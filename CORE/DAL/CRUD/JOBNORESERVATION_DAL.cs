/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:24 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class JOBNORESERVATION_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static JOBNORESERVATION_DAL _singletonInstance = new JOBNORESERVATION_DAL();
        
        private JOBNORESERVATION_DAL ()
        {
        }
        
        public static JOBNORESERVATION_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(JOBNORESERVATION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO JobNoReservation(PrefixChar,JobNumber,ReservedBy,ReservationDate,ConvertedToJobBy,ConversionDate,IsConvertedToJob,Remarks)
									 Values (@inpPrefixChar,@inpJobNumber,@inpReservedBy,@inpReservationDate,@inpConvertedToJobBy,@inpConversionDate,@inpIsConvertedToJob,@inpRemarks)";
			cmd.CommandText += "SELECT @inpId = SCOPE_IDENTITY();";
			cmd.Parameters.Add("@inpId",SqlDbType.Int);
			cmd.Parameters["@inpId"].Direction = ParameterDirection.Output;
			cmd.Parameters.AddWithValue("@inpPrefixChar",rec.PREFIXCHAR);
			cmd.Parameters.AddWithValue("@inpJobNumber",rec.JOBNUMBER);
			cmd.Parameters.AddWithValue("@inpReservedBy",rec.RESERVEDBY);
			cmd.Parameters.AddWithValue("@inpReservationDate",rec.RESERVATIONDATE);
			cmd.Parameters.AddWithValue("@inpConvertedToJobBy",rec.CONVERTEDTOJOBBY);
			cmd.Parameters.AddWithValue("@inpConversionDate",rec.CONVERSIONDATE);
			cmd.Parameters.AddWithValue("@inpIsConvertedToJob",((rec.ISCONVERTEDTOJOB== true)?1:0));
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
			rec.ID = int.Parse(cmd.Parameters["@inpId"].Value.ToString());
            return RowsAffected;
        }
        
        private int Update(JOBNORESERVATION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update JobNoReservation
									 Set PrefixChar= @inpPrefixChar , JobNumber= @inpJobNumber , ReservedBy= @inpReservedBy , ReservationDate= @inpReservationDate , ConvertedToJobBy= @inpConvertedToJobBy , ConversionDate= @inpConversionDate , IsConvertedToJob= @inpIsConvertedToJob , Remarks= @inpRemarks
									 Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",rec.ID);
			cmd.Parameters.AddWithValue("@inpPrefixChar",rec.PREFIXCHAR);
			cmd.Parameters.AddWithValue("@inpJobNumber",rec.JOBNUMBER);
			cmd.Parameters.AddWithValue("@inpReservedBy",rec.RESERVEDBY);
			cmd.Parameters.AddWithValue("@inpReservationDate",rec.RESERVATIONDATE);
			cmd.Parameters.AddWithValue("@inpConvertedToJobBy",rec.CONVERTEDTOJOBBY);
			cmd.Parameters.AddWithValue("@inpConversionDate",rec.CONVERSIONDATE);
			cmd.Parameters.AddWithValue("@inpIsConvertedToJob",((rec.ISCONVERTEDTOJOB== true)?1:0));
			cmd.Parameters.AddWithValue("@inpRemarks",rec.REMARKS);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(JOBNORESERVATION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from JobNoReservation Where Id= @inpId;";
			cmd.Parameters.AddWithValue("@inpId",CheckNull(rec.ID));
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(JOBNORESERVATION rec ,DAL_MGR session)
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
