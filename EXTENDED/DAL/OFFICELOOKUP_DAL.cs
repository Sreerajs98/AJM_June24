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
    public partial class OFFICELOOKUP_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<OFFICELOOKUP> Select_OfficeLookup(string OfficeType)
        {
            string query = @"  SELECT *
                                FROM OfficeLookups
                                where OfficeType = '" + OfficeType + @"'
                            ";
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }
       
        #endregion       
       
    }
}
