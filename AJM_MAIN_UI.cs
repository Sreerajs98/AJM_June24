using AJM.UI_Forms.CustomForms;
using DevExpress.Skins;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using GenericUtils;
using Securities.BLL;
using Securities.BusinessLogicLayer;
using Securities.UI_Forms;
using SplashScreenThreaded;
using Utils;


namespace AJM.UI_Forms
{
    public partial class AJM_MAIN_UI : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public AJM_MAIN_UI()
        {
            //var splashthread = new Thread(new ThreadStart(SplashScreen.ShowSplashScreen)) { IsBackground = true };
            //splashthread.Start();
            //SplashScreen.UdpateStatusText("Initializing Application...");
            InitializeComponent();

        }
        #region " Private Processor Helper Methods"

        private void CloseAllOpenForms()
        {
            foreach (Form frm in MdiChildren)
            {
                frm.Close();
                frm.Dispose();
            }
        }
        private bool isFormAvailable(string formName)
        {
            var isAvailble = false;
            foreach (XtraForm frm in MdiChildren)
            {
                if (frm.Name == formName)
                {
                    frm.Select();
                    frm.Refresh();
                    isAvailble = true;
                }
            }
            return isAvailble;
        }
        private void OnLoginCancelled(object sender, EventArgs e)
        {
            foreach (Form frm in MdiChildren)
            {
                frm.Close();
                frm.Dispose();
            }
            Application.Exit();
            //  btniLogOut_ItemClick(sender, null);
        }
        private void OnLoginSuccess(object sender, EventArgs e)
        {
            lblCurrentUser.Caption = "[ " + AppSession.CurrentUser.NAME + " ]";
            lblCurrntOrganization.Caption = "[ " + AppSession.CurrentOrganization.NAME + " ]";

            var frm = new ROLESCAROUSAL_UI();
            frm.MdiParent = TopLevelControl as XtraForm;
            frm.WindowState = FormWindowState.Maximized;
            frm.RoleSelectionNotify += new SelectionNotificationHandler(OnSwitchRoleSelection);
            var rls = ROLE_BLL.MyBLL.GetLoggedInUserRoles();
            if (rls.Count > 0)
            {
                frm.Show();
            }
            else
            {
                frm.Close();
                lblCurrentRole.Caption = "[ NA ]";
                CommonTasks.ShowPopup("You Don't have any Roles Assigned ! Please Contact your Administrator");
            }
        }
        private void OnSwitchRoleSelection(object sender, EventArgs e)
        {
            lblCurrentUser.Caption = "[ " + AppSession.CurrentUser.NAME + " ]";
            lblCurrentRole.Caption = "[ " + AppSession.CurrentRole.NAME + " ]";
            lblCurrntOrganization.Caption = "[ " + AppSession.CurrentOrganization.NAME + " ]";
            SecurityManagement.AuthorizeRibbonAccess(ribbon);
            if (sender != null)
            {
                (sender as ROLESCAROUSAL_UI).Close();
            }

            this.StatusBar.Refresh();
        }

        #endregion

