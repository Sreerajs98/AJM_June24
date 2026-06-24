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
    public partial class EMAILGROUPPARTICIPANT_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        public List<EMAILGROUPPARTICIPANT> SelectByFK_EmailGroupId(int? inpEmailGroupId)
        {
            string query = "Select * from EmailGroupParticipants where EmailGroupId = @inpEmailGroupId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpEmailGroupId",inpEmailGroupId);
			ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd,DAL_MGR.CommonSession);
        }
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<EMAILGROUPPARTICIPANT> Select_All()
        {
            string query = "Select * from  EmailGroupParticipants Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public EMAILGROUPPARTICIPANT SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public EMAILGROUPPARTICIPANT SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from EmailGroupParticipants where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<EMAILGROUPPARTICIPANT> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<EMAILGROUPPARTICIPANT> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<EMAILGROUPPARTICIPANT> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<EMAILGROUPPARTICIPANT> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<EMAILGROUPPARTICIPANT> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<EMAILGROUPPARTICIPANT> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<EMAILGROUPPARTICIPANT> lst = null;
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
        
        private List<EMAILGROUPPARTICIPANT> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<EMAILGROUPPARTICIPANT> _emailgroupparticipants = new  List<EMAILGROUPPARTICIPANT>();
            EMAILGROUPPARTICIPANT _emailgroupparticipant;
            
            while (rdr.Read())
            {
   				_emailgroupparticipant = new EMAILGROUPPARTICIPANT();
				_emailgroupparticipant.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_emailgroupparticipant.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILADDRESS")))
						_emailgroupparticipant.EMAILADDRESS = rdr["EMAILADDRESS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DISPLAYNAME")))
						_emailgroupparticipant.DISPLAYNAME = rdr["DISPLAYNAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DELIVERYTYPE")))
						_emailgroupparticipant.DELIVERYTYPE = rdr["DELIVERYTYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_emailgroupparticipant.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;
					if(!rdr.IsDBNull(rdr.GetOrdinal("EMAILGROUPID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("EMAILGROUPID")].ToString()))
							_emailgroupparticipant.EMAILGROUPID = int.Parse(rdr["EMAILGROUPID"].ToString());

				_emailgroupparticipant.SuspendNotifications = false;
				_emailgroupparticipants.Add(_emailgroupparticipant);
            }
            rdr.Close();           
            return  _emailgroupparticipants;             
        }

        #endregion
    }
}
