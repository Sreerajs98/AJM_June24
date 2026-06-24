/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:21 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AJM.Entities;
using AJM.UtilityClasses;

namespace AJM.DataAccessLogic
{
    public partial class COUNTRYREGION_DAL : BASEDAL
    {        
        #region "Singleton Implementation"

        private readonly static COUNTRYREGION_DAL _singletonInstance = new COUNTRYREGION_DAL();
        
        private COUNTRYREGION_DAL ()
        {
        }
        
        public static COUNTRYREGION_DAL Singleton_Instance
        {
            get
            {
                return _singletonInstance;
            }
        }
        
        #endregion             
      
        #region "CRUD OPERATIONS"              
        
        private int  Insert(COUNTRYREGION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO CountryRegions(CountryCode,Country,Area,Region)
									 Values (@inpCountryCode,@inpCountry,@inpArea,@inpRegion)";
			cmd.Parameters.AddWithValue("@inpCountryCode",rec.COUNTRYCODE);
			cmd.Parameters.AddWithValue("@inpCountry",rec.COUNTRY);
			cmd.Parameters.AddWithValue("@inpArea",rec.AREA);
			cmd.Parameters.AddWithValue("@inpRegion",rec.REGION);
 			ValidateParameters(cmd.Parameters);     
			RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected;
        }
        
        private int Update(COUNTRYREGION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"Update CountryRegions
									 Set Country= @inpCountry , Area= @inpArea , Region= @inpRegion
									 Where CountryCode= @inpCountryCode;";
			cmd.Parameters.AddWithValue("@inpCountryCode",rec.COUNTRYCODE);
			cmd.Parameters.AddWithValue("@inpCountry",rec.COUNTRY);
			cmd.Parameters.AddWithValue("@inpArea",rec.AREA);
			cmd.Parameters.AddWithValue("@inpRegion",rec.REGION);
      		ValidateParameters(cmd.Parameters);
            RowsAffected = cmd.ExecuteNonQuery();             
            return RowsAffected;                                      
        }
       
        private int Delete(COUNTRYREGION  rec , SqlCommand cmd)
        {
            int RowsAffected = 0;
			cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from CountryRegions Where CountryCode= @inpCountryCode;";
			cmd.Parameters.AddWithValue("@inpCountryCode",rec.COUNTRYCODE);
   			ValidateParameters(cmd.Parameters);
	        RowsAffected = cmd.ExecuteNonQuery();
            return RowsAffected; 
        }         
        
        #endregion
        
        public int SubmitChanges(COUNTRYREGION rec ,DAL_MGR session)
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
