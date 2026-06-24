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
    public partial class PAYMENT_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<PAYMENT> Select_PhasePayments(string PhaseCode)
        {
            string query = @"Select * from  Payments where PhaseCode = @PhaseCode 
                              order by TransactionDate desc";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@PhaseCode", PhaseCode);
            return SelectByCommand(cmd);
          
        }
       
        #endregion       
       
    }
}
