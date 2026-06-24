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
    public partial class BUILDINGENGINFO_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<BUILDINGENGINFO> Select_All()
        {
            string query = "Select * from  BuildingENGInfo Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public BUILDINGENGINFO SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public BUILDINGENGINFO SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from BuildingENGInfo where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<BUILDINGENGINFO> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<BUILDINGENGINFO> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<BUILDINGENGINFO> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<BUILDINGENGINFO> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<BUILDINGENGINFO> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<BUILDINGENGINFO> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<BUILDINGENGINFO> lst = null;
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
        
        private List<BUILDINGENGINFO> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<BUILDINGENGINFO> _buildingenginfos = new  List<BUILDINGENGINFO>();
            BUILDINGENGINFO _buildingenginfo;
            
            while (rdr.Read())
            {
   				_buildingenginfo = new BUILDINGENGINFO();
				_buildingenginfo.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_buildingenginfo.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGENGNOTES")))
						_buildingenginfo.BUILDINGENGNOTES = rdr["BUILDINGENGNOTES"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGCODE")))
						_buildingenginfo.BUILDINGCODE = rdr["BUILDINGCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGENGREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BUILDINGENGREV")].ToString()))
							_buildingenginfo.BUILDINGENGREV = int.Parse(rdr["BUILDINGENGREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_buildingenginfo.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_buildingenginfo.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_buildingenginfo.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_buildingenginfo.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_buildingenginfo.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_buildingenginfo.SuspendNotifications = false;
				_buildingenginfos.Add(_buildingenginfo);
            }
            rdr.Close();           
            return  _buildingenginfos;             
        }

        #endregion
    }
}
