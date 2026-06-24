/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 1/20/2026 9:48:59 AM
--------------------------------------------------*/

using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AJM.DataAccessLogic
{
      public static class MISC_DAL
    {
        public static DataTable GetTableByQuery(string Query)
        {
            return GetTableByQuery(Query, DAL_MGR.CommonSession);
        }
        public static DataTable GetTableByQuery(string Query, DAL_MGR session)
        {
            DataTable tbl = new DataTable();
            using (SqlCommand cmd = session.CreateCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = Query;
                tbl = GetTableByCommand(cmd, session);
            }
            return tbl;
        }
        public static DataTable GetTableByCommand(SqlCommand cmd)
        {
            return GetTableByCommand(cmd, DAL_MGR.CommonSession);
        }
        public static DataTable GetTableByCommand(SqlCommand cmd, DAL_MGR session)
        {
            DataTable tbl = new DataTable();
            try
            {
                cmd.Connection = session.OpenConnection;
                cmd.Transaction = session.ActiveTransaction;
                tbl.Load(cmd.ExecuteReader());
                if (!(session.IsTransaction))
                {
                    session.Commit();
                }
            }
            catch (Exception ee)
            {
                session.Rollback();
                session.LogDataAccessErrors(ee);
                throw ee;
            }
            return tbl;
        }

        public static int ExecuteNonQuery(string query)
        {
            int RowsAffected = ExecuteNonQuery(query, DAL_MGR.CommonSession);
            return RowsAffected;
        }
        public static int ExecuteNonQuery(string query, DAL_MGR session)
        {
            int RowsAffected = 0;
            using (SqlCommand cmd = session.CreateCommand())
            {
                cmd.CommandText = query;
                RowsAffected = (int)ExecuteNonQuery(cmd, session);
            }
            return RowsAffected;         
        }
        public static object ExecuteNonQuery(SqlCommand cmd)
        {
            return GetByExecuteScaler(cmd, DAL_MGR.CommonSession);
        }
        public static object ExecuteNonQuery(SqlCommand cmd, DAL_MGR session)
        {
            object result = null;
            try
            {
                cmd.Connection = session.OpenConnection;
                cmd.Transaction = session.ActiveTransaction;
                result = cmd.ExecuteNonQuery();
                if (!(session.IsTransaction))
                {
                    session.Commit();
                }
            }
            catch (Exception ee)
            {
                session.Rollback();
                session.LogDataAccessErrors(ee);
                throw ee;
            }
            return result;
        }
  
        public static object GetByExecuteScaler(string query)
        {
            return GetByExecuteScaler(query, DAL_MGR.CommonSession);
        }
        public static object GetByExecuteScaler(string query, DAL_MGR session)
        {
            object result = null;
            using (SqlCommand cmd = session.CreateCommand())
            {
                cmd.CommandText = query;
                result = GetByExecuteScaler(cmd, session);
            }
            return result;
        }
        public static object GetByExecuteScaler(SqlCommand cmd)
        {
            return GetByExecuteScaler(cmd, DAL_MGR.CommonSession);
        }
        public static object GetByExecuteScaler(SqlCommand cmd, DAL_MGR session)
        {
            object result = null;
            try
            {
                cmd.Connection = session.OpenConnection;
                cmd.Transaction = session.ActiveTransaction;
                result = cmd.ExecuteScalar();
                if (!(session.IsTransaction))
                {
                    session.Commit();                                        
                }
            }
            catch (Exception ee)
            {
                session.Rollback();
                session.LogDataAccessErrors(ee);
                throw ee;
            }
            return result;
        }
    }
}
