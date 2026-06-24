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
    public partial class WORKFLOWROLE_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<WORKFLOWROLE> Select_All()
        {
            string query = "Select * from  WorkflowRoles Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public WORKFLOWROLE SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public WORKFLOWROLE SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from WorkflowRoles where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<WORKFLOWROLE> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<WORKFLOWROLE> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWROLE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<WORKFLOWROLE> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<WORKFLOWROLE> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<WORKFLOWROLE> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<WORKFLOWROLE> lst = null;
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
        
        private List<WORKFLOWROLE> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<WORKFLOWROLE> _workflowroles = new  List<WORKFLOWROLE>();
            WORKFLOWROLE _workflowrole;
            
            while (rdr.Read())
            {
   				_workflowrole = new WORKFLOWROLE();
				_workflowrole.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_workflowrole.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWROLENAME")))
						_workflowrole.WORKFLOWROLENAME = rdr["WORKFLOWROLENAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DESCRIPTION")))
						_workflowrole.DESCRIPTION = rdr["DESCRIPTION"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_workflowrole.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_workflowrole.SuspendNotifications = false;
				_workflowroles.Add(_workflowrole);
            }
            rdr.Close();           
            return  _workflowroles;             
        }

        #endregion
    }
}
