/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 12/29/2025 4:27:40 PM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PARTY_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PARTY> Select_All()
        {
            string query = "Select * from  Parties Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PARTY SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PARTY SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Parties where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PARTY> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PARTY> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PARTY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PARTY> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PARTY> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PARTY> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PARTY> lst = null;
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
        
        private List<PARTY> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PARTY> _parties = new  List<PARTY>();
            PARTY _party;
            
            while (rdr.Read())
            {
   				_party = new PARTY();
				_party.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_party.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("NAME")))
						_party.NAME = rdr["NAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ORACUSTID")))
						_party.ORACUSTID = rdr["ORACUSTID"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("TRN_NUMBER")))
						_party.TRN_NUMBER = rdr["TRN_NUMBER"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILADDRESS")))
						_party.EMAILADDRESS = rdr["EMAILADDRESS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("WEBSITE")))
						_party.WEBSITE = rdr["WEBSITE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTACTNO")))
						_party.CONTACTNO = rdr["CONTACTNO"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISCUSTOMER")))
						_party.ISCUSTOMER = ( rdr["ISCUSTOMER"].ToString()== "1" || rdr["ISCUSTOMER"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISSUPPLIER")))
						_party.ISSUPPLIER = ( rdr["ISSUPPLIER"].ToString()== "1" || rdr["ISSUPPLIER"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISSUBCONTRACTOR")))
						_party.ISSUBCONTRACTOR = ( rdr["ISSUBCONTRACTOR"].ToString()== "1" || rdr["ISSUBCONTRACTOR"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_party.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_party.SuspendNotifications = false;
				_parties.Add(_party);
            }
            rdr.Close();           
            return  _parties;             
        }

        #endregion
    }
}
