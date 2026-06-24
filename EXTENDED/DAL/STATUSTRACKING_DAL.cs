/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 1/20/2026 9:49:13 AM
--------------------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using AJM.Entities;

namespace AJM.DataAccessLogic
{
    public partial class STATUSTRACKING_DAL : BASEDAL
    {         
        #region " Extended Functionalities."

        public int DeActiviateExistingSTifAny(string sourceCode, int? sourceRev, int? brfRevNo, int? desiredStatusId , DAL_MGR session)
        {

            string query = @"UPDATE StatusTrackings
                                SET IsActive = 0,
                                    UpdatedBy = @UpdatedBy,
                                    UpdatedDate = @UpdatedDate
                                WHERE PhaseCode = @sourceCode
                                  AND PhaseRev = @sourceRev
                                  AND BRFRev <= @brfRevNo
                                  AND StatusConfigId = @desiredStatusId;";

            SqlCommand cmd = session.CreateCommand();
            cmd.CommandText = query;
            cmd.Parameters.AddWithValue("@sourceCode", sourceCode);
            cmd.Parameters.AddWithValue("@sourceRev", sourceRev);
            cmd.Parameters.AddWithValue("@brfRevNo", brfRevNo);
            cmd.Parameters.AddWithValue("@desiredStatusId", desiredStatusId);
            cmd.Parameters.AddWithValue("@UpdatedBy", Securities.BLL.AppSession.CurrentSafeUserName);
            cmd.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);            
            ValidateParameters(cmd.Parameters);
            int RowsAffected = cmd.ExecuteNonQuery();     
            return RowsAffected;
        }
       
        #endregion       
       
    }
}
