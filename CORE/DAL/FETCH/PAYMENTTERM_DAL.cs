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
    public partial class PAYMENTTERM_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PAYMENTTERM> Select_All()
        {
            string query = "Select * from  PaymentTerms Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PAYMENTTERM SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PAYMENTTERM SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from PaymentTerms where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PAYMENTTERM> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PAYMENTTERM> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PAYMENTTERM> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PAYMENTTERM> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PAYMENTTERM> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PAYMENTTERM> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PAYMENTTERM> lst = null;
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
        
        private List<PAYMENTTERM> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PAYMENTTERM> _paymentterms = new  List<PAYMENTTERM>();
            PAYMENTTERM _paymentterm;
            
            while (rdr.Read())
            {
   				_paymentterm = new PAYMENTTERM();
				_paymentterm.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_paymentterm.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("MILESTONE")))
						_paymentterm.MILESTONE = rdr["MILESTONE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PAYMENTMODEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PAYMENTMODEID")].ToString()))
							_paymentterm.PAYMENTMODEID = int.Parse(rdr["PAYMENTMODEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("DESCRIPTION")))
						_paymentterm.DESCRIPTION = rdr["DESCRIPTION"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PAYMENTPERCENTAGE")))
						if(!String.IsNullOrEmpty(rdr["PAYMENTPERCENTAGE"].ToString()))
							_paymentterm.PAYMENTPERCENTAGE = Decimal.Parse(rdr["PAYMENTPERCENTAGE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PAYMENTVALUE")))
						if(!String.IsNullOrEmpty(rdr["PAYMENTVALUE"].ToString()))
							_paymentterm.PAYMENTVALUE = Decimal.Parse(rdr["PAYMENTVALUE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBCODE")))
						_paymentterm.JOBCODE = rdr["JOBCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBREVISION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBREVISION")].ToString()))
							_paymentterm.JOBREVISION = int.Parse(rdr["JOBREVISION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_paymentterm.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_paymentterm.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_paymentterm.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_paymentterm.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_paymentterm.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_paymentterm.SuspendNotifications = false;
				_paymentterms.Add(_paymentterm);
            }
            rdr.Close();           
            return  _paymentterms;             
        }

        #endregion
    }
}
