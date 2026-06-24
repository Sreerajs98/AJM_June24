/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:31 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class REQUESTDETAIL_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<REQUESTDETAIL> SelectByFK_RequestId(int? inpRequestId)
        {
            string query = "Select * from RequestDetails where RequestId = @inpRequestId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpRequestId",inpRequestId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<REQUESTDETAIL> Select_All()
        {
            string query = "Select * from  RequestDetails Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public REQUESTDETAIL SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public REQUESTDETAIL SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from RequestDetails where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<REQUESTDETAIL> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<REQUESTDETAIL> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<REQUESTDETAIL> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<REQUESTDETAIL> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<REQUESTDETAIL> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<REQUESTDETAIL> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<REQUESTDETAIL> lst = null;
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
        
        private List<REQUESTDETAIL> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<REQUESTDETAIL> _requestdetails = new  List<REQUESTDETAIL>();
            REQUESTDETAIL _requestdetail;
            
            while (rdr.Read())
            {
   				_requestdetail = new REQUESTDETAIL();
				_requestdetail.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_requestdetail.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("TARGETPHASECODE")))
						_requestdetail.TARGETPHASECODE = rdr["TARGETPHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("TARGETPHASEREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("TARGETPHASEREV")].ToString()))
							_requestdetail.TARGETPHASEREV = int.Parse(rdr["TARGETPHASEREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("REQUESTID")].ToString()))
							_requestdetail.REQUESTID = int.Parse(rdr["REQUESTID"].ToString());

				_requestdetail.SuspendNotifications = false;
				_requestdetails.Add(_requestdetail);
            }
            rdr.Close();           
            return  _requestdetails;             
        }

        #endregion
    }
}
