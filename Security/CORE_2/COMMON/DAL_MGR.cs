
using System;
using System.Data;
using System.Data.SqlClient;

namespace Securities.DataAccessLogic
{      
    public class DAL_MGR
    {
        private static string _conString = "";
        private SqlConnection _connection = null;
        private SqlTransaction _trans = null;
        private static DAL_MGR commonSession;

        static DAL_MGR()
        {
            if (System.Configuration.ConfigurationManager.ConnectionStrings["SqlConString"].ConnectionString == null)
                throw new ArgumentNullException("Please specify a valid Connection String ");
            else
            {
                _conString = System.Configuration.ConfigurationManager.ConnectionStrings["SqlConString"].ConnectionString;
            }
            commonSession = new DAL_MGR();
            Class_Counter = Class_Counter + 1;
        }

        public DAL_MGR()
        {
            _connection = new SqlConnection(_conString);
            Instance_Counter = Instance_Counter + 1;
        }

        #region Sessions Handling
        private static string ConnectionString
        {
            get { return _conString; }
            set { _conString = value; }
        }
        public static DAL_MGR CommonSession
        {
            get
            {
                if (commonSession == null)
                    commonSession = new DAL_MGR();
                return commonSession;
            }
        }
        public static DAL_MGR NewSession
        {
            get { return new DAL_MGR(); }
        }
        #endregion

        #region Connection Handling
        public SqlConnection OpenConnection
        {
            get
            {
                try
                {
                    if (ConnectionState.Open != _connection.State)
                    {
                        _connection.Open();
                    }
                }
                catch
                {
                    _connection = new SqlConnection(_conString);
                    _connection.Open();
                }
                return _connection;
            }
        }
        public void CloseConnection()
        {
            if (_connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }
        #endregion

        #region Command Handling
        public SqlCommand CreateCommand()
        {
            SqlCommand cmd = OpenConnection.CreateCommand();
            cmd.Transaction = _trans;
            cmd.Connection = OpenConnection;
            return cmd;
        }       
        #endregion

        #region Transaction handling"
        public SqlTransaction ActiveTransaction
        {
            get { return _trans; }
        }
        public bool IsTransaction
        {
            get
            {
                if (_trans != null)
                    return true;
                else
                    return false;
            }
        }
        public void BeginTrans()
        {
            _trans = OpenConnection.BeginTransaction();
        }
        public void Commit()
        {
            if (_trans != null)
            {
                _trans.Commit();
                _trans = null;
            }
            _connection.Close();
        }
        public void Rollback()
        {
            if (_trans != null)
            {
                _trans.Rollback();
                _trans = null;
            }
            _connection.Close();
        }
        #endregion

        #region "Instance Counters"

        private static int Class_Counter = 0;
        public static int ClassLoadedCount
        {
            get { return Class_Counter; }
            set { Class_Counter = value; }
        }
        private int Instancecntr = 0;
        public int Instance_Counter
        {
            get { return Instancecntr; }
            set { Instancecntr = value; }
        }

        #endregion

        public void LogDataAccessErrors(Exception ee)
        {
            String ErrorLog = String.Format("Application_DAl Error at [ {0} ]\n{1}\n", DateTime.Now, ee.Message);

        }
    }
}
