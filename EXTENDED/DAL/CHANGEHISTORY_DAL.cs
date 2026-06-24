/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:21 AM
--------------------------------------------------*/
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class CHANGEHISTORY_DAL : BASEDAL
    {
        public List<CHANGEHISTORY> Select_PhasesChangeHistory(string BuildingCode)
        {
            string query = @"   SELECT *
                                  FROM [PimProd].[dbo].[ChangeHistory]
                                 WHERE SourceCode LIKE '"+BuildingCode+"%'";
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }
    }
}
