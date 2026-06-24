/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using GenericUtils.SearchControls;
using AJM.Properties;
using AJM.Entities;
using AJM.UtilityClasses;
using AJM.BusinessLogicLayer;
using AJM.Utils;
using GenericUtils;
using GenericUtils.CustomEventsAndDeligates;

namespace AJM.UI_Forms
{
    public partial class WORKFLOWDETAIL_UI : XtraForm
    {
        int? InMemoryId = null;
        int? InMemoryWFId = null;
        
        public WORKFLOWDETAIL_UI(int? workflowId)
        {
            InMemoryWFId = workflowId;
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
            btnAdd_Click(null, null);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtWorkflow, WORKFLOW_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");        
            cmbTargetApprovalStatus.Properties.Items.AddRange(Enum.GetValues(typeof(Approval_Statuses)));
            CommonTasks.GetLookupEdit(ldtWFApprovalRoles, WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");
            CommonTasks.GetLookupEdit(ldtEmailGroup, EMAILGROUP_BLL.MyBLL.DAL.Select_All(), "EMAILGROUPNAME", "ID");        

            // CommonTasks.GetComboEdit(cmbApprovalStatus, Enum.GetNames(typeof(PIM.Utils.Approval_Statuses)));
            //(int)(Approval_Statuses) Approval_Statuses.ApprovalInprogress

			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {           
			ldtWFApprovalRoles.EditValue = "";
            cmbTargetApprovalStatus.EditValue = null;           
			txtApprovalOrder.Text = "";
			txtRemarks.Text = "";
			txtExpectedTAT.Text = "";
			txtEscallationLevel.Text = "";
			txtNextLevEscWfDtlId.Text = "";
			ldtWorkflow.EditValue = null;
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
            ldtWFApprovalRoles.Properties.ReadOnly = state;         
			txtApprovalOrder.Properties.ReadOnly = true;
			txtRemarks.Properties.ReadOnly = state;
			txtExpectedTAT.Properties.ReadOnly = state;
            cmbTargetApprovalStatus.Properties.ReadOnly = state;
			txtEscallationLevel.Properties.ReadOnly = true;
			txtNextLevEscWfDtlId.Properties.ReadOnly = true;
			ldtWorkflow.Properties.ReadOnly = true;
			txtCreatedBy.Properties.ReadOnly = true;
			txtUpdatedBy.Properties.ReadOnly = true;
			dtpCreatedDate.Properties.ReadOnly = true;
			dtpUpdatedDate.Properties.ReadOnly = true;
			ckbIsActive.Properties.ReadOnly = true;
        }      
        private void SetButtonsActiviation(string btnName, bool IsEnabled)
        {
            btnCancel.Enabled = IsEnabled;
            switch (btnName)
            {
                case "btnAdd": btnUpdate.Enabled = !IsEnabled;
                    btnDelete.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    break;

                case "btnUpdate": btnAdd.Enabled = !IsEnabled;
                    btnDelete.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    break;
                case "btnDelete": btnAdd.Enabled = !IsEnabled;
                    btnUpdate.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    break;
                case "btnCancel": btnAdd.Enabled = !IsEnabled;
                    btnUpdate.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    btnDelete.Enabled = !IsEnabled;
                    btnAdd.Caption = "Add New";
                    btnUpdate.Caption = "Update";
                    btnDelete.Caption = "Delete";
                    break;
            }
        }
        private WORKFLOWDETAIL GetCurrentWorkflowdetail()
        {
            WORKFLOWDETAIL rec = new WORKFLOWDETAIL();
            rec.ID = InMemoryId;

            if (ldtWFApprovalRoles.EditValue != null)
                rec.APPROVERWFROLEID = int.Parse(ldtWFApprovalRoles.EditValue.ToString());
            else
                rec.APPROVERWFROLEID = null;


            if (ldtEmailGroup.EditValue != null)
                rec.EMAILGROUPID = int.Parse(ldtEmailGroup.EditValue.ToString());
            else
                rec.EMAILGROUPID = null;
           
			if (!(string.IsNullOrEmpty(txtApprovalOrder.Text)))
				rec.APPROVALORDER = int.Parse(txtApprovalOrder.Text);
			rec.WORKFLOWDESC = txtRemarks.Text;
			if (!(string.IsNullOrEmpty(txtExpectedTAT.Text)))
				rec.EXPECTEDTAT = decimal.Parse(txtExpectedTAT.Text);
			if (!(string.IsNullOrEmpty(txtEscallationLevel.Text)))
				rec.ESCALLATIONLEVEL = int.Parse(txtEscallationLevel.Text);
			if (!(string.IsNullOrEmpty(txtNextLevEscWfDtlId.Text)))
				rec.NEXTLEVESCWFDTLID = int.Parse(txtNextLevEscWfDtlId.Text);
            if( InMemoryWFId != null)
            {
                rec.WORKFLOWID = InMemoryWFId;
                
            }
            else
                rec.WORKFLOWID = null;
			rec.CREATEDBY = txtCreatedBy.Text;
			rec.UPDATEDBY = txtUpdatedBy.Text;
            if (dtpCreatedDate.EditValue != null)
                rec.CREATEDDATE = dtpCreatedDate.DateTime;
            else
                rec.CREATEDDATE = null;
            if (dtpUpdatedDate.EditValue != null)
                rec.UPDATEDDATE = dtpUpdatedDate.DateTime;
            else
                rec.UPDATEDDATE = null;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }

        private void DisplayWorkflowdetail(WORKFLOWDETAIL rec)
        {
            InMemoryId = rec.ID;

            if (rec.APPROVERWFROLEID != null)
            {
                ldtWFApprovalRoles.EditValue = rec.APPROVERWFROLEID;
            }
            else
            {
                ldtWFApprovalRoles.EditValue = null;
            }

            if (rec.EMAILGROUPID != null)
            {
                ldtEmailGroup.EditValue = rec.EMAILGROUPID;
            }
            else
            {
                ldtEmailGroup.EditValue = null;
            }
            if (rec.APPROVALORDER != null)
                txtApprovalOrder.Text = rec.APPROVALORDER.ToString();
            txtRemarks.Text = rec.WORKFLOWDESC;
            if (rec.EXPECTEDTAT != null)
                txtExpectedTAT.Text = rec.EXPECTEDTAT.ToString();
            if (rec.ESCALLATIONLEVEL != null)
                txtEscallationLevel.Text = rec.ESCALLATIONLEVEL.ToString();
            if (rec.NEXTLEVESCWFDTLID != null)
                txtNextLevEscWfDtlId.Text = rec.NEXTLEVESCWFDTLID.ToString();
            if (rec.WORKFLOWID != null)
            {
                ldtWorkflow.EditValue = rec.WORKFLOWID;
                InMemoryWFId = rec.WORKFLOWID;
            }
            else
            {
                ldtWorkflow.EditValue = null;
                InMemoryWFId = null;
            }
            txtCreatedBy.Text = rec.CREATEDBY;
            txtUpdatedBy.Text = rec.UPDATEDBY;
            dtpCreatedDate.EditValue = rec.CREATEDDATE;
            dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
            ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.WORKFLOWDETAIL_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            WORKFLOWDETAIL rec = e.SelectedObject as WORKFLOWDETAIL;
            DisplayWorkflowdetail(rec);
            SetControlsReadOnly(true);           
        }

        #endregion 
        
        private void btnAdd_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnAdd.Caption == "Add New")
            {
                this.ClearControls();
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnAdd.Name,true);
                this.btnAdd.Caption = "Save Item";

                WORKFLOWDETAIL dtl = new WORKFLOWDETAIL();
                dtl.CurrentState = RECORDSTATE.Record_Added;
                dtl.WORKFLOWID = InMemoryWFId;             
                dtl.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                dtl.CREATEDDATE = DateTime.Now;
                dtl.ESCALLATIONLEVEL = 0;
                dtl.EXPECTEDTAT = 3;
                dtl.APPROVALORDER = WORKFLOWDETAIL_BLL.MyBLL.GetNextApprovalOrder(InMemoryWFId);
                dtl.ISACTIVE = true;
                DisplayWorkflowdetail(dtl);
            }
            else
            {
                WORKFLOWDETAIL rec = GetCurrentWorkflowdetail();
				rec.CurrentState = RECORDSTATE.Record_Added;
                rec.APPROVALORDER = WORKFLOWDETAIL_BLL.MyBLL.GetNextApprovalOrder(InMemoryWFId);
                WORKFLOWDETAIL_BLL.MyBLL.Save(rec);
                DisplayWorkflowdetail(rec);
                this.SetControlsReadOnly(true);
                this.SetButtonsActiviation(btnAdd.Name, false);
                this.btnAdd.Caption = "Add New";
            }
        }
        private void btnUpdate_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnUpdate.Caption == "Update")
            {
                this.btnUpdate.Caption = "Apply Changes";
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnUpdate.Name, true);
            }
            else
            {
                 WORKFLOWDETAIL rec = GetCurrentWorkflowdetail();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    WORKFLOWDETAIL_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDelete_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnDelete.Caption == "Delete")            
            {   
                this.btnDelete.Caption = "Confirm Delete";                
                this.SetButtonsActiviation(btnDelete.Name, true);               
            }
            else
            {
                WORKFLOWDETAIL rec = GetCurrentWorkflowdetail();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    WORKFLOWDETAIL_BLL.MyBLL.Save(rec);                   
                    this.btnDelete.Caption = "Delete";
                    this.ClearControls();
                    this.SetButtonsActiviation(btnDelete.Name, false);
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Delete ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnUpdate.Caption == "Apply Changes" || btnDelete.Caption == "Confirm Delete")
            {
				if(InMemoryId!=null)
					DisplayWorkflowdetail(WORKFLOWDETAIL_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
            }
            else
                this.ClearControls();
            this.SetControlsReadOnly(true);
            this.SetButtonsActiviation(btnCancel.Name, false);
        }
        
        private void btnQuit_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }
      
    }
}





