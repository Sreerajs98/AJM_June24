/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/

using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;
using AJM.BusinessLogicLayer;

namespace AJM.Entities
{
    public partial class ATTACHMENT
    {
        public string DOCTYPENAME
        {
            get
            {
                if (DOCTYPEID != null)
                {
                    var doctypeName = DOCUMENTTYPE_BLL.MyBLL.DAL.SelectBy_PK(DOCTYPEID).TYPENAME.Replace(" ", "_");
                    return doctypeName;
                }
                else
                    return "";                
            }
        }
    }
}
