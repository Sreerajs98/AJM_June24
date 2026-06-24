/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:20 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ADDRESS_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<ADDRESS> SelectByFK_PartyId(int? inpPartyId)
        {
            string query = "Select * from Addresses where PartyId = @inpPartyId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPartyId",inpPartyId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ADDRESS> Select_All()
        {
            string query = "Select * from  Addresses Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ADDRESS SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public ADDRESS SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Addresses where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<ADDRESS> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ADDRESS> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ADDRESS> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ADDRESS> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ADDRESS> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ADDRESS> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ADDRESS> lst = null;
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
        
        private List<ADDRESS> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ADDRESS> _addresses = new  List<ADDRESS>();
            ADDRESS _address;
            
            while (rdr.Read())
            {
   				_address = new ADDRESS();
				_address.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_address.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("OFFICETITLE")))
						_address.OFFICETITLE = rdr["OFFICETITLE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("FLATNUMBER")))
						_address.FLATNUMBER = rdr["FLATNUMBER"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("STREET")))
						_address.STREET = rdr["STREET"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMIRATE")))
						_address.EMIRATE = rdr["EMIRATE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("STATE")))
						_address.STATE = rdr["STATE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("COUNTRY")))
						_address.COUNTRY = rdr["COUNTRY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTACTNO")))
						_address.CONTACTNO = rdr["CONTACTNO"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTACTPERSON")))
						_address.CONTACTPERSON = rdr["CONTACTPERSON"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ADDRESSTYPE")))
						_address.ADDRESSTYPE = rdr["ADDRESSTYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PARTYID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PARTYID")].ToString()))
							_address.PARTYID = int.Parse(rdr["PARTYID"].ToString());

				_address.SuspendNotifications = false;
				_addresses.Add(_address);
            }
            rdr.Close();           
            return  _addresses;             
        }

        #endregion
    }
}
