/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:01 PM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class JOB_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<JOB> Select_All()
        {
            string query = "Select * from  Jobs Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public JOB SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public JOB SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Jobs where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<JOB> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<JOB> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<JOB> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<JOB> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<JOB> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<JOB> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<JOB> lst = null;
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
        
        private List<JOB> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<JOB> _jobs = new  List<JOB>();
            JOB _job;
            
            while (rdr.Read())
            {
   				_job = new JOB();
				_job.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_job.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("AREAPREFIX")))
						_job.AREAPREFIX = rdr["AREAPREFIX"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBPREFIX")))
						_job.JOBPREFIX = rdr["JOBPREFIX"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBNUMBER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBNUMBER")].ToString()))
							_job.JOBNUMBER = int.Parse(rdr["JOBNUMBER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBCODE")))
						_job.JOBCODE = rdr["JOBCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBREVISION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBREVISION")].ToString()))
							_job.JOBREVISION = int.Parse(rdr["JOBREVISION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISJOBCODEMANUAL")))
						_job.ISJOBCODEMANUAL = ( rdr["ISJOBCODEMANUAL"].ToString()== "1" || rdr["ISJOBCODEMANUAL"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBSTATUS")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBSTATUS")].ToString()))
							_job.JOBSTATUS = int.Parse(rdr["JOBSTATUS"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBENTEREDDATE")))
						_job.JOBENTEREDDATE=DateTime.Parse(rdr["JOBENTEREDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PMDENGINEERID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PMDENGINEERID")].ToString()))
							_job.PMDENGINEERID = int.Parse(rdr["PMDENGINEERID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_job.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("FREIGHTMODEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("FREIGHTMODEID")].ToString()))
							_job.FREIGHTMODEID = int.Parse(rdr["FREIGHTMODEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBORDERTYPE")))
						_job.JOBORDERTYPE = rdr["JOBORDERTYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISPAYERDIFFERENT")))
						_job.ISPAYERDIFFERENT = ( rdr["ISPAYERDIFFERENT"].ToString()== "1" || rdr["ISPAYERDIFFERENT"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ALTERNATEPAYERNAME")))
						_job.ALTERNATEPAYERNAME = rdr["ALTERNATEPAYERNAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISDECLARATIONRECEIVED")))
						_job.ISDECLARATIONRECEIVED = ( rdr["ISDECLARATIONRECEIVED"].ToString()== "1" || rdr["ISDECLARATIONRECEIVED"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("PAYMENTNOTES")))
						_job.PAYMENTNOTES = rdr["PAYMENTNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROJECTNAME")))
						_job.PROJECTNAME = rdr["PROJECTNAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROJECTTYPE")))
						_job.PROJECTTYPE = rdr["PROJECTTYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROJCURRENCYCODE")))
						_job.PROJCURRENCYCODE = rdr["PROJCURRENCYCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROJCURRENCYRATE")))
						if(!String.IsNullOrEmpty(rdr["PROJCURRENCYRATE"].ToString()))
							_job.PROJCURRENCYRATE = Decimal.Parse(rdr["PROJCURRENCYRATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROJECTVALUE")))
						if(!String.IsNullOrEmpty(rdr["PROJECTVALUE"].ToString()))
							_job.PROJECTVALUE = Decimal.Parse(rdr["PROJECTVALUE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROJECTFUNCTIONALVALUE")))
						if(!String.IsNullOrEmpty(rdr["PROJECTFUNCTIONALVALUE"].ToString()))
							_job.PROJECTFUNCTIONALVALUE = Decimal.Parse(rdr["PROJECTFUNCTIONALVALUE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PANALTYAPPLICABLE")))
						_job.PANALTYAPPLICABLE = ( rdr["PANALTYAPPLICABLE"].ToString()== "1" || rdr["PANALTYAPPLICABLE"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("PANALTYNOTES")))
						_job.PANALTYNOTES = rdr["PANALTYNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("INSPECTIONREQUIRED")))
						_job.INSPECTIONREQUIRED = ( rdr["INSPECTIONREQUIRED"].ToString()== "1" || rdr["INSPECTIONREQUIRED"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("INSPECTIONNOTES")))
						_job.INSPECTIONNOTES = rdr["INSPECTIONNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SPECIALPAINTREQD")))
						_job.SPECIALPAINTREQD = ( rdr["SPECIALPAINTREQD"].ToString()== "1" || rdr["SPECIALPAINTREQD"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("SPECIALPAINTNOTES")))
						_job.SPECIALPAINTNOTES = rdr["SPECIALPAINTNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("STEELCOLOR")))
						_job.STEELCOLOR = rdr["STEELCOLOR"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHEETCOLOR")))
						_job.SHEETCOLOR = rdr["SHEETCOLOR"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DELIVERYWEEKS")))
						_job.DELIVERYWEEKS = rdr["DELIVERYWEEKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTRACTLAPSEDATE")))
						_job.CONTRACTLAPSEDATE=DateTime.Parse(rdr["CONTRACTLAPSEDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROCESSINGSTATUS")))
						_job.PROCESSINGSTATUS = rdr["PROCESSINGSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REVISIONSTATUS")))
						_job.REVISIONSTATUS = rdr["REVISIONSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CYCLESTARTDATE")))
						_job.CYCLESTARTDATE=DateTime.Parse(rdr["CYCLESTARTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CYCLEENDDATE")))
						_job.CYCLEENDDATE=DateTime.Parse(rdr["CYCLEENDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SUMOFPAYMENTRECEIVED")))
						if(!String.IsNullOrEmpty(rdr["SUMOFPAYMENTRECEIVED"].ToString()))
							_job.SUMOFPAYMENTRECEIVED = Decimal.Parse(rdr["SUMOFPAYMENTRECEIVED"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("MTR_VISIBILITY")))
						_job.MTR_VISIBILITY = ( rdr["MTR_VISIBILITY"].ToString()== "1" || rdr["MTR_VISIBILITY"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("HOQID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("HOQID")].ToString()))
							_job.HOQID = int.Parse(rdr["HOQID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CUSTOMERID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("CUSTOMERID")].ToString()))
							_job.CUSTOMERID = int.Parse(rdr["CUSTOMERID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTPOSIGNEDDATE")))
						_job.CONTPOSIGNEDDATE=DateTime.Parse(rdr["CONTPOSIGNEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTAPRDDLNDATE")))
						_job.CONTAPRDDLNDATE=DateTime.Parse(rdr["CONTAPRDDLNDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTAPRDDLNWEEKS")))
						_job.CONTAPRDDLNWEEKS = rdr["CONTAPRDDLNWEEKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("FABTRIGRDDLNDATE")))
						_job.FABTRIGRDDLNDATE=DateTime.Parse(rdr["FABTRIGRDDLNDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_job.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_job.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_job.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_job.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_job.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTSIGNTOFIC")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("CONTSIGNTOFIC")].ToString()))
							_job.CONTSIGNTOFIC = int.Parse(rdr["CONTSIGNTOFIC"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTSIGNTOOFA")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("CONTSIGNTOOFA")].ToString()))
							_job.CONTSIGNTOOFA = int.Parse(rdr["CONTSIGNTOOFA"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CONTSIGNTOSIC")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("CONTSIGNTOSIC")].ToString()))
							_job.CONTSIGNTOSIC = int.Parse(rdr["CONTSIGNTOSIC"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("DICTOFIC")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("DICTOFIC")].ToString()))
							_job.DICTOFIC = int.Parse(rdr["DICTOFIC"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("DIPTODIC")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("DIPTODIC")].ToString()))
							_job.DIPTODIC = int.Parse(rdr["DIPTODIC"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ENGDEADLINEDATE")))
						_job.ENGDEADLINEDATE=DateTime.Parse(rdr["ENGDEADLINEDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("FABCOMPDDLNDATE")))
						_job.FABCOMPDDLNDATE=DateTime.Parse(rdr["FABCOMPDDLNDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("LDSASPERPC")))
						_job.LDSASPERPC=DateTime.Parse(rdr["LDSASPERPC"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PAYMENTRCVDPERCNTAGE")))
						if(!String.IsNullOrEmpty(rdr["PAYMENTRCVDPERCNTAGE"].ToString()))
							_job.PAYMENTRCVDPERCNTAGE = Decimal.Parse(rdr["PAYMENTRCVDPERCNTAGE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SBOSHEETETADT")))
						_job.SBOSHEETETADT=DateTime.Parse(rdr["SBOSHEETETADT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SBOSHEETPRRAISEDDT")))
						_job.SBOSHEETPRRAISEDDT=DateTime.Parse(rdr["SBOSHEETPRRAISEDDT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("TRIGGERDATE")))
						_job.TRIGGERDATE=DateTime.Parse(rdr["TRIGGERDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BRF_DATE")))
						_job.BRF_DATE=DateTime.Parse(rdr["BRF_DATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BRF_REV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BRF_REV")].ToString()))
							_job.BRF_REV = int.Parse(rdr["BRF_REV"].ToString());

				_job.SuspendNotifications = false;
				_jobs.Add(_job);
            }
            rdr.Close();           
            return  _jobs;             
        }

        #endregion
    }
}
