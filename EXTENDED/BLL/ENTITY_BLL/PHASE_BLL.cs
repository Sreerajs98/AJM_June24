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
    public partial class PHASE_BLL 
    {
        public PHASE SaveNewPhase(PHASE ph)
        {
            int? RowsAffected = 0;
            DAL_MGR transSession = DAL_MGR.NewSession;
            try
            {
                transSession.BeginTrans();

                ph.CurrentState = RECORDSTATE.Record_Added;
                ph.CREATEDBY = AppSession.CurrentUser.NAME;
                ph.CREATEDDATE = DateTime.Now;
                RowsAffected += PHASE_BLL.MyBLL.Save(ph, transSession);

                ph = PHASE_BLL.MyBLL.DAL.SelectBy_PK(ph.ID, transSession);

                var phaseEngInfo = Generate_PhaseEngDetails(ph.PHASECODE, ph.PHASEREVISION);
                RowsAffected += PHASEENGINFO_BLL.MyBLL.Save(phaseEngInfo, transSession);

                var phaseFinInfo = Generate_PhaseFinDetails(ph.PHASECODE, ph.PHASEREVISION);
                RowsAffected += PHASEFININFO_BLL.MyBLL.Save(phaseFinInfo, transSession);

                var phasePMDInfo = Generate_PhasePMDDetails(ph.PHASECODE, ph.PHASEREVISION);
                RowsAffected += PHASEPMDINFO_BLL.MyBLL.Save(phasePMDInfo, transSession);

                var phasePPDInfo = Generate_PhasePPDDetails(ph.PHASECODE, ph.PHASEREVISION);
                RowsAffected += PHASEPPDINFO_BLL.MyBLL.Save(phasePPDInfo, transSession);

                var phaseShpInfo = Generate_PhaseSHPDetails(ph.PHASECODE, ph.PHASEREVISION);
                RowsAffected += PHASESHPINFO_BLL.MyBLL.Save(phaseShpInfo, transSession);

                if (ph.ISOUTSOURCED == true)
                    EMAILGROUP_BLL.MyBLL.NotifyEmailGroup(12, "Outsourced Phase : " + ph.PHASECODE);

                ACTIVITYPLAN pln = ACTIVITYPLAN_BLL.Generate_JIE_ActivityPlan(ph);
                RowsAffected += ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(ph,pln,false, transSession);
                
                transSession.Commit();
            }
            catch (Exception ee)
            {
                transSession.Rollback();
                throw ee;
            }
            return ph;
        }

      

        private static PHASEENGINFO Generate_PhaseEngDetails(string PhaseCode, int? PhaseRev)
        {
            PHASEENGINFO phaseEng = new PHASEENGINFO();
            phaseEng.PHASECODE = PhaseCode;
            phaseEng.PHASEENGREV = PhaseRev;
            phaseEng.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            phaseEng.CREATEDDATE = DateTime.Now;
            phaseEng.ISACTIVE = true;
            phaseEng.CurrentState = RECORDSTATE.Record_Added;
            return phaseEng;
        }

        public static PHASEFININFO Generate_PhaseFinDetails(string PhaseCode, int? PhaseRev)
        {
            PHASEFININFO phaseFin = new PHASEFININFO();
            phaseFin.PHASECODE = PhaseCode;
            phaseFin.PHASEFINREV = PhaseRev;
            phaseFin.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            phaseFin.CREATEDDATE = DateTime.Now;
            phaseFin.ISACTIVE = true;
            phaseFin.CurrentState = RECORDSTATE.Record_Added;
            return phaseFin;
        }

        private static PHASEPMDINFO Generate_PhasePMDDetails(string PhaseCode, int? PhaseRev)
        {
            PHASEPMDINFO phasePMD = new PHASEPMDINFO();
            phasePMD.PHASECODE = PhaseCode;
            phasePMD.PHASEPMDREV = PhaseRev;
            phasePMD.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            phasePMD.CREATEDDATE = DateTime.Now;
            phasePMD.ISACTIVE = true;
            phasePMD.CurrentState = RECORDSTATE.Record_Added;
            return phasePMD;
        }
        private static PHASEPPDINFO Generate_PhasePPDDetails(string PhaseCode, int? PhaseRev)
        {
            PHASEPPDINFO phasePPD = new PHASEPPDINFO();
            phasePPD.PHASECODE = PhaseCode;
            phasePPD.PHASEPPDREV = PhaseRev;
            phasePPD.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            phasePPD.CREATEDDATE = DateTime.Now;
            phasePPD.ISACTIVE = true;
            phasePPD.CurrentState = RECORDSTATE.Record_Added;
            return phasePPD;
        }
        private static PHASESHPINFO Generate_PhaseSHPDetails(string PhaseCode, int? PhaseRev)
        {
            PHASESHPINFO phasePMD = new PHASESHPINFO();
            phasePMD.PHASECODE = PhaseCode;
            phasePMD.PHASESHPREV = PhaseRev;
            phasePMD.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            phasePMD.CREATEDDATE = DateTime.Now;
            phasePMD.ISACTIVE = true;
            phasePMD.CurrentState = RECORDSTATE.Record_Added;
            return phasePMD;
        }
    }
}