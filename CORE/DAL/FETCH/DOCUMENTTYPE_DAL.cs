/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:22 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class DOCUMENTTYPE_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<DOCUMENTTYPE> Select_All()
        {
            string query = "Select * from  DocumentTypes Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public DOCUMENTTYPE SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public DOCUMENTTYPE SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from DocumentTypes where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<DOCUMENTTYPE> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<DOCUMENTTYPE> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<DOCUMENTTYPE> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<DOCUMENTTYPE> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<DOCUMENTTYPE> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<DOCUMENTTYPE> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<DOCUMENTTYPE> lst = null;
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
        
        private List<DOCUMENTTYPE> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<DOCUMENTTYPE> _documenttypes = new  List<DOCUMENTTYPE>();
            DOCUMENTTYPE _documenttype;
            
            while (rdr.Read())
            {
   				_documenttype = new DOCUMENTTYPE();
				_documenttype.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_documenttype.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("TYPENAME")))
						_documenttype.TYPENAME = rdr["TYPENAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DESCRIPTION")))
						_documenttype.DESCRIPTION = rdr["DESCRIPTION"].ToString();

				_documenttype.SuspendNotifications = false;
				_documenttypes.Add(_documenttype);
            }
            rdr.Close();           
            return  _documenttypes;             
        }

        #endregion
    }
}
