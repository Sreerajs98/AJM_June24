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
    public partial class ITEM_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<ITEM> SelectByFK_PhaseId(int? inpPhaseId)
        {
            string query = "Select * from Items where PhaseId = @inpPhaseId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseId",inpPhaseId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ITEM> Select_All()
        {
            string query = "Select * from  Items Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ITEM SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public ITEM SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Items where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<ITEM> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ITEM> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ITEM> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ITEM> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ITEM> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ITEM> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ITEM> lst = null;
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
        
        private List<ITEM> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ITEM> _items = new  List<ITEM>();
            ITEM _item;
            
            while (rdr.Read())
            {
   				_item = new ITEM();
				_item.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_item.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ITEMSCODE")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ITEMSCODE")].ToString()))
							_item.ITEMSCODE = int.Parse(rdr["ITEMSCODE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ITEMDESC")))
						_item.ITEMDESC = rdr["ITEMDESC"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UOMID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("UOMID")].ToString()))
							_item.UOMID = int.Parse(rdr["UOMID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CATEGORYID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("CATEGORYID")].ToString()))
							_item.CATEGORYID = int.Parse(rdr["CATEGORYID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("PHASEID")].ToString()))
							_item.PHASEID = int.Parse(rdr["PHASEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_item.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_item.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_item.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_item.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_item.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_item.SuspendNotifications = false;
				_items.Add(_item);
            }
            rdr.Close();           
            return  _items;             
        }

        #endregion
    }
}