        private void btniLogin_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("LOGIN_UI"))
            {
                var frm = new LOGIN_UI();
                frm.LoginSuccessNotify += new SelectionNotificationHandler(OnLoginSuccess);
                frm.LoginCancelledNotify += new SelectionNotificationHandler(OnLoginCancelled);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }


        private void btniLogOut_ItemClick(object sender, ItemClickEventArgs e)
        {
            foreach (Form frm in MdiChildren)
            {
                frm.Close();
                frm.Dispose();
            }
            AppSession.CurrentUser = null;
            AppSession.CurrentRole = null;
            lblCurrentUser.Caption = " [ NA ] ";
            lblCurrentRole.Caption = " [ NA ] ";
            lblCurrntOrganization.Caption = " [ NA ] ";
            SecurityManagement.AuthorizeRibbonAccess(ribbon);
            btniLogin_ItemClick(this, null);
        }

        private void btniChangePassword_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("CHANGEPWD_UI"))
            {
                var frm = new CHANGEPWD_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }

        }

        private void btniSwitchRole_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (AppSession.CurrentUser == null)
            {
                return;
            }
            var rls = ROLE_BLL.MyBLL.GetLoggedInUserRoles();
            if (rls.Count > 0)
            {
                var frm = new ROLESCAROUSAL_UI();
                frm.MdiParent = this;
                frm.Show();
                frm.RoleSelectionNotify += new SelectionNotificationHandler(OnSwitchRoleSelection);
            }
            else
            {
                lblCurrentRole.Caption = "[ NA ]";
                CommonTasks.ShowPopup("You Don't have any Roles Assigned ! Please Contact your Administrator");
            }
        }

        private void btniCloseAllForms_ItemClick(object sender, ItemClickEventArgs e)
        {
            CloseAllOpenForms();
        }


        private void AJM_MAIN_UI_Load(object sender, EventArgs e)
        {
            try
            {
                var splashthread = new Thread(new ThreadStart(SplashScreen.ShowSplashScreen)) { IsBackground = true };
                splashthread.Start();
                SplashScreen.UdpateStatusText("Initializing Application...");
                // SplashScreen.UdpateStatusText("Loading Items!!!");
                foreach (SkinContainer cnt in SkinManager.Default.Skins)
                {
                    blstTheme.Strings.Add(cnt.SkinName);
                }
                defaultLookAndFeel1.LookAndFeel.SkinName = AJM.Properties.Settings.Default["Theme_Name"].ToString();
               // defaultLookAndFeel1.LookAndFeel.SkinName = AJM.Properties.Settings.Default["TestTheme_Name"].ToString();
                
                USER_BLL.MyBLL.DAL.Select_All();

                var login = new LOGIN_UI();
                login.LoginSuccessNotify += new SelectionNotificationHandler(OnLoginSuccess);
                login.LoginCancelledNotify += new SelectionNotificationHandler(OnLoginCancelled);
                SplashScreen.UdpateStatusText("Items Loaded..");

                Thread.Sleep(1000);
                SplashScreen.CloseSplashScreen();
                Activate();
                Visible = true;
                login.ShowDialog();
                SecurityManagement.AuthorizeRibbonAccess(ribbon);
            }
            catch (Exception ee)
            {
                CommonTasks.ShowPopup(ee.Message);
            }
        }

        private void blstTheme_ListItemClick(object sender, ListItemClickEventArgs e)
        {
            if (AJM.Properties.Settings.Default["Theme_Name"].ToString() == blstTheme.Strings[e.Index])
                defaultLookAndFeel1.LookAndFeel.SkinName = blstTheme.Strings[e.Index];
            else
            {
                AJM.Properties.Settings.Default["Theme_Name"] = blstTheme.Strings[e.Index];
                AJM.Properties.Settings.Default.Save();
                defaultLookAndFeel1.LookAndFeel.SkinName = AJM.Properties.Settings.Default["Theme_Name"].ToString();

            }
        }

        private void btniJobManage_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("JOB_UI"))
            {
                var frm = new JOB_UI();
                // frm.LoginSuccessNotify += new SelectionNotificationHandler(frm_LoginSuccessNotify);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }

        private void btniEmailGroups_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("EMAILGROUP_UI"))
            {
                var frm = new EMAILGROUP_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }

        private void btniCustomerMgmnt_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("PARTY_UI"))
            {
                var frm = new PARTY_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }

        private void btniCurrency_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("CURRENCY_UI"))
            {
                var frm = new CURRENCY_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }
        private void btniInquiryMgmnt_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("INQUIRY_UI"))
            {
                var frm = new INQUIRY_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }
        private void btniEngGroups_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("ENGGROUP_UI"))
            {
                var frm = new ENGGROUP_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }
        private void btniJobEngView_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("JOBENGINFO_UI"))
            {
                var frm = new JOBENGINFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }
        private void btniPhaseView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("PHASEENGINFO_UI"))
            {
                var frm = new PHASEENGINFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }
        private void btniLogisticsView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("JOBSHPINFO_UI"))
            {
                var frm = new JOBSHPINFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }
        private void btniLogPhaseView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("PHASESHPINFO_UI"))
            {
                var frm = new PHASESHPINFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }
        private void btniDocTypes_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("DOCUMENTTYPE_UI"))
            {
                var frm = new DOCUMENTTYPE_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }
        private void btniApprovalWorkflow_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("WORKFLOW_UI"))
            {
                var frm = new WORKFLOW_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }
        private void btniMTR_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("MTRREVISEDVIEWER_UI"))
            {
                var frm = new MTRREVISEDVIEWER_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniRaiseRequest_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new REQUEST_UI();
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
        private void btnRequestTypes_ItemClick(object sender, ItemClickEventArgs e)
        {
            //var frm = new REQUESTTYPE_UI();
            //frm.StartPosition = FormStartPosition.CenterScreen;
            //frm.MdiParent = this;
            //frm.WindowState = FormWindowState.Maximized;
            //frm.Show();
        }
        private void btnWorkflowRoles_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("WORKFLOWROLE_UI"))
            {
                var frm = new WORKFLOWROLE_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniMyPendingApprovals_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("REQUESTSWORKFLOW_UI"))
            {
                var frm = new PENDINGAPPROVALS_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }
        private void btniJobFinView_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("JOBFININFO_UI"))
            {
                var frm = new JOBFININFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }
        private void btniPhaseFinView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("PHASEFININFO_UI"))
            {
                var frm = new PHASEFININFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniAbout_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new ABOUTUS_UI();
            frm.ShowDialog();
        }

        private void btniPPDJobView_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("JOBPPDINFO_UI"))
            {
                var frm = new JOBPPDINFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }

        private void btniPPDPhaseView_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("PHASEPPDINFO_UI"))
            {
                var frm = new PHASEPPDINFO_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }

        }


        private void btniUsers_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("USER_UI"))
            {
                var frm = new USER_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }

        }
        private void btniRoles_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("ROLE_UI"))
            {
                var frm = new ROLE_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }

        }

        private void btniEmpSetup_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("EMPLOOKUP_UI"))
            {
                var frm = new EMPLOOKUP_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniDrawingActionsConfig_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("DWGACTIONSCONFIG_UI"))
            {
                var frm = new ACTIVITYCONFIG_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btnStatusActionsConfig_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("STATUSCONFIG_UI"))
            {
                var frm = new STATUSCONFIG_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniChangeHistory_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("STATUSCHANGEHISTORY_UI"))
            {
                var frm = new STATUSCHANGEHISTORY_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniBuildingsView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("BUILDINGENGINFO_UI"))
            {
                var frm = new BUILDINGENGINFO_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniDwgTypes_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("DWGTYPE_UI"))
            {
                var frm = new ACTIVITY_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }

        }

        private void btniPMDBuildingManagement_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("BUILDINGPMDINFO_UI"))
            {
                var frm = new BUILDINGPMDINFO_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniPMDPhaseMngmt_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("PHASEPMDINFO_UI"))
            {
                var frm = new PHASEPMDINFO_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniPaymentModes_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("PAYMENTMODE_UI"))
            {
                var frm = new PAYMENTMODE_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniFreightModes_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("FREIGHTMODE_UI"))
            {
                var frm = new FREIGHTMODE_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniWorkBooksMerger_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("WorkBooksMerger_UI"))
            {
                ;
                //var frm = new WorkBooksMerger_UI();
                //frm.MdiParent = this;
                //frm.WindowState = FormWindowState.Maximized;
                //frm.StartPosition = FormStartPosition.CenterScreen;
                //frm.Show();
            }
        }
        private void btniActivityActions_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("ACTIVITYACTION_UI"))
            {
                var frm = new ACTIVITYACTION_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniApprovalReqs_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("PENDINGAPPROVALS_UI"))
            {
                var frm = new PENDINGAPPROVALS_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniDashboards_ItemClick(object sender, ItemClickEventArgs e)
        {
            CommonTasks.ShowPopup("Coming Soon..");
        }

        private void btniOffices_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("OFFICELOOKUP_UI"))
            {
                var frm = new OFFICELOOKUP_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }

        private void btniPIMConfig_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("PIMCONFIG_UI"))
            {
                var frm = new PIMCONFIG_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
        }
        private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
        {
            EmailSender.Send_AceroTest_Email();

        }

        private void btniBSU_BDG_ENG_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("BULKACTIVITYPLAN_BDG_UI"))
            {
                var frm = new BULKACTIVITYPLAN_BDG_UI(AJM.Utils.Departments.ENG, Utils.SourceTypes.Building);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniBulkStatusChangeBDG_Pmd_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("BULKACTIVITYPLAN_BDG_UI"))
            {
                var frm = new BULKACTIVITYPLAN_BDG_UI(AJM.Utils.Departments.PMD, Utils.SourceTypes.Building);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniBulkStatusChangePhase_Eng_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (!isFormAvailable("BULKACTIVITYPLAN_PH_UI"))
            {
                var frm = new BULKACTIVITYPLAN_UI(AJM.Utils.Departments.ENG, Utils.SourceTypes.Phase);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniBulkStsChngPhase_Pmd_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("BULKACTIVITYPLAN_PH_UI"))
            {
                var frm = new BULKACTIVITYPLAN_UI(AJM.Utils.Departments.PMD, Utils.SourceTypes.Phase);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }


        private void btniProdBulkUpdates_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("BULKACTIVITYPLAN_PH_UI"))
            {
                var frm = new BULKACTIVITYPLAN_UI(AJM.Utils.Departments.PPD, Utils.SourceTypes.Phase);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniShpBulkUpdates_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("BULKACTIVITYPLAN_PH_UI"))
            {
                var frm = new BULKACTIVITYPLAN_UI(AJM.Utils.Departments.SHP, Utils.SourceTypes.Phase);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void btniMfgUnits_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!isFormAvailable("MFGUNIT_UI"))
            {
                var frm = new MFGUNIT_UI();
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }
    }
}