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
    public partial class PARTY_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<PARTY> Select_PhaseSubContractors(string JobCode)
        {
            string query = @" SELECT *
                                FROM Parties subcnt
                               WHERE subcnt.Id IN (
		                                SELECT ph.SubContractorId
		                                FROM phases ph
		                                WHERE ph.PhaseCode LIKE '"+JobCode+@"%'
			                                AND ph.IsActive = 1
			                                )";
            SqlCommand cmd = new SqlCommand(query);
            List<PARTY> _recs = SelectByCommand(cmd);
            return _recs;
        }   
       
        #endregion       
       
    }
}
