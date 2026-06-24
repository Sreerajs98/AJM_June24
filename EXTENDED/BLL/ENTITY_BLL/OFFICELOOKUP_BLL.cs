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
    public partial class OFFICELOOKUP_BLL 
    {
        public List<OFFICELOOKUP> GetRegionalOffices()
        {
            return DAL.Select_OfficeLookup(AJM.Utils.OfficeTypes.Regional_Office.ToString());
        }

        public List<OFFICELOOKUP> GetSalesOffices()
        {
            return DAL.Select_OfficeLookup(AJM.Utils.OfficeTypes.Sales_Office.ToString());
        }
                   
    }
}