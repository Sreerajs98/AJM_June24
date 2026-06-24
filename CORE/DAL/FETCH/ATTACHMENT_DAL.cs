/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:20 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ATTACHMENT_DAL : BASEDAL
    {         
              
        #region "Select By Foriegn Keys"
        
        
        #endregion   
        
        #region "Other Selection Methods "
        
        public  List<ATTACHMENT> Select_All()
        {
            string query = "Select * from  Attachments Order by 1";            
            return SelectByQuery(query,DAL_MGR.CommonSession);
        }       
        public ATTACHMENT SelectBy_PK(int? inpId)
        {
            return SelectBy_PK(inpId , DAL_MGR.CommonSession);
        }       
        public ATTACHMENT SelectBy_PK(int? inpId,DAL_MGR commonSession)
        {
            string query = "Select * from Attachments where Id = @inpId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpId",inpId);
			           
            List<ATTACHMENT> _recs = SelectByCommand(cmd, commonSession);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");                
            }        
        }   
        public List<ATTACHMENT> SelectByCommand(SqlCommand cmd)
        {
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }
        public List<ATTACHMENT> SelectByCommand(SqlCommand cmd, DAL_MGR session)
        {
            return SafeExtractReader(cmd, session);          
        }              
         
        public List<ATTACHMENT> SelectByQuery(string QueryString)
        {
            return SelectByQuery(QueryString, DAL_MGR.CommonSession);
        }
        public List<ATTACHMENT> SelectByQuery(string QueryString, DAL_MGR session)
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

        private List<ATTACHMENT> SafeExtractReader(SqlCommand cmd, DAL_MGR session)
        {
            List<ATTACHMENT> lst = null;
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
        
        private List<ATTACHMENT> Extract_Reader(SqlCommand cmd)
        {
            SqlDataReader rdr = cmd.ExecuteReader();
            List<ATTACHMENT> _attachments = new  List<ATTACHMENT>();
            ATTACHMENT _attachment;
            
            while (rdr.Read())
            {
   				_attachment = new ATTACHMENT();
				_attachment.SuspendNotifications = true;
					if(!rdr.IsDBNull(rdr.GetOrdinal("ID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("ID")].ToString()))
							_attachment.ID = int.Parse(rdr["ID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("CAPTION")))
						_attachment.CAPTION = rdr["CAPTION"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DESCRIPTION")))
						_attachment.DESCRIPTION = rdr["DESCRIPTION"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DOCTYPEID")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("DOCTYPEID")].ToString()))
							_attachment.DOCTYPEID = int.Parse(rdr["DOCTYPEID"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ORIGIONALFILENAME")))
						_attachment.ORIGIONALFILENAME = rdr["ORIGIONALFILENAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("GENERATEDFILENAME")))
						_attachment.GENERATEDFILENAME = rdr["GENERATEDFILENAME"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DESTINPATHRELATIVE")))
						_attachment.DESTINPATHRELATIVE = rdr["DESTINPATHRELATIVE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("DOCVERSION")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("DOCVERSION")].ToString()))
							_attachment.DOCVERSION = int.Parse(rdr["DOCVERSION"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("DOCSTATUS")))
						_attachment.DOCSTATUS = rdr["DOCSTATUS"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCETYPE")))
						_attachment.SOURCETYPE = rdr["SOURCETYPE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCECODE")))
						_attachment.SOURCECODE = rdr["SOURCECODE"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("SOURCEREV")))
						if(!String.IsNullOrEmpty(rdr[rdr.GetOrdinal("SOURCEREV")].ToString()))
							_attachment.SOURCEREV = int.Parse(rdr["SOURCEREV"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ATTRIBUTE1")))
						_attachment.ATTRIBUTE1 = rdr["ATTRIBUTE1"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("ATTRIBUTE2")))
						_attachment.ATTRIBUTE2 = rdr["ATTRIBUTE2"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDBY")))
						_attachment.CREATEDBY = rdr["CREATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDBY")))
						_attachment.UPDATEDBY = rdr["UPDATEDBY"].ToString();
					if(!rdr.IsDBNull(rdr.GetOrdinal("CREATEDDATE")))
						_attachment.CREATEDDATE=DateTime.Parse(rdr["CREATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("UPDATEDDATE")))
						_attachment.UPDATEDDATE=DateTime.Parse(rdr["UPDATEDDATE"].ToString());
					if(!rdr.IsDBNull(rdr.GetOrdinal("ISACTIVE")))
						_attachment.ISACTIVE = ( rdr["ISACTIVE"].ToString()== "1" || rdr["ISACTIVE"].ToString()== "True" )? true : false;

				_attachment.SuspendNotifications = false;
				_attachments.Add(_attachment);
            }
            rdr.Close();           
            return  _attachments;             
        }

        #endregion
    }
}
