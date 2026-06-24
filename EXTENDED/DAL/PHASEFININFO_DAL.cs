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
    public partial class PHASEFININFO_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public PHASEFININFO SelectBy_PhaseCode(string PhaseCode)
        {
            string query = @"  Select * from PhaseFinInfo 
                                where PhaseCode = @inpPhaseCode                                   
                                  and IsActive = 1";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseCode", PhaseCode);            
            List<PHASEFININFO> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return _recs[0];
            else
                return null;
        }
        public PHASEFININFO SelectBy_PhaseCode(string PhaseCode, int? Rev)
        {
            return SelectBy_PhaseCode(PhaseCode, Rev, DAL_MGR.CommonSession);
        }
        public PHASEFININFO SelectBy_PhaseCode(string PhaseCode, int? Rev, DAL_MGR session)
        {
            string query = @"  Select * from PhaseFinInfo 
                                where PhaseCode = @inpPhaseCode 
                                  and PhaseFinRev = @inpRev";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@inpPhaseCode", PhaseCode);
            cmd.Parameters.AddWithValue("@inpRev", Rev);
            List<PHASEFININFO> _recs = SelectByCommand(cmd, session);
            if (_recs.Count > 0)
                return _recs[0];
            else
                return null;
        }         
       
        #endregion       
       
    }
}
