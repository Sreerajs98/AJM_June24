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
using GenericUtils.SearchControls;
using AJM.BusinessLogicLayer;
using AJM.Utils;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class RWFAPPROVAL_UI : DevExpress.XtraEditors.XtraForm
    {
        WORKFLOWTRAN workflowTrans = null;

        public RWFAPPROVAL_UI(WORKFLOWTRAN rwf)
        {
            InitializeComponent();
            workflowTrans = rwf;
            InitControls();
            DiplayWorkflowTrans();
        }

        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtApproverRole, WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");
            CommonTasks.GetLookupEdit(ldtWorkflow, WORKFLOW_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
            CommonTasks.GetLookupEdit(ldtRequestedStatus, STATUSCONFIG_BLL.MyBLL.DAL.Select_All(), "STATUSCODE", "ID");
            gcPhasesInfo.DataSource = Query_BLL.APPROVALWEIGHTSUMMARY.GetAPPROVALWEIGHTSUMMARY(workflowTrans.ID);
        }

        private void DiplayWorkflowTrans()
        {
           var wfDetail =  WORKFLOWDETAIL_BLL.MyBLL.DAL.SelectBy_PK(workflowTrans.WFDETAILID);
           if (wfDetail != null)

               ldtWorkflow.EditValue = wfDetail.WORKFLOWID;
           else
               ldtWorkflow.EditValue = null;
                        
            dtpReqDate.EditValue = workflowTrans.REQUESTDATE; 
            if (workflowTrans.APPROVERWFROLEID != null)
                ldtApproverRole.EditValue = workflowTrans.APPROVERWFROLEID;
            else
                ldtApproverRole.EditValue = null;

            //if (workflowTrans.TARGETPHASECODE != null)
            //{
            //    ldtTargetPhase.EditValue = workflowTrans.TARGETPHASECODE;
            //}
            //else
            //{
            //    ldtTargetPhase.EditValue = null;
            //}
            if (workflowTrans.APPROVEDDATE != null)
                dtpActionDate.EditValue = workflowTrans.APPROVEDDATE;
            else
                dtpActionDate.EditValue = null;

            if (workflowTrans.REQUESTEDPHASESTATUS != null)
            {
                ldtRequestedStatus.EditValue = workflowTrans.REQUESTEDPHASESTATUS;
            }
            else
            {
                ldtRequestedStatus.EditValue = null;
            }
            txtApproverRemarks.Text = workflowTrans.APPROVERREMARKS;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            SaveWorkflowAction(Approval_Statuses.Approved.ToString());
        }
        private void btnReject_Click(object sender, EventArgs e)
        {
            SaveWorkflowAction(Approval_Statuses.Rejected.ToString());
        }

        private void SaveWorkflowAction(string wfAction)
        {
            if (workflowTrans != null)
            {
                DialogResult dr = MessageBox.Show("Confirm your Decision [" + wfAction + "]", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        WAITPOPUP.Show("Processing...");
                        int RowsAffected = WORKFLOWTRAN_BLL.MyBLL.SaveWorkflowAction(workflowTrans, wfAction, txtApproverRemarks.Text);
                        if (RowsAffected == 0)
                        {
                            CommonTasks.ShowPopup("Decision failed to save , please try again");
                        }
                        WAITPOPUP.Hide();
                        this.Close();
                    }
                    catch (Exception ee)
                    {                       
                        WAITPOPUP.Hide();
                        CommonTasks.ShowPopup(ee.Message);
                    }
                }
            }
        }
    }
}
