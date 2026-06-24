/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:28 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PAYMENT_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PAYMENT> Select_All()
        {
            string query = "Select * from  Payments Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PAYMENT SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PAYMENT SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Payments where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PAYMENT> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PAYMENT> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PAYMENT> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PAYMENT> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PAYMENT> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PAYMENT> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PAYMENT> lst = null;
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
        
        private List<PAYMENT> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PAYMENT> _payments = new  List<PAYMENT>();
            PAYMENT _payment;
            
            while (rdr.Read())
            {
   				_payment = new PAYMENT();
				_payment.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_payment.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("TRANSACTIONDATE")))
						_payment.TRANSACTIONDATE=DateTime.Parse(rdr["TRANSACTIONDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CURRENCYCODE")))
						_payment.CURRENCYCODE = rdr["CURRENCYCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CURRENCYRATE")))
						if(!String.IsNullOrEmpty(rdr["CURRENCYRATE"].ToString()))
							_payment.CURRENCYRATE = Decimal.Parse(rdr["CURRENCYRATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("TRANSACTIONAMOUNT")))
						if(!String.IsNullOrEmpty(rdr["TRANSACTIONAMOUNT"].ToString()))
							_payment.TRANSACTIONAMOUNT = Decimal.Parse(rdr["TRANSACTIONAMOUNT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FUNCTIONALAMOUNT")))
						if(!String.IsNullOrEmpty(rdr["FUNCTIONALAMOUNT"].ToString()))
							_payment.FUNCTIONALAMOUNT = Decimal.Parse(rdr["FUNCTIONALAMOUNT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PURCHASEORDER_REF")))
						_payment.PURCHASEORDER_REF = rdr["PURCHASEORDER_REF"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("INVOICE_REF")))
						_payment.INVOICE_REF = rdr["INVOICE_REF"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PAYMENTNOTES")))
						_payment.PAYMENTNOTES = rdr["PAYMENTNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SUBCONTRACTORID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SUBCONTRACTORID")].ToString()))
							_payment.SUBCONTRACTORID = int.Parse(rdr["SUBCONTRACTORID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASECODE")))
						_payment.PHASECODE = rdr["PHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEPAYMENTREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASEPAYMENTREV")].ToString()))
							_payment.PHASEPAYMENTREV = int.Parse(rdr["PHASEPAYMENTREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_payment.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_payment.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_payment.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_payment.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_payment.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_payment.SuspendNotifications = false;
				_payments.Add(_payment);
            }
            rdr.Close();           
            return  _payments;             
        }

        #endregion
    }
}
