/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 5/15/2026 10:02:23 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class MFGUNIT_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<MFGUNIT> Select_All()
        {
            string query = "Select * from  MfgUnits Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public MFGUNIT SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public MFGUNIT SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from MfgUnits where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<MFGUNIT> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<MFGUNIT> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<MFGUNIT> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<MFGUNIT> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<MFGUNIT> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<MFGUNIT> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<MFGUNIT> lst = null;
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
        
        private List<MFGUNIT> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<MFGUNIT> _mfgunits = new  List<MFGUNIT>();
            MFGUNIT _mfgunit;
            
            while (rdr.Read())
            {
   				_mfgunit = new MFGUNIT();
				_mfgunit.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_mfgunit.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("MFGUNITCODE")))
						_mfgunit.MFGUNITCODE = rdr["MFGUNITCODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DESCRIPTION")))
						_mfgunit.DESCRIPTION = rdr["DESCRIPTION"].ToString();

				_mfgunit.SuspendNotifications = false;
				_mfgunits.Add(_mfgunit);
            }
            rdr.Close();           
            return  _mfgunits;             
        }

        #endregion
    }
}
