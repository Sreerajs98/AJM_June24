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
    public partial class JOBPPDINFO_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public JOBPPDINFO SelectActive_ByJobCode(string JobCode)
        {
            string query = @"  Select * from jobPPDInfo 
                                where JobCode = @inpJobCode 
                                  and IsActive = 1";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", JobCode);

            List<JOBPPDINFO> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return _recs[0];
            else
                return null;
        }   
       
        #endregion       
       
    }
}
