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
    public partial class PHASEPMDINFO_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public PHASEPMDINFO SelectBy_PhaseCode(string PhaseCode)
        {
            string query = @"  Select * from PhasePMDInfo 
                                where PhaseCode = @inpPhaseCode 
                                  and IsActive = 1";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseCode", PhaseCode);

            List<PHASEPMDINFO> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return _recs[0];
            else
                return null;
        }   
       
       
        #endregion       
       
    }
}
