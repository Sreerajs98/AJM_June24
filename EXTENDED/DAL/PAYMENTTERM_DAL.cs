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
    public partial class PAYMENTTERM_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<PAYMENTTERM> SelectByFK_JobCode(string inpJobCode)
        {
            string query = "Select * from paymentterms where JobCode = @inpJobCode and IsActive = 1";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpJobCode", inpJobCode);
            ValidateParameters(cmd.Parameters);
            return SelectByCommand(cmd, DAL_MGR.CommonSession);
        }

        #endregion       
       
    }
}
