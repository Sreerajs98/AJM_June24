/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:24 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class JOBENGINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<JOBENGINFO> Select_All()
        {
            string query = "Select * from  JobEngInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public JOBENGINFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public JOBENGINFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from JobEngInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<JOBENGINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<JOBENGINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<JOBENGINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<JOBENGINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<JOBENGINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<JOBENGINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<JOBENGINFO> lst = null;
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
        
        private List<JOBENGINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<JOBENGINFO> _jobenginfos = new  List<JOBENGINFO>();
            JOBENGINFO _jobenginfo;
            
            while (rdr.Read())
            {
   				_jobenginfo = new JOBENGINFO();
				_jobenginfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_jobenginfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APPROVALENGGROUPID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("APPROVALENGGROUPID")].ToString()))
							_jobenginfo.APPROVALENGGROUPID = int.Parse(rdr["APPROVALENGGROUPID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("DETAILINGENGGROUPID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("DETAILINGENGGROUPID")].ToString()))
							_jobenginfo.DETAILINGENGGROUPID = int.Parse(rdr["DETAILINGENGGROUPID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APD_SCHSTARTDATE")))
						_jobenginfo.APD_SCHSTARTDATE=DateTime.Parse(rdr["APD_SCHSTARTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("APD_ACTRELDATE")))
						_jobenginfo.APD_ACTRELDATE=DateTime.Parse(rdr["APD_ACTRELDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ERD_SCHSTARTDATE")))
						_jobenginfo.ERD_SCHSTARTDATE=DateTime.Parse(rdr["ERD_SCHSTARTDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ERD_ACTRELDATE")))
						_jobenginfo.ERD_ACTRELDATE=DateTime.Parse(rdr["ERD_ACTRELDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBENGNOTES")))
						_jobenginfo.JOBENGNOTES = rdr["JOBENGNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBCODE")))
						_jobenginfo.JOBCODE = rdr["JOBCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBENGREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBENGREV")].ToString()))
							_jobenginfo.JOBENGREV = int.Parse(rdr["JOBENGREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_jobenginfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_jobenginfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_jobenginfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_jobenginfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_jobenginfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_jobenginfo.SuspendNotifications = false;
				_jobenginfos.Add(_jobenginfo);
            }
            rdr.Close();           
            return  _jobenginfos;             
        }

        #endregion
    }
}
