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
    public partial class STATUSCONFIG_DAL : BASEDAL
    {         
        #region " Extended Functionalities."


        public List<STATUSCONFIG> Select_AllActiveStatuses()
        {
            string query = @"  SELECT *
                                FROM StatusConfig
                                where IsActive = 1";           
            return SelectByQuery(query, DAL_MGR.CommonSession);
        }

////        public List<STATUSACTION> Select_PhaseStatusesByDept(string deptCode , bool OnlyUserSelectable)
////        {
////            string query = @"  SELECT *
////                                FROM StatusActions
////                                where DEPARTMENT = '" + deptCode + @"' and SourceType = '" + PIM.Utils.SourceTypes.Building.ToString() + "' and IsActive = 1";
////            if(OnlyUserSelectable)
////            query += " AND UserSelectable = 1 ";
////            else
////                 query += " AND UserSelectable = 0 ";
////            return SelectByQuery(query, DAL_MGR.CommonSession);
////        }

////        public List<STATUSACTION> Select_BuildingStatusesByDept(string deptCode, bool OnlyUserSelectable)
////        {
////            string query = @"  SELECT *
////                                FROM StatusActions
////                                where DEPARTMENT = '" + deptCode + @"' and SourceType = '"+PIM.Utils.SourceTypes.Building.ToString()+"'and IsActive = 1";
////            if (OnlyUserSelectable)
////                query += " AND UserSelectable = 1 ";
////            else
////                query += " AND UserSelectable = 0 ";
////            return SelectByQuery(query, DAL_MGR.CommonSession);
////        }
//        public List<ACTIONSTATUS> Select_FinanceStatuses()
//        {
//            string query = @"  SELECT *
//                                FROM ActionStatuses
//                                where DEPARTMENT = 'FIN'
//                            ";
//            return SelectByQuery(query, DAL_MGR.CommonSession);
//        }

////        public List<STATUSACTION> Select_AllPhaseStatuses()
////        {
////            string query = @"  SELECT *
////                                FROM StatusActions
////                                where SourceType = 'PHASE'
////                            ";
////            return SelectByQuery(query, DAL_MGR.CommonSession);
////        }

////        public List<STATUSACTION> Select_AllBuildingStatuses()
////        {
////            string query = @"  SELECT *
////                                FROM StatusActions
////                                where SourceType = 'Building'
////                            ";
////            return SelectByQuery(query, DAL_MGR.CommonSession);
////        }
        public STATUSCONFIG Get_ActionStatus(int? NewStatusId)
        {
           return Get_ActionStatus(NewStatusId, DAL_MGR.CommonSession);
        }
        public STATUSCONFIG Get_ActionStatus(int? NewStatusId , DAL_MGR session)
        {
            string query = "Select * from StatusConfig where Id = @NewStatusId";
            SqlCommand cmd = new SqlCommand(query);
            cmd.Parameters.AddWithValue("@NewStatusId", NewStatusId);

            List<STATUSCONFIG> _recs = SelectByCommand(cmd,session);
            if (_recs.Count > 0)
                return _recs[0];
            else
            {
                throw new ApplicationException("Searched Record Not Found in Database.");
            }
        }   
       
        #endregion       
       
    }
}
