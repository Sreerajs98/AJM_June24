/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class ATTACHMENT_DAL : BASEDAL
    {

        public List<ATTACHMENT> Select_InquiryAttachments(string SourceCode, int? SourceRev)
        {
            string query = @"   SELECT *
                                FROM Attachments
                                WHERE SourceCode = @inpSourceCode and SourceRev <=  @inpSourceRev                             
                                ORDER BY 1 DESC";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpSourceCode", SourceCode);
            cmd.Parameters.AddWithValue("@inpSourceRev", SourceRev);
            List<ATTACHMENT> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }

        public List<ATTACHMENT> Select_InquiryAttachments(string SourceCode, int SourceRev)
        {
            string query = @"   SELECT *
                                FROM Attachments
                                WHERE SourceCode = @inpSourceCode
	                                AND SourceRev <= @inpSourceRev
                                ORDER BY 1 DESC";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpSourceCode", SourceCode);
            cmd.Parameters.AddWithValue("@inpSourceRev", SourceRev);

            List<ATTACHMENT> _recs = SelectByCommand(cmd, DAL_MGR.CommonSession);
            return _recs;
        }

    }
}
