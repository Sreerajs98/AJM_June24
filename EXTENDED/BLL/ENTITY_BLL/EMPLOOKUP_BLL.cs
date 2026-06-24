/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class EMPLOOKUP_BLL 
    {
        public List<EMPLOOKUP> GetSalesManagers()
        {
            return DAL.Select_EMPLookup(AJM.Utils.EmpTypes.SalesManager.ToString());
        }

        public List<EMPLOOKUP> GetSalesEngineers()
        {
            return DAL.Select_EMPLookup(AJM.Utils.EmpTypes.SaleEngineer.ToString());
        }
        public List<EMPLOOKUP> GetEstEngineers()
        {
            return DAL.Select_EMPLookup(AJM.Utils.EmpTypes.EstimationEngineer.ToString());
        }
        public List<EMPLOOKUP> GetPMDEngineers()
        {
            return DAL.Select_EMPLookup(AJM.Utils.EmpTypes.PMDEngineer.ToString());
        }
        public string GetPMEngEmail(string JobCode)
        {
            return DAL.Get_PM_EngineerEmail(JobCode);
        }                   
    }
}