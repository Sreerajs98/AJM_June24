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
    public partial class LETTEROFCREDIT_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<LETTEROFCREDIT> SelectByFK_PaymentTermId(int? inpPaymentTermId)
        {
            string query = "Select * from LetterofCredits where PaymentTermId = @inpPaymentTermId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPaymentTermId",inpPaymentTermId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<LETTEROFCREDIT> Select_All()
        {
            string query = "Select * from  LetterofCredits Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public LETTEROFCREDIT SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public LETTEROFCREDIT SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from LetterofCredits where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<LETTEROFCREDIT> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<LETTEROFCREDIT> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<LETTEROFCREDIT> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<LETTEROFCREDIT> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<LETTEROFCREDIT> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<LETTEROFCREDIT> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<LETTEROFCREDIT> lst = null;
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
        
        private List<LETTEROFCREDIT> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<LETTEROFCREDIT> _letterofcredits = new  List<LETTEROFCREDIT>();
            LETTEROFCREDIT _letterofcredit;
            
            while (rdr.Read())
            {
   				_letterofcredit = new LETTEROFCREDIT();
				_letterofcredit.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_letterofcredit.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("LC_NUMBER")))
						_letterofcredit.LC_NUMBER = rdr["LC_NUMBER"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("RECEIVEDDATE")))
						_letterofcredit.RECEIVEDDATE=DateTime.Parse(rdr["RECEIVEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("AMENDEDDATE")))
						_letterofcredit.AMENDEDDATE=DateTime.Parse(rdr["AMENDEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("LASTSHIPMENTDATE")))
						_letterofcredit.LASTSHIPMENTDATE=DateTime.Parse(rdr["LASTSHIPMENTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("LCEXPIRYDATE")))
						_letterofcredit.LCEXPIRYDATE=DateTime.Parse(rdr["LCEXPIRYDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CHARGESTOBEBORNEDBY")))
						_letterofcredit.CHARGESTOBEBORNEDBY = rdr["CHARGESTOBEBORNEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_letterofcredit.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBCODE")))
						_letterofcredit.JOBCODE = rdr["JOBCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBREVISION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBREVISION")].ToString()))
							_letterofcredit.JOBREVISION = int.Parse(rdr["JOBREVISION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PAYMENTTERMID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PAYMENTTERMID")].ToString()))
							_letterofcredit.PAYMENTTERMID = int.Parse(rdr["PAYMENTTERMID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_letterofcredit.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_letterofcredit.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_letterofcredit.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_letterofcredit.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_letterofcredit.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_letterofcredit.SuspendNotifications = false;
				_letterofcredits.Add(_letterofcredit);
            }
            rdr.Close();           
            return  _letterofcredits;             
        }

        #endregion
    }
}
