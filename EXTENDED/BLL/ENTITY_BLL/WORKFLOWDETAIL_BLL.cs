/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
namespace  AJM.BusinessLogicLayer
{                          
    public partial class WORKFLOWDETAIL_BLL 
    {
        public int? GetNextApprovalOrder(int? workflowId)
        {
            List<WORKFLOWDETAIL> wfdtls = MyBLL.DAL.SelectByFK_WorkflowId(workflowId);
            if (wfdtls.Count == 0)
                return 1;
            else
                return wfdtls.Max(x => x.APPROVALORDER) + 1;
        }
    }
}