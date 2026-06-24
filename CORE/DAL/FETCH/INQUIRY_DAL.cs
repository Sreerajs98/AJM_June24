/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:23 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class INQUIRY_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<INQUIRY> Select_All()
        {
            string query = "Select * from  Inquiries Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public INQUIRY SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public INQUIRY SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Inquiries where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<INQUIRY> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<INQUIRY> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<INQUIRY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<INQUIRY> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<INQUIRY> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<INQUIRY> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<INQUIRY> lst = null;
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
        
        private List<INQUIRY> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<INQUIRY> _inquiries = new  List<INQUIRY>();
            INQUIRY _inquiry;
            
            while (rdr.Read())
            {
   				_inquiry = new INQUIRY();
				_inquiry.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_inquiry.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("AREAPREFIX")))
						_inquiry.AREAPREFIX = rdr["AREAPREFIX"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("QUOTEYEAR")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("QUOTEYEAR")].ToString()))
							_inquiry.QUOTEYEAR = int.Parse(rdr["QUOTEYEAR"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("HOQ_NUMBER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("HOQ_NUMBER")].ToString()))
							_inquiry.HOQ_NUMBER = int.Parse(rdr["HOQ_NUMBER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("HOQCODE")))
						_inquiry.HOQCODE = rdr["HOQCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("MANUALHOQCODE")))
						_inquiry.MANUALHOQCODE = rdr["MANUALHOQCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("QUOTEREVISION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("QUOTEREVISION")].ToString()))
							_inquiry.QUOTEREVISION = int.Parse(rdr["QUOTEREVISION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("QUOTERECEIVEDDATE")))
						_inquiry.QUOTERECEIVEDDATE=DateTime.Parse(rdr["QUOTERECEIVEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("QUOTESCHEDULEDDATE")))
						_inquiry.QUOTESCHEDULEDDATE=DateTime.Parse(rdr["QUOTESCHEDULEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("QUOTERELEASEDDATE")))
						_inquiry.QUOTERELEASEDDATE=DateTime.Parse(rdr["QUOTERELEASEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SALESMANAGERID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SALESMANAGERID")].ToString()))
							_inquiry.SALESMANAGERID = int.Parse(rdr["SALESMANAGERID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SALEENGINEERID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SALEENGINEERID")].ToString()))
							_inquiry.SALEENGINEERID = int.Parse(rdr["SALEENGINEERID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ESTENGINEERID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ESTENGINEERID")].ToString()))
							_inquiry.ESTENGINEERID = int.Parse(rdr["ESTENGINEERID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SALESOFFICEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SALESOFFICEID")].ToString()))
							_inquiry.SALESOFFICEID = int.Parse(rdr["SALESOFFICEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REGIONALOFFICEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("REGIONALOFFICEID")].ToString()))
							_inquiry.REGIONALOFFICEID = int.Parse(rdr["REGIONALOFFICEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ESTIMATIONNOTES")))
						_inquiry.ESTIMATIONNOTES = rdr["ESTIMATIONNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("INQUIRYTYPE")))
						_inquiry.INQUIRYTYPE = rdr["INQUIRYTYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("INQUIRYSTATUS")))
						_inquiry.INQUIRYSTATUS = rdr["INQUIRYSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONVERTEDTOJOBCODE")))
						_inquiry.CONVERTEDTOJOBCODE = rdr["CONVERTEDTOJOBCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REVISIONNOTES")))
						_inquiry.REVISIONNOTES = rdr["REVISIONNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BRF_REVISION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BRF_REVISION")].ToString()))
							_inquiry.BRF_REVISION = int.Parse(rdr["BRF_REVISION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("NUMBEROFBUILDINGS")))
						_inquiry.NUMBEROFBUILDINGS = rdr["NUMBEROFBUILDINGS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROGRESSSTATUS")))
						_inquiry.PROGRESSSTATUS = rdr["PROGRESSSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BATCHID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BATCHID")].ToString()))
							_inquiry.BATCHID = int.Parse(rdr["BATCHID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISUNPOSTEDDRAFT")))
						_inquiry.ISUNPOSTEDDRAFT = ( rdr["ISUNPOSTEDDRAFT"].ToString()== "1" || rdr["ISUNPOSTEDDRAFT"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("POSTINGERROR")))
						_inquiry.POSTINGERROR = rdr["POSTINGERROR"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_inquiry.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_inquiry.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_inquiry.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_inquiry.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_inquiry.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_inquiry.SuspendNotifications = false;
				_inquiries.Add(_inquiry);
            }
            rdr.Close();           
            return  _inquiries;             
        }

        #endregion
    }
}
