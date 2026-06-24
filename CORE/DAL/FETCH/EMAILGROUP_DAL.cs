/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:22 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class EMAILGROUP_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<EMAILGROUP> Select_All()
        {
            string query = "Select * from  EmailGroups Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public EMAILGROUP SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public EMAILGROUP SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from EmailGroups where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<EMAILGROUP> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<EMAILGROUP> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<EMAILGROUP> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<EMAILGROUP> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<EMAILGROUP> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<EMAILGROUP> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<EMAILGROUP> lst = null;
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
        
        private List<EMAILGROUP> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<EMAILGROUP> _emailgroups = new  List<EMAILGROUP>();
            EMAILGROUP _emailgroup;
            
            while (rdr.Read())
            {
   				_emailgroup = new EMAILGROUP();
				_emailgroup.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_emailgroup.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILGROUPNAME")))
						_emailgroup.EMAILGROUPNAME = rdr["EMAILGROUPNAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILTEMPLATE")))
						_emailgroup.EMAILTEMPLATE = rdr["EMAILTEMPLATE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("GROUPNOTES")))
						_emailgroup.GROUPNOTES = rdr["GROUPNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_emailgroup.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_emailgroup.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_emailgroup.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_emailgroup.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_emailgroup.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_emailgroup.SuspendNotifications = false;
				_emailgroups.Add(_emailgroup);
            }
            rdr.Close();           
            return  _emailgroups;             
        }

        #endregion
    }
}
