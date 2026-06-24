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
    public partial class EMPLOOKUP_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public List<EMPLOOKUP> Select_EMPLookup(string EmpType)
        {
            string query = @"  SELECT *
                                FROM EmpLookups
                                where EmpType = '" + EmpType + @"'
                            ";
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }

        public string Get_PM_EngineerEmail(string jobCode)
        {
            string query = @" select usr.EMAIL from EmpLookups empLkp
                                left join XXS_Users usr on empLkp.UserId = usr.ID
                                where empLkp.Id = (select jb.PMDEngineerId from Jobs jb where jb.JobCode = '"+jobCode+"\')"; 
            var pmEngEmail = MISC_DAL.GetByExecuteScaler(query);
            if (pmEngEmail == null)
                throw new ApplicationException("PM Engineer is not having Email definition in AJM, please check and try again.");
            else
                return (!string.IsNullOrEmpty(pmEngEmail.ToString()) ? pmEngEmail.ToString() : "");
        }
        #endregion       
       
    }
}
