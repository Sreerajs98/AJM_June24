using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.Entities;
using AJM.BusinessLogicLayer;
using GenericUtils.SearchControls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using Securities.BLL;
using GenericUtils;

namespace AJM.UI_Forms.CustomForms
{
    public partial class PENDINGAPPROVALS_UI : DevExpress.XtraEditors.XtraForm
    {
        public PENDINGAPPROVALS_UI()
        {
            InitializeComponent();
            InitControls();
        }

        private void InitControls()
        {
            gcApprovalRequests.DataSource = new List<WORKFLOWTRAN>();
            gclmnApproverWFRoleId.ColumnEdit = CommonTasks.GetRepItemLookup(WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");
            gclmnRequestedStatus.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.Select_AllActiveStatuses(), "STATUSCODE", "ID");     
        }

        private void APPROVALHIERARCHY_UI_Load(object sender, EventArgs e)
        {
            RefreshPendingApprovalsGrid();
        }

        private void gvbApprovalRequests_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvbApprovalRequests.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmViewRequest = new DXMenuItem("View Request", OnViewRequestClicked, AJM.Properties.Resources.Search_16);
                e.Menu.Items.Add(mitmViewRequest);

                var mitmTakeAction = new DXMenuItem("Take Action", OnTakeActionClicked, AJM.Properties.Resources.Update_16);
                e.Menu.Items.Add(mitmTakeAction);
            }
        }
        private void OnViewRequestClicked(object sender, EventArgs e)
        {
            var wfTran = gvbApprovalRequests.GetFocusedRow() as WORKFLOWTRAN;
            if (wfTran != null)
            {
                REQUEST_UI frm = new REQUEST_UI(wfTran.REQID);
                frm.ShowDialog();
            }

        }     
        private void OnTakeActionClicked(object sender, EventArgs e)
        {
            var wfTran = gvbApprovalRequests.GetFocusedRow() as WORKFLOWTRAN;
            if (wfTran != null)
            {
                TakeAction();
            }
        }

        private void TakeAction()
        {
            var selectedRow = gvbApprovalRequests.GetFocusedRow() as WORKFLOWTRAN;
            if (selectedRow != null)
            {
                if (string.IsNullOrEmpty(selectedRow.APPROVALSTATUS))
                {
                    RWFAPPROVAL_UI frm = new RWFAPPROVAL_UI(selectedRow);
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.ShowDialog();
                    RefreshPendingApprovalsGrid();
                }
                else
                {
                    CommonTasks.ShowPopup("Current Status Does not Allow Approvals");
                }
            }
        }

        private void RefreshPendingApprovalsGrid()
        {
            gcApprovalRequests.DataSource = WORKFLOWTRAN_BLL.MyBLL.DAL.Get_PendingApprovalsByUser(AppSession.CurrentUser.ID);
        }

    }
}