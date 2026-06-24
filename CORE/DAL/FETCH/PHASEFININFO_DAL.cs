/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:29 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PHASEFININFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PHASEFININFO> Select_All()
        {
            string query = "Select * from  PhaseFinInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PHASEFININFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PHASEFININFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from PhaseFinInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PHASEFININFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PHASEFININFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PHASEFININFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PHASEFININFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PHASEFININFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PHASEFININFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PHASEFININFO> lst = null;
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
        
        private List<PHASEFININFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PHASEFININFO> _phasefininfos = new  List<PHASEFININFO>();
            PHASEFININFO _phasefininfo;
            
            while (rdr.Read())
            {
   				_phasefininfo = new PHASEFININFO();
				_phasefininfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_phasefininfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PC_REQUESTEDDATE")))
						_phasefininfo.PC_REQUESTEDDATE=DateTime.Parse(rdr["PC_REQUESTEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PC_GIVENDATE")))
						_phasefininfo.PC_GIVENDATE=DateTime.Parse(rdr["PC_GIVENDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SC_REQUESTEDDATE")))
						_phasefininfo.SC_REQUESTEDDATE=DateTime.Parse(rdr["SC_REQUESTEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SC_GIVENDATE")))
						_phasefininfo.SC_GIVENDATE=DateTime.Parse(rdr["SC_GIVENDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("LASTSHIPDATE")))
						_phasefininfo.LASTSHIPDATE=DateTime.Parse(rdr["LASTSHIPDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEFINNOTES")))
						_phasefininfo.PHASEFINNOTES = rdr["PHASEFINNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASECODE")))
						_phasefininfo.PHASECODE = rdr["PHASECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEFINREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASEFINREV")].ToString()))
							_phasefininfo.PHASEFINREV = int.Parse(rdr["PHASEFINREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_phasefininfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_phasefininfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_phasefininfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_phasefininfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_phasefininfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_phasefininfo.SuspendNotifications = false;
				_phasefininfos.Add(_phasefininfo);
            }
            rdr.Close();           
            return  _phasefininfos;             
        }

        #endregion
    }
}
