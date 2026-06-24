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
    public partial class WORKFLOWDETAIL_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<WORKFLOWDETAIL> SelectByFK_ApproverWFRoleId(int? inpApproverWFRoleId)
        {
            string query = "Select * from WorkflowDetails where ApproverWFRoleId = @inpApproverWFRoleId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpApproverWFRoleId",inpApproverWFRoleId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        public List<WORKFLOWDETAIL> SelectByFK_WorkflowId(int? inpWorkflowId)
        {
            string query = "Select * from WorkflowDetails where WorkflowId = @inpWorkflowId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpWorkflowId",inpWorkflowId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<WORKFLOWDETAIL> Select_All()
        {
            string query = "Select * from  WorkflowDetails Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public WORKFLOWDETAIL SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public WORKFLOWDETAIL SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from WorkflowDetails where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<WORKFLOWDETAIL> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<WORKFLOWDETAIL> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWDETAIL> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<WORKFLOWDETAIL> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWDETAIL> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<WORKFLOWDETAIL> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<WORKFLOWDETAIL> lst = null;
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
        
        private List<WORKFLOWDETAIL> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<WORKFLOWDETAIL> _workflowdetails = new  List<WORKFLOWDETAIL>();
            WORKFLOWDETAIL _workflowdetail;
            
            while (rdr.Read())
            {
   				_workflowdetail = new WORKFLOWDETAIL();
				_workflowdetail.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_workflowdetail.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVALORDER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("APPROVALORDER")].ToString()))
							_workflowdetail.APPROVALORDER = int.Parse(rdr["APPROVALORDER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWDESC")))
						_workflowdetail.WORKFLOWDESC = rdr["WORKFLOWDESC"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("EXPECTEDTAT")))
						if(!String.IsNullOrEmpty(rdr["EXPECTEDTAT"].ToString()))
							_workflowdetail.EXPECTEDTAT = Decimal.Parse(rdr["EXPECTEDTAT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ESCALLATIONLEVEL")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ESCALLATIONLEVEL")].ToString()))
							_workflowdetail.ESCALLATIONLEVEL = int.Parse(rdr["ESCALLATIONLEVEL"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("NEXTLEVESCWFDTLID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("NEXTLEVESCWFDTLID")].ToString()))
							_workflowdetail.NEXTLEVESCWFDTLID = int.Parse(rdr["NEXTLEVESCWFDTLID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILGROUPID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("EMAILGROUPID")].ToString()))
							_workflowdetail.EMAILGROUPID = int.Parse(rdr["EMAILGROUPID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("WORKFLOWID")].ToString()))
							_workflowdetail.WORKFLOWID = int.Parse(rdr["WORKFLOWID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVERWFROLEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("APPROVERWFROLEID")].ToString()))
							_workflowdetail.APPROVERWFROLEID = int.Parse(rdr["APPROVERWFROLEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_workflowdetail.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_workflowdetail.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_workflowdetail.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_workflowdetail.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_workflowdetail.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_workflowdetail.SuspendNotifications = false;
				_workflowdetails.Add(_workflowdetail);
            }
            rdr.Close();           
            return  _workflowdetails;             
        }

        #endregion
    }
}
