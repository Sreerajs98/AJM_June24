/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/

using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class WORKFLOWTRAN : BASEENTITY
    {
        public string PHASECODES
        {
            get
            {
                string phases = "";
                if(this.REQID != null)
                {
                    var reqDtls = REQUESTDETAIL_DAL.Singleton_Instance.SelectByFK_RequestId(this.REQID);
                   
                    bool isfirst = true;
                    foreach(REQUESTDETAIL reqDtl in reqDtls)
                    {
                        if(!isfirst)
                            phases +=" , ";
                        phases += reqDtl.TARGETPHASECODE;
                        isfirst = false;
                    }                   
                }
                return phases;
            }
        }

    }
}




