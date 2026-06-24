/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:32 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class WORKFLOWTRAN_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<WORKFLOWTRAN> Select_All()
        {
            string query = "Select * from  WorkflowTrans Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public WORKFLOWTRAN SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public WORKFLOWTRAN SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from WorkflowTrans where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<WORKFLOWTRAN> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<WORKFLOWTRAN> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWTRAN> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<WORKFLOWTRAN> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWTRAN> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<WORKFLOWTRAN> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<WORKFLOWTRAN> lst = null;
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
        
        private List<WORKFLOWTRAN> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<WORKFLOWTRAN> _workflowtrans = new  List<WORKFLOWTRAN>();
            WORKFLOWTRAN _workflowtran;
            
            while (rdr.Read())
            {
   				_workflowtran = new WORKFLOWTRAN();
				_workflowtran.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_workflowtran.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("REQID")].ToString()))
							_workflowtran.REQID = int.Parse(rdr["REQID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WFDETAILID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("WFDETAILID")].ToString()))
							_workflowtran.WFDETAILID = int.Parse(rdr["WFDETAILID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVERID")))
						_workflowtran.APPROVERID = rdr["APPROVERID"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVERWFROLEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("APPROVERWFROLEID")].ToString()))
							_workflowtran.APPROVERWFROLEID = int.Parse(rdr["APPROVERWFROLEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVALORDER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("APPROVALORDER")].ToString()))
							_workflowtran.APPROVALORDER = int.Parse(rdr["APPROVALORDER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTDATE")))
						_workflowtran.REQUESTDATE=DateTime.Parse(rdr["REQUESTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVEDDATE")))
						_workflowtran.APPROVEDDATE=DateTime.Parse(rdr["APPROVEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("EXPECTEDTAT")))
						if(!String.IsNullOrEmpty(rdr["EXPECTEDTAT"].ToString()))
							_workflowtran.EXPECTEDTAT = Decimal.Parse(rdr["EXPECTEDTAT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ACTUALTAT")))
						if(!String.IsNullOrEmpty(rdr["ACTUALTAT"].ToString()))
							_workflowtran.ACTUALTAT = Decimal.Parse(rdr["ACTUALTAT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTINGSTATUS")))
						_workflowtran.REQUESTINGSTATUS = rdr["REQUESTINGSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVALSTATUS")))
						_workflowtran.APPROVALSTATUS = rdr["APPROVALSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ESCALLATIONLEVEL")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ESCALLATIONLEVEL")].ToString()))
							_workflowtran.ESCALLATIONLEVEL = int.Parse(rdr["ESCALLATIONLEVEL"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("NEXTLEVESCWFDTLID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("NEXTLEVESCWFDTLID")].ToString()))
							_workflowtran.NEXTLEVESCWFDTLID = int.Parse(rdr["NEXTLEVESCWFDTLID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILGROUPID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("EMAILGROUPID")].ToString()))
							_workflowtran.EMAILGROUPID = int.Parse(rdr["EMAILGROUPID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVERREMARKS")))
						_workflowtran.APPROVERREMARKS = rdr["APPROVERREMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTEDPHASESTATUS")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("REQUESTEDPHASESTATUS")].ToString()))
							_workflowtran.REQUESTEDPHASESTATUS = int.Parse(rdr["REQUESTEDPHASESTATUS"].ToString());

				_workflowtran.SuspendNotifications = false;
				_workflowtrans.Add(_workflowtran);
            }
            rdr.Close();           
            return  _workflowtrans;             
        }

        #endregion
    }
}
