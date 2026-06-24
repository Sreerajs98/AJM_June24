/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:25 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class JOBNORESERVATION_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<JOBNORESERVATION> Select_All()
        {
            string query = "Select * from  JobNoReservation Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public JOBNORESERVATION SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public JOBNORESERVATION SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from JobNoReservation where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<JOBNORESERVATION> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<JOBNORESERVATION> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<JOBNORESERVATION> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<JOBNORESERVATION> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<JOBNORESERVATION> SelectByQuery(string QueryString, DAL_MGR session)
        {
           using (SqlCommand cmd = session.CreateCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = QueryString;
                return SafeExtractReader(cmd, session);                
            }
        }        
        
        #endregion    
        
        #region "Processor Methods"

        private List<JOBNORESERVATION> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<JOBNORESERVATION> lst = null;
            try
            {
                cmd.Transaction = session.ActiveTransaction;
                cmd.Connection = session.OpenConnection;
                lst = Extract_Reader(cmd);
                
                if (!(session.IsTransaction))
                {
                    session.Commit();                                  
                }
            }
            catch (Exception ee)
            {
                session.Rollback();
                session.LogDataAccessErrors(ee);
                throw ee;
            }                               
            return lst;
        }           
        
        private List<JOBNORESERVATION> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<JOBNORESERVATION> _jobnoreservations = new  List<JOBNORESERVATION>();
            JOBNORESERVATION _jobnoreservation;
            
            while (rdr.Read())
            {
   				_jobnoreservation = new JOBNORESERVATION();
				_jobnoreservation.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_jobnoreservation.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PREFIXCHAR")))
						_jobnoreservation.PREFIXCHAR = rdr["PREFIXCHAR"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBNUMBER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBNUMBER")].ToString()))
							_jobnoreservation.JOBNUMBER = int.Parse(rdr["JOBNUMBER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("RESERVEDBY")))
						_jobnoreservation.RESERVEDBY = rdr["RESERVEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("RESERVATIONDATE")))
						_jobnoreservation.RESERVATIONDATE=DateTime.Parse(rdr["RESERVATIONDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONVERTEDTOJOBBY")))
						_jobnoreservation.CONVERTEDTOJOBBY = rdr["CONVERTEDTOJOBBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONVERSIONDATE")))
						_jobnoreservation.CONVERSIONDATE=DateTime.Parse(rdr["CONVERSIONDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISCONVERTEDTOJOB")))
						_jobnoreservation.ISCONVERTEDTOJOB = ( rdr["ISCONVERTEDTOJOB"].ToString()== "1" || rdr["ISCONVERTEDTOJOB"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_jobnoreservation.REMARKS = rdr["REMARKS"].ToString();

				_jobnoreservation.SuspendNotifications = false;
				_jobnoreservations.Add(_jobnoreservation);
            }
            rdr.Close();           
            return  _jobnoreservations;             
        }

        #endregion
    }
}
