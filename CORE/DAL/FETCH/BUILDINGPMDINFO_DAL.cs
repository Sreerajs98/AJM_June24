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
    public partial class BUILDINGPMDINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<BUILDINGPMDINFO> Select_All()
        {
            string query = "Select * from  BuildingPMDInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public BUILDINGPMDINFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public BUILDINGPMDINFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from BuildingPMDInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<BUILDINGPMDINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<BUILDINGPMDINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<BUILDINGPMDINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<BUILDINGPMDINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<BUILDINGPMDINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<BUILDINGPMDINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<BUILDINGPMDINFO> lst = null;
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
        
        private List<BUILDINGPMDINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<BUILDINGPMDINFO> _buildingpmdinfos = new  List<BUILDINGPMDINFO>();
            BUILDINGPMDINFO _buildingpmdinfo;
            
            while (rdr.Read())
            {
   				_buildingpmdinfo = new BUILDINGPMDINFO();
				_buildingpmdinfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_buildingpmdinfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGPMDNOTES")))
						_buildingpmdinfo.BUILDINGPMDNOTES = rdr["BUILDINGPMDNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGCODE")))
						_buildingpmdinfo.BUILDINGCODE = rdr["BUILDINGCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGENGREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BUILDINGENGREV")].ToString()))
							_buildingpmdinfo.BUILDINGENGREV = int.Parse(rdr["BUILDINGENGREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_buildingpmdinfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_buildingpmdinfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_buildingpmdinfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_buildingpmdinfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_buildingpmdinfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_buildingpmdinfo.SuspendNotifications = false;
				_buildingpmdinfos.Add(_buildingpmdinfo);
            }
            rdr.Close();           
            return  _buildingpmdinfos;             
        }

        #endregion
    }
}
