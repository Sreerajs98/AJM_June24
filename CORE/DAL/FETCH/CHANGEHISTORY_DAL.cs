/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:21 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class CHANGEHISTORY_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<CHANGEHISTORY> Select_All()
        {
            string query = "Select * from  ChangeHistory Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public CHANGEHISTORY SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public CHANGEHISTORY SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from ChangeHistory where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<CHANGEHISTORY> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<CHANGEHISTORY> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<CHANGEHISTORY> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<CHANGEHISTORY> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<CHANGEHISTORY> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<CHANGEHISTORY> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<CHANGEHISTORY> lst = null;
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
        
        private List<CHANGEHISTORY> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<CHANGEHISTORY> _changehistories = new  List<CHANGEHISTORY>();
            CHANGEHISTORY _changehistory;
            
            while (rdr.Read())
            {
   				_changehistory = new CHANGEHISTORY();
				_changehistory.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_changehistory.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PRIORSTATEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PRIORSTATEID")].ToString()))
							_changehistory.PRIORSTATEID = int.Parse(rdr["PRIORSTATEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("NEWSTATEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("NEWSTATEID")].ToString()))
							_changehistory.NEWSTATEID = int.Parse(rdr["NEWSTATEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("STATECHANGEDATE")))
						_changehistory.STATECHANGEDATE=DateTime.Parse(rdr["STATECHANGEDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REQUESTORID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("REQUESTORID")].ToString()))
							_changehistory.REQUESTORID = int.Parse(rdr["REQUESTORID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("WORKFLOWID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("WORKFLOWID")].ToString()))
							_changehistory.WORKFLOWID = int.Parse(rdr["WORKFLOWID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("REMARKS")))
						_changehistory.REMARKS = rdr["REMARKS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCETYPE")))
						_changehistory.SOURCETYPE = rdr["SOURCETYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCECODE")))
						_changehistory.SOURCECODE = rdr["SOURCECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCEREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SOURCEREV")].ToString()))
							_changehistory.SOURCEREV = int.Parse(rdr["SOURCEREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_changehistory.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_changehistory.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_changehistory.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_changehistory.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_changehistory.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_changehistory.SuspendNotifications = false;
				_changehistories.Add(_changehistory);
            }
            rdr.Close();           
            return  _changehistories;             
        }

        #endregion
    }
}
