using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.BusinessLogicLayer;
using GenericUtils.SearchControls;
using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Views.Grid;
using AJM.Entities;
using AJM.Utils;
using GenericUtils;


namespace AJM.UI_Forms.CustomForms
{
    public partial class REQUESTLIST_UI : DevExpress.XtraEditors.XtraForm
    {
        //this form needs to should uncompleted requests.
        public REQUESTLIST_UI()
        {
            InitializeComponent();
            gclmnApproverWFRoleId.ColumnEdit = CommonTasks.GetRepItemLookup(WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");

        }

        private void REQUESTLIST_UI_Load(object sender, EventArgs e)
        {
            RefreshRequestsList();
        }

      
        private void gcApprovalRequests_DoubleClick(object sender, EventArgs e)
        {
            //var selectedRow = gvbApprovalRequests.GetFocusedRow() as WORKFLOWTRAN;
            //if(selectedRow != null)
            //{
            //    RWFAPPROVAL_UI frm = new RWFAPPROVAL_UI(selectedRow);
            //    frm.StartPosition = FormStartPosition.CenterScreen;
            //    frm.ShowDialog();
            //    RefreshRequestsList();
            //}          
        }

        private void RefreshRequestsList()
        {
            gcApprovalRequests.DataSource = WORKFLOWTRAN_BLL.MyBLL.DAL.Select_All();
            gvbApprovalRequests.ExpandAllGroups();
        }

    }
}