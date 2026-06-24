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
    public partial class WORKFLOWUSER_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<WORKFLOWUSER> Select_All()
        {
            string query = "Select * from  WorkflowUsers Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public WORKFLOWUSER SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public WORKFLOWUSER SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from WorkflowUsers where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<WORKFLOWUSER> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<WORKFLOWUSER> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWUSER> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<WORKFLOWUSER> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWUSER> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<WORKFLOWUSER> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<WORKFLOWUSER> lst = null;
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
        
        private List<WORKFLOWUSER> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<WORKFLOWUSER> _workflowusers = new  List<WORKFLOWUSER>();
            WORKFLOWUSER _workflowuser;
            
            while (rdr.Read())
            {
   				_workflowuser = new WORKFLOWUSER();
				_workflowuser.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_workflowuser.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWROLEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("WORKFLOWROLEID")].ToString()))
							_workflowuser.WORKFLOWROLEID = int.Parse(rdr["WORKFLOWROLEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWUSERID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("WORKFLOWUSERID")].ToString()))
							_workflowuser.WORKFLOWUSERID = int.Parse(rdr["WORKFLOWUSERID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ASSIGNEDDATE")))
						_workflowuser.ASSIGNEDDATE=DateTime.Parse(rdr["ASSIGNEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_workflowuser.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_workflowuser.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_workflowuser.SuspendNotifications = false;
				_workflowusers.Add(_workflowuser);
            }
            rdr.Close();           
            return  _workflowusers;             
        }

        #endregion
    }
}
