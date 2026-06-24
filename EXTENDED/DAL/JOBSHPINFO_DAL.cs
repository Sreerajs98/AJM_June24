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
    public partial class JOBSHPINFO_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public JOBSHPINFO SelectActive_ByJobCode(string JobCode)
        {
            string query = @"  Select * from jobShpInfo 
                                where JobCode = @inpJobCode 
                                  and IsActive = 1";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", JobCode);

            List<JOBSHPINFO> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return _recs[0];
            else
                return null;
        }   
       
        #endregion       
       
    }
}
