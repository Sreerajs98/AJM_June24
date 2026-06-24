/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using System.Linq;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PHASETYPE_BLL 
    {
        public  List<PHASETYPE> SelectAllPhaseTypes()
        {
            return DAL.Select_All().OrderBy(i => i.RANGESTART).ToList();          
        }       
    }
}