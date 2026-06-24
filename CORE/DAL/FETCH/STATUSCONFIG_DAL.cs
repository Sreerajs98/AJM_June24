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
    public partial class STATUSCONFIG_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<STATUSCONFIG> SelectByFK_EmailGroupId(int? inpEmailGroupId)
        {
            string query = "Select * from StatusConfig where EmailGroupId = @inpEmailGroupId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpEmailGroupId",inpEmailGroupId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        public List<STATUSCONFIG> SelectByFK_WorkflowId(int? inpWorkflowId)
        {
            string query = "Select * from StatusConfig where WorkflowId = @inpWorkflowId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpWorkflowId",inpWorkflowId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<STATUSCONFIG> Select_All()
        {
            string query = "Select * from  StatusConfig Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public STATUSCONFIG SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public STATUSCONFIG SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from StatusConfig where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<STATUSCONFIG> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<STATUSCONFIG> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<STATUSCONFIG> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<STATUSCONFIG> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<STATUSCONFIG> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<STATUSCONFIG> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<STATUSCONFIG> lst = null;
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
        
        private List<STATUSCONFIG> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<STATUSCONFIG> _statusconfigs = new  List<STATUSCONFIG>();
            STATUSCONFIG _statusconfig;
            
            while (rdr.Read())
            {
   				_statusconfig = new STATUSCONFIG();
				_statusconfig.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_statusconfig.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("STATUSCODE")))
						_statusconfig.STATUSCODE = rdr["STATUSCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("STATUSDESC")))
						_statusconfig.STATUSDESC = rdr["STATUSDESC"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DEPARTMENT")))
						_statusconfig.DEPARTMENT = rdr["DEPARTMENT"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCETYPE")))
						_statusconfig.SOURCETYPE = rdr["SOURCETYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("WORKFLOWID")].ToString()))
							_statusconfig.WORKFLOWID = int.Parse(rdr["WORKFLOWID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILGROUPID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("EMAILGROUPID")].ToString()))
							_statusconfig.EMAILGROUPID = int.Parse(rdr["EMAILGROUPID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("USERSELECTABLE")))
						_statusconfig.USERSELECTABLE = ( rdr["USERSELECTABLE"].ToString()== "1" || rdr["USERSELECTABLE"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_statusconfig.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_statusconfig.SuspendNotifications = false;
				_statusconfigs.Add(_statusconfig);
            }
            rdr.Close();           
            return  _statusconfigs;             
        }

        #endregion
    }
}
