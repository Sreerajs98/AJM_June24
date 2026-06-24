using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Securities.BLL;
using Securities.Entities;
using Securities.BusinessLogicLayer;
using GenericUtils.SearchControls;
using Securities.DataAccessLogic;
using AJM.BusinessLogicLayer;
using AJM.Entities;
using AJM.DataAccessLogic;
using AJM.Security.CORE.ENTITIES;
using Utils;
using GenericUtils;

namespace Securities.UI_Forms
{
    public partial class LOGIN_UI : XtraForm
    {
        public event SelectionNotificationHandler LoginSuccessNotify;
        public event SelectionNotificationHandler LoginCancelledNotify;

        public LOGIN_UI()
        {
            InitializeComponent();
            InitControls();
        }
        private void InitControls()
        {
           // CommonTasks.GetLookupEdit(ldtOrganization, ORGANIZATION_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
        }
        public bool Authenticate(string user, string pwd)
        {
            var IsAuthenticated = false;
            foreach (USER u in  USER_DAL.Singleton_Instance.Select_All())
            {
                if (u.NAME.ToUpper() == user.ToUpper() && SecurityManagement.DeCryptString(u.PASSWORD) == pwd.ToUpper())
                {
                    IsAuthenticated = true;
                    u.PASSWORD = SecurityManagement.DeCryptString(u.PASSWORD);
                    AppSession.CurrentUser = u;
                    AppSession.CurrentOrganization = new ORGANIZATION { ID = 1, NAME = "Acero Building Systems" }; // ldtOrganization.GetSelectedDataRow() as ORGANIZATION;
                    AppSession.AppID = 1;
                    //AppConfig.ORGANIZATION_ID = int.Parse(ldtOrganization.EditValue.ToString());
                }
            }
            return IsAuthenticated;
        }
        private void OnLoginSuccess()
        {
            if (LoginSuccessNotify != null)
            {
                Visible = false;
                LoginSuccessNotify(this, null);
            }
            Close();
        }
        private void OnLoginCancel()
        {
            if (LoginCancelledNotify != null)
            {
                Visible = false;
                LoginCancelledNotify(this, null);
            }
            Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var IsAuthenticated = false;

            //Acero@123**

            if (!(txtUserName.Text == string.Empty || txtPWD.Text == string.Empty))
            {
                IsAuthenticated = Authenticate(txtUserName.Text, txtPWD.Text);
            }
            if (!IsAuthenticated)
            {
                CommonTasks.ShowPopup(" Sorry Your Credentials is not Valid !");
            }
            else
            {
                OnLoginSuccess();
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            OnLoginCancel();
            Close();
        }
        private void txtPWD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(this, null);
            }
        }
        private void LOGIN_UI_Load(object sender, EventArgs e)
        {
            ldtOrganization.ItemIndex = 0;
        }

        private void hllForgetPwd_Click(object sender, EventArgs e)
        {
            try
            {
                EmailSender.SendEmail("raz_afridi@yahoo.com", "TestSubj", "Test Message");
            }
            catch(Exception ee)
            {
                CommonTasks.ShowPopup(ee.Message);
            }
        }
    }
}
