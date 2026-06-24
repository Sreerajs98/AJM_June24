/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/
using System;
using AJM.Entities;
using AJM.UtilityClasses;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Utils;
using AJM.DataAccessLogic;
using System.Linq;

namespace  AJM.BusinessLogicLayer
{   
    public partial class STATUSCONFIG_BLL 
    {
        public List<STATUSCONFIG> Select_AllStatuses()
        {
            return DAL.Select_All();
        }
        public List<STATUSCONFIG> Select_AllActiveStatuses()
        {
            return DAL.Select_AllActiveStatuses();
        }
        public List<STATUSCONFIG> Select_AllActiveStatuses(bool OnlyUserSelectable)
        {
            return DAL.Select_AllActiveStatuses().Where(i=>i.USERSELECTABLE == OnlyUserSelectable).ToList();
        }
        public List<STATUSCONFIG> Select_AllActiveBuildingStatuses()
        {
            var allActive = DAL.Select_AllActiveStatuses();
            return allActive.Where(i => i.SOURCETYPE.Contains(SourceTypes.Building.ToString())).ToList();
        }
        public List<STATUSCONFIG> Select_AllActiveBuildingStatuses(string DeptCode, bool OnlyUserSelectable)
        {
            var allActiveBdgStatuses = Select_AllActiveBuildingStatuses();
            return allActiveBdgStatuses.Where(i => i.DEPARTMENT == DeptCode && i.USERSELECTABLE == OnlyUserSelectable).ToList();
        }
        public List<STATUSCONFIG> Select_AllActivePhaseStatuses()
        {
            var allActive =  DAL.Select_AllActiveStatuses();
            return allActive.Where(i => i.SOURCETYPE.Contains(SourceTypes.Phase.ToString())).ToList();
        }
        public List<STATUSCONFIG> Select_AllActivePhaseStatuses(bool OnlyUserSelectable)
        {
            var allActivePhaseStatuses = Select_AllActivePhaseStatuses();
            return allActivePhaseStatuses.Where(i => i.USERSELECTABLE == OnlyUserSelectable).ToList();
        }

        public List<STATUSCONFIG> Select_AllActivePhaseStatuses(string DeptCode)
        {
            var allActivePhaseStatuses = Select_AllActivePhaseStatuses();
            return allActivePhaseStatuses.Where(i => i.DEPARTMENT == DeptCode).ToList();
        }
        public List<STATUSCONFIG> Select_AllActivePhaseStatuses(string DeptCode, bool OnlyUserSelectable)
        {
            var allActivePhaseStatuses = Select_AllActivePhaseStatuses();
            return allActivePhaseStatuses.Where(i => i.DEPARTMENT == DeptCode && i.USERSELECTABLE == OnlyUserSelectable).ToList();
        }
        public bool IsPriorToDetailingStatus(int statusId)
        {
            // Fetch all active statuses
            var allActiveStatuses = Select_AllActiveStatuses();

            // Define status codes considered "prior to detailing"
            var priorToDetailingStatusCodes = new HashSet<string>
            {
                    "JIE", "AIP", "OFA", "AIC" ,"AOH"
            };

            // Check if any status matches both the given ID and the allowed codes
            return allActiveStatuses.Any(s =>
                s.ID == statusId &&
                priorToDetailingStatusCodes.Contains(s.STATUSCODE)
            );
        }


        //public List<STATUSACTION> GetFinanceStatuses(bool IsUserSelectable)
        //{
        //    return DAL.Select_PhaseStatusesByDept(Departments.FIN.ToString(), IsUserSelectable);
        //}
        //public List<STATUSACTION> GetPMDStatuses(bool IsUserSelectable)
        //{
        //    return DAL.Select_PhaseStatusesByDept(Departments.PMD.ToString(), IsUserSelectable);
        //}
        //public List<STATUSACTION> GetENGStatuses(bool IsUserSelectable)
        //{
        //    return DAL.Select_PhaseStatusesByDept(Departments.ENG.ToString(), IsUserSelectable);
        //}
        //public List<STATUSACTION> GetPPDStatuses(bool IsUserSelectable)
        //{
        //    return DAL.Select_PhaseStatusesByDept(Departments.PPD.ToString(), IsUserSelectable);
        //}
        //public List<STATUSACTION> GetSHPStatuses(bool IsUserSelectable)
        //{
        //    return DAL.Select_PhaseStatusesByDept(Departments.SHP.ToString(), IsUserSelectable);
        //}

        //public List<STATUSACTION> GetDrawingsStatuses()
        //{
        //    List<STATUSACTION> list = DAL.Select_PhaseStatusesByDept(Departments.ENG.ToString());
        //    list.AddRange(DAL.Select_PhaseStatusesByDept(Departments.PMD.ToString()));

        //    list = DAL.Select_PhaseStatusesByDept()
        //    return list;
        //}

        //public void NotifyStatusChange(int? NewStatusId , DAL_MGR session )
        //{
        //    STATUSCONFIG actSts = DAL.Get_ActionStatus(NewStatusId , session);
        //    if(actSts.EMAILGROUPID!=null)
        //    {
        //        EMAILGROUP_BLL.MyBLL.NotifyEmailGroup(actSts.EMAILGROUPID, "Status Changed");
        //    }       
        //}

    }
}