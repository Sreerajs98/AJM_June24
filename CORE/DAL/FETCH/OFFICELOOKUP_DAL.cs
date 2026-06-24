/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:26 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class OFFICELOOKUP_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<OFFICELOOKUP> Select_All()
        {
            string query = "Select * from  OfficeLookups Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public OFFICELOOKUP SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public OFFICELOOKUP SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from OfficeLookups where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<OFFICELOOKUP> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<OFFICELOOKUP> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<OFFICELOOKUP> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<OFFICELOOKUP> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<OFFICELOOKUP> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<OFFICELOOKUP> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<OFFICELOOKUP> lst = null;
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
        
        private List<OFFICELOOKUP> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<OFFICELOOKUP> _officelookups = new  List<OFFICELOOKUP>();
            OFFICELOOKUP _officelookup;
            
            while (rdr.Read())
            {
   				_officelookup = new OFFICELOOKUP();
				_officelookup.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_officelookup.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("OFFICENAME")))
						_officelookup.OFFICENAME = rdr["OFFICENAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("OFFICEDETAILS")))
						_officelookup.OFFICEDETAILS = rdr["OFFICEDETAILS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("OFFICETYPE")))
						_officelookup.OFFICETYPE = rdr["OFFICETYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_officelookup.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_officelookup.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_officelookup.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_officelookup.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_officelookup.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_officelookup.SuspendNotifications = false;
				_officelookups.Add(_officelookup);
            }
            rdr.Close();           
            return  _officelookups;             
        }

        #endregion
    }
}
