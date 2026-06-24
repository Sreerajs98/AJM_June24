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
    public partial class JOBNORESERVATION_DAL : BASEDAL
    {         
        #region " Extended Functionalities."
        
        public bool IsJobNumberReserved(string JobPrefix, int? NextJobNo)
        {
            string query = "Select * from JobNoReservation where JobNumber = @inpNextJobNo and PrefixChar = @inpJobPrefix";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpNextJobNo", NextJobNo);
            cmd.Parameters.AddWithValue("@inpJobPrefix", JobPrefix);
            List<JOBNORESERVATION> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return true;
            else
                return false;        
        }
       
        #endregion       
       
    }
}
