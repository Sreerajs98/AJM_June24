/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities;

namespace Securities.DataAccessLogic
{
    public partial class ROLERIGHT_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<ROLERIGHT> SelectByFK_Rightid(int? inpRIGHTID)
        {
            string query = "Select * from XXS_ROLERIGHTS where RIGHTID = @inpRIGHTID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpRIGHTID",inpRIGHTID);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        public List<ROLERIGHT> SelectByFK_Roleid(int? inpROLEID)
        {
            string query = "Select * from XXS_ROLERIGHTS where ROLEID = @inpROLEID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpROLEID",inpROLEID);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ROLERIGHT> Select_All()
        {
            string query = "Select * from  XXS_ROLERIGHTS Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ROLERIGHT SelectBy_PK(int? inpID)
        {
            return SelectBy_PK(inpID , DAL_MGR.CommonSession);
        }       
        public ROLERIGHT SelectBy_PK(int? inpID,DAL_MGR commonSession)
        {
            string query = "Select * from XXS_ROLERIGHTS where ID = @inpID";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpID",inpID);
			           
            List<ROLERIGHT> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ROLERIGHT> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ROLERIGHT> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ROLERIGHT> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ROLERIGHT> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ROLERIGHT> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ROLERIGHT> lst = null;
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
        
        private List<ROLERIGHT> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ROLERIGHT> _rolerights = new  List<ROLERIGHT>();
            ROLERIGHT _roleright;
            
            while (rdr.Read())
            {
   				_roleright = new ROLERIGHT();
				_roleright.SuspendNotifications = true;
					if(!rdr.IsDBNull(0))
						if(!String.IsNullOrEmpty(rdr[0].ToString()))
							_roleright.ID = int.Parse(rdr[0].ToString());
					if(!rdr.IsDBNull(1))
						if(!String.IsNullOrEmpty(rdr[1].ToString()))
							_roleright.ROLEID = int.Parse(rdr[1].ToString());
					if(!rdr.IsDBNull(2))
						if(!String.IsNullOrEmpty(rdr[2].ToString()))
							_roleright.RIGHTID = int.Parse(rdr[2].ToString());
					if(!rdr.IsDBNull(3))
						_roleright.ASSIGNEDDATE= rdr.GetDateTime(3);
					if(!rdr.IsDBNull(4))
						_roleright.ISACTIVE = (rdr[4].ToString()=="Y")?true:false;
					if(!rdr.IsDBNull(5))
						_roleright.REMARKS = rdr[5].ToString();

				_roleright.SuspendNotifications = false;
				_rolerights.Add(_roleright);
            }
            rdr.Close();           
            return  _rolerights;             
        }

        #endregion
    }
}
