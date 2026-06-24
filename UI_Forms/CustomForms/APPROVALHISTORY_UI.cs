using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.BusinessLogicLayer;
using GenericUtils.SearchControls;
using AJM.Utils;
using GenericUtils;

namespace AJM.UI_Forms.CustomForms
{
    public partial class APPROVALHISTORY_UI : DevExpress.XtraEditors.XtraForm
    {
        string InMemoryPhaseCode = "";
        int? InMemoryRequestId = null;


        public APPROVALHISTORY_UI(string phaseCode , int? ReqId)
        {
            InitializeComponent();
            InMemoryPhaseCode = phaseCode;
            InMemoryRequestId = ReqId;
            gclmnApproverWFRoleId.ColumnEdit = CommonTasks.GetRepItemLookup(WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");
            gclmnRequestedStatus.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.Select_AllActivePhaseStatuses(Departments.FIN.ToString()), "STATUSCODE", "ID");     
  
            btniRefresh_ItemClick(null, null);
        }

        private void btniRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(!string.IsNullOrEmpty(InMemoryPhaseCode))
                gcReqApprovalHistory.DataSource = WORKFLOWTRAN_BLL.MyBLL.DAL.Get_RequestApprovalsHistory(InMemoryPhaseCode, InMemoryRequestId);
            else
            {
                CommonTasks.ShowPopup("Please Select a Valid phase code to Proceed !");
                this.Close();
            }
        }

        private void btniClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }
    }
}