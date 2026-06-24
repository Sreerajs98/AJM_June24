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
    public partial class BUILDINGPMDINFO_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public BUILDINGPMDINFO SelectActive_ByBuildingCode(string BuildingCode)
        {
            string query = @"  Select * from BuildingPMDInfo 
                                where BuildingCode = @BuildingCode 
                                  and IsActive = 1";

            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@BuildingCode", BuildingCode);
            List<BUILDINGPMDINFO> _recs = SelectByCommand(cmd);
            if (_recs.Count > 0)
                return _recs[0];
            else
                return null;
        }   
       
        #endregion       
       
    }
}
