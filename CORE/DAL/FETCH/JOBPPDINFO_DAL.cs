/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:25 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class JOBPPDINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<JOBPPDINFO> Select_All()
        {
            string query = "Select * from  JobPPDInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public JOBPPDINFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public JOBPPDINFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from JobPPDInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<JOBPPDINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<JOBPPDINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<JOBPPDINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<JOBPPDINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<JOBPPDINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<JOBPPDINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<JOBPPDINFO> lst = null;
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
        
        private List<JOBPPDINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<JOBPPDINFO> _jobppdinfos = new  List<JOBPPDINFO>();
            JOBPPDINFO _jobppdinfo;
            
            while (rdr.Read())
            {
   				_jobppdinfo = new JOBPPDINFO();
				_jobppdinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_jobppdinfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBPPDNOTES")))
						_jobppdinfo.JOBPPDNOTES = rdr["JOBPPDNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBCODE")))
						_jobppdinfo.JOBCODE = rdr["JOBCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBPPDREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBPPDREV")].ToString()))
							_jobppdinfo.JOBPPDREV = int.Parse(rdr["JOBPPDREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_jobppdinfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_jobppdinfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_jobppdinfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_jobppdinfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_jobppdinfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_jobppdinfo.SuspendNotifications = false;
				_jobppdinfos.Add(_jobppdinfo);
            }
            rdr.Close();           
            return  _jobppdinfos;             
        }

        #endregion
    }
}
