/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:30 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class PHASETYPE_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<PHASETYPE> Select_All()
        {
            string query = "Select * from  PhaseTypes Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public PHASETYPE SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public PHASETYPE SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from PhaseTypes where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<PHASETYPE> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<PHASETYPE> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<PHASETYPE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<PHASETYPE> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<PHASETYPE> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<PHASETYPE> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<PHASETYPE> lst = null;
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
        
        private List<PHASETYPE> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<PHASETYPE> _phasetypes = new  List<PHASETYPE>();
            PHASETYPE _phasetype;
            
            while (rdr.Read())
            {
   				_phasetype = new PHASETYPE();
				_phasetype.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_phasetype.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASETYPECODE")))
						_phasetype.PHASETYPECODE = rdr["PHASETYPECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASEDESC")))
						_phasetype.PHASEDESC = rdr["PHASEDESC"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("PHASERANGE")))
						_phasetype.PHASERANGE = rdr["PHASERANGE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("RANGESTART")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("RANGESTART")].ToString()))
							_phasetype.RANGESTART = int.Parse(rdr["RANGESTART"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("RANGEEND")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("RANGEEND")].ToString()))
							_phasetype.RANGEEND = int.Parse(rdr["RANGEEND"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_phasetype.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_phasetype.SuspendNotifications = false;
				_phasetypes.Add(_phasetype);
            }
            rdr.Close();           
            return  _phasetypes;             
        }

        #endregion
    }
}
