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
    public partial class BUILDING_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<BUILDING> Select_All()
        {
            string query = "Select * from  Buildings Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public BUILDING SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public BUILDING SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Buildings where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<BUILDING> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<BUILDING> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<BUILDING> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<BUILDING> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<BUILDING> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<BUILDING> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<BUILDING> lst = null;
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
        
        private List<BUILDING> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<BUILDING> _buildings = new  List<BUILDING>();
            BUILDING _building;
            
            while (rdr.Read())
            {
   				_building = new BUILDING();
				_building.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_building.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBCODE")))
						_building.JOBCODE = rdr["JOBCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("JOBREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("JOBREV")].ToString()))
							_building.JOBREV = int.Parse(rdr["JOBREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGNUMBER")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BUILDINGNUMBER")].ToString()))
							_building.BUILDINGNUMBER = int.Parse(rdr["BUILDINGNUMBER"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGCODE")))
						_building.BUILDINGCODE = rdr["BUILDINGCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGDETAILS")))
						_building.BUILDINGDETAILS = rdr["BUILDINGDETAILS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SITEINFO")))
						_building.SITEINFO = rdr["SITEINFO"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("QUANTITY")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("QUANTITY")].ToString()))
							_building.QUANTITY = int.Parse(rdr["QUANTITY"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGREVISION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BUILDINGREVISION")].ToString()))
							_building.BUILDINGREVISION = int.Parse(rdr["BUILDINGREVISION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ESTIMATEDWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["ESTIMATEDWEIGHT"].ToString()))
							_building.ESTIMATEDWEIGHT = Decimal.Parse(rdr["ESTIMATEDWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BOMWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["BOMWEIGHT"].ToString()))
							_building.BOMWEIGHT = Decimal.Parse(rdr["BOMWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("SHIPPEDWEIGHT")))
						if(!String.IsNullOrEmpty(rdr["SHIPPEDWEIGHT"].ToString()))
							_building.SHIPPEDWEIGHT = Decimal.Parse(rdr["SHIPPEDWEIGHT"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("BUILDINGSTATUS")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("BUILDINGSTATUS")].ToString()))
							_building.BUILDINGSTATUS = int.Parse(rdr["BUILDINGSTATUS"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISOUTSOURCED")))
						_building.ISOUTSOURCED = ( rdr["ISOUTSOURCED"].ToString()== "1" || rdr["ISOUTSOURCED"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("PROCESSINGSTATUS")))
						_building.PROCESSINGSTATUS = rdr["PROCESSINGSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("REVISIONSTATUS")))
						_building.REVISIONSTATUS = rdr["REVISIONSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("IDENTICALTOBDGID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("IDENTICALTOBDGID")].ToString()))
							_building.IDENTICALTOBDGID = int.Parse(rdr["IDENTICALTOBDGID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_building.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_building.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_building.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_building.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_building.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_building.SuspendNotifications = false;
				_buildings.Add(_building);
            }
            rdr.Close();           
            return  _buildings;             
        }

        #endregion
    }
}
