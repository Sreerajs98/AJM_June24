/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using Securities.BLL;
using AJM.Utils;

namespace  AJM.BusinessLogicLayer
{   
    public partial class BUILDING_BLL 
    {
        //public int? GetNextBuildingSeqNo(string inpJobNumber)
        //{
        //   return DAL.Get_NextBuildingSeqNo(inpJobNumber);
        //}   

        public BUILDING SaveBuildingInfo(BUILDING bdg)
        {
            int RowsAffected = 0;
            DAL_MGR transSession = DAL_MGR.NewSession;
            try
            {
                transSession.BeginTrans();

                bdg.CurrentState = RECORDSTATE.Record_Added;
                RowsAffected += BUILDING_BLL.MyBLL.Save(bdg, transSession);

                bdg = BUILDING_BLL.MyBLL.DAL.SelectBy_PK(bdg.ID, transSession);             

                //if (bdg.ISOUTSOURCED)
                //    EMAILGROUP_BLL.MyBLL.NotifyEmailGroup(12, "Outsourced Phase : " + bdg.BUILDINGCODE);

                var pln = ACTIVITYPLAN_BLL.Generate_JIE_ActivityPlan(bdg);              
                ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(bdg, pln, false, transSession);

                //ACTIVITYPLAN pln = new ACTIVITYPLAN();
                //pln.CurrentState = RECORDSTATE.Record_Added;
                //pln.CREATEDBY = AppSession.CurrentUser.NAME;
                //pln.CREATEDDATE = DateTime.Now;
                //pln.ACTIVITYID = (int)Activities.JobEntry;
                //pln.ACTIONNAME = ActivityActions.Completed.ToString();
                //pln.ACTIONDATE = DateTime.Now;
                //pln.REVCIRCULATEDDATE = DateTime.Now;
                //pln.ACTIVITYREV = 0;
                //pln.INITIATINGDEPT = Departments.PMD.ToString();
                //pln.RECIPIENTDEPT = Departments.PMD.ToString();
                //pln.SOURCETYPE = SourceTypes.Phase.ToString();
                //pln.SOURCECODE = bdg.BUILDINGCODE;
                //pln.SOURCEREV = bdg.BUILDINGREVISION;
                //pln.PARENTID = null;
                //pln.ISACTIVE = true;
                //ACTIVITYPLAN_BLL.MyBLL.Save(pln, transSession);

                transSession.Commit();


            }
            catch (Exception ee)
            {
                transSession.Rollback();
                throw ee;
            }
            return bdg;
        }



    }
}