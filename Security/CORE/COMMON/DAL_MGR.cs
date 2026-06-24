
using System;
using System.Data;
using Microsoft.Data.SqlClient;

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
            try
            {
                // 1. Attempt to read the connection string
                var connectionSetting = System.Configuration.ConfigurationManager.ConnectionStrings["Auth_ConString"];

                if (connectionSetting == null)
                {
                    // If this hits, the app.config was NOT deployed or is empty
                    System.Windows.Forms.MessageBox.Show(
                        "ERROR: 'Auth_ConString' is missing from the configuration.\n\n" +
                        "Check if AJM.dll.config exists in the installation folder.",
                        "Config Discovery Error");

                    throw new Exception("Connection string 'Auth_ConString' not found in App.config.");
                }
                //else
                //    MessageBox.Show(connectionSetting.ConnectionString);

                    _conString = connectionSetting.ConnectionString;

                if (string.IsNullOrEmpty(_conString))
                {
                    System.Windows.Forms.MessageBox.Show("ERROR: 'Auth_ConString' was found but the value is EMPTY.", "Config Value Error");
                }

                // 2. Increment counter
                Class_Counter = Class_Counter + 1;

                // Note: I left commonSession out to avoid initialization recursion, 
                // handle its instantiation in a separate Method if needed.
            }
            catch (System.IO.FileNotFoundException fileEx)
            {
                // This specifically catches if System.Configuration.ConfigurationManager.dll is missing
                System.Windows.Forms.MessageBox.Show(
                    $"DLL MISSING ERROR:\n{fileEx.Message}\n\n" +
                    "The ConfigurationManager DLL was not included in the ClickOnce package.",
                    "Deployment Error");
                throw;
            }
            catch (Exception ex)
            {
                // This catches everything else (Type Initializers, Permissions, etc.)
                string errorDetails = $"DETAILED DIAGNOSTIC:\n\n" +
                                      $"Message: {ex.Message}\n\n" +
                                      $"Source: {ex.Source}\n\n" +
                                      $"Inner Exception: {ex.InnerException?.Message}\n\n" +
                                      $"Stack Trace: {ex.StackTrace}";

                System.Windows.Forms.MessageBox.Show(errorDetails, "DAL_MGR Startup Debugger");
                throw;
            }
        }
        //static DAL_MGR()
        //{
        //    if (System.Configuration.ConfigurationManager.ConnectionStrings["Auth_ConString"].ConnectionString == null)
        //        throw new ArgumentNullException("Please specify a valid Connection String ");
        //    else
        //    {
        //        _conString = System.Configuration.ConfigurationManager.ConnectionStrings["Auth_ConString"].ConnectionString;
        //    }
        //    commonSession = new DAL_MGR();
        //    Class_Counter = Class_Counter + 1;
        //}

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
