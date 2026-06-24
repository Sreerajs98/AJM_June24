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
    public partial class REQUEST_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<REQUEST> SelectByFK_WorkflowId(int? inpWorkflowId)
        {
            string query = "Select * from Request where WorkflowId = @inpWorkflowId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpWorkflowId",inpWorkflowId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<REQUEST> Select_All()
        {
            string query = "Select * from  Request Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public REQUEST SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public REQUEST SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Request where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<REQUEST> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<REQUEST> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<REQUEST> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<REQUEST> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<REQUEST> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<REQUEST> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<REQUEST> lst = null;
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
        
        private List<REQUEST> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<REQUEST> _requests = new  List<REQUEST>();
            REQUEST _request;
            
            while (rdr.Read())
            {
   				_request = new REQUEST();
				_request.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_request.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVALSTATUS")))
						_request.APPROVALSTATUS = rdr["APPROVALSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTDATE")))
						_request.REQUESTDATE=DateTime.Parse(rdr["REQUESTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTEDPHASESTATUS")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("REQUESTEDPHASESTATUS")].ToString()))
							_request.REQUESTEDPHASESTATUS = int.Parse(rdr["REQUESTEDPHASESTATUS"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTDESC")))
						_request.REQUESTDESC = rdr["REQUESTDESC"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTORID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("REQUESTORID")].ToString()))
							_request.REQUESTORID = int.Parse(rdr["REQUESTORID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILGROUPID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("EMAILGROUPID")].ToString()))
							_request.EMAILGROUPID = int.Parse(rdr["EMAILGROUPID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("WORKFLOWID")].ToString()))
							_request.WORKFLOWID = int.Parse(rdr["WORKFLOWID"].ToString());

				_request.SuspendNotifications = false;
				_requests.Add(_request);
            }
            rdr.Close();           
            return  _requests;             
        }

        #endregion
    }
}
