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
    public partial class INQUIRY_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        private int? GetLastUsedQuoteNumber()
        {
            string query = @"GetLastUsedQuoteNumber";
            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QuoteYear", int.Parse(DateTime.Now.ToString("yy")));
                return int.Parse(MISC_DAL.GetByExecuteScaler(cmd).ToString());
            }
            
        }
         public string GetNextHOQCode(string AreaPrefix)
        {
            string query = @"    SELECT CONCAT (@AreaPrefix
							                    ,'-'
							                    ,Format(getDate(), 'yy')
							                    ,'-'
							                    ,Right('0000' + CONCAT (
									                    @NextHoqNo
									                    ,''
									                    ), 5)
							)";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Parameters.AddWithValue("@AreaPrefix", AreaPrefix);
                cmd.Parameters.AddWithValue("@NextHoqNo", (GetLastUsedQuoteNumber()+1));
                string HOQCode = MISC_DAL.GetByExecuteScaler(cmd).ToString();
                return HOQCode;
            }
        }

        public List<INQUIRY> Get_UnConvertedInquiries()
         {
             string query = @"  SELECT *
                                FROM Inquiries inq
                                WHERE inq.HOQCode NOT IN (
		                                SELECT HOQCode
		                                FROM Inquiries
		                                WHERE (ConvertedToJobCode IS Not NULL and ConvertedToJobCode != '') 
		                                )";
             SqlCommand cmd = new SqlCommand(query);
             List<INQUIRY> _recs = SelectByCommand(cmd);
             return _recs;
         }
        
        public INQUIRY Get_ActiveInquiry(int HoqNumber)
        {
            string query = "Select * from Inquiries where HOQ_Number = @inpHoqNumber and IsActive =1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpHoqNumber", @HoqNumber);

            List<INQUIRY> _recs = SelectByCommand(cmd);
            if (_recs.Count == 1)
                return _recs[0];
            else
                if (_recs.Count > 1)
                    throw new ApplicationException("Morethan one Inquiry found against HoqCode.");
                else
                    throw new ApplicationException("Morethan one Inquiry found against HoqCode.");
        }
        public List<INQUIRY> Get_ActiveInquiries()
        {
            string query = "Select * from Inquiries where IsActive =1";
            SqlCommand cmd = new SqlCommand(query);
            List<INQUIRY> _recs = SelectByCommand(cmd);
            return _recs;
        }

        public List<INQUIRY> Get_StatusBasedInquiries(string latestStatus)
        {
            string query = "Select * from Inquiries where InquiryStatus = @inplatestStatus and IsActive =1 ";
            SqlCommand cmd = new SqlCommand(query);            
            cmd.Parameters.AddWithValue("@inplatestStatus", latestStatus);
            List<INQUIRY> _recs = SelectByCommand(cmd);
            return _recs;
        }
        public int GetNextInquiryRevision(int HoqNumber, int year)
        {
            string sql = "Select Max(QuoteRevision) from Inquiries where HOQ_Number =" + HoqNumber + " and QuoteYear = "+year;
            object result = MISC_DAL.GetByExecuteScaler(sql);
            if (result != null)
                return int.Parse(result.ToString()) + 1;
            else
                throw new ApplicationException("HOQ number not present");
        }
       
        #endregion       
       
    }
}
