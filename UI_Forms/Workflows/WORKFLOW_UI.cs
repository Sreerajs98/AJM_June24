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
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class WORKFLOW_UI : XtraForm
    {
        int? InMemoryId = null;

        
        public WORKFLOW_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtEmailGroup, EMAILGROUP_BLL.MyBLL.DAL.Select_All(), "EMAILGROUPNAME", "ID");
            gclmnEmailGroup.ColumnEdit = CommonTasks.GetRepItemLookup(EMAILGROUP_BLL.MyBLL.DAL.Select_All(), "EMAILGROUPNAME", "ID");    
            gclmnApproverWFRole.ColumnEdit = CommonTasks.GetRepItemLookup(WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
            InMemoryId = null;		
			txtName.Text = "";
			txtRemarks.Text = "";			
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
            ldtEmailGroup.EditValue = null;
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
            gcMembers.DataSource = null;
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtName.Properties.ReadOnly = state;
			txtRemarks.Properties.ReadOnly = state;
			ldtEmailGroup.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;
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
        private WORKFLOW GetCurrentWorkflow()
        {
            WORKFLOW rec = new WORKFLOW();
            rec.ID = InMemoryId;
			rec.NAME = txtName.Text;
			rec.REMARKS = txtRemarks.Text;
            if (ldtEmailGroup.EditValue != null)
                rec.EMAILGROUPID = int.Parse(ldtEmailGroup.EditValue.ToString());
            else
                rec.EMAILGROUPID = null;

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
     
        private void DisplayWorkflow(WORKFLOW rec)
        {
            InMemoryId = rec.ID;
			txtName.Text = rec.NAME;
			txtRemarks.Text = rec.REMARKS;
            if (rec.EMAILGROUPID != null)
                ldtEmailGroup.EditValue = rec.EMAILGROUPID;
            else
                ldtEmailGroup.EditValue = null;
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
            RefreshWorkflowDetails();
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.WORKFLOW_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            WORKFLOW rec = e.SelectedObject as WORKFLOW;
            DisplayWorkflow(rec);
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

                WORKFLOW wf = new WORKFLOW();               
                wf.ISACTIVE = true;              
                wf.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                wf.CREATEDDATE = DateTime.Now;
                wf.UPDATEDBY = null;
                wf.UPDATEDDATE = null;
                DisplayWorkflow(wf);

            }
            else
            {
                WORKFLOW rec = GetCurrentWorkflow();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                WORKFLOW_BLL.MyBLL.Save(rec);
                DisplayWorkflow(rec);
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
                 WORKFLOW rec = GetCurrentWorkflow();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    WORKFLOW_BLL.MyBLL.Save(rec);					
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
                WORKFLOW rec = GetCurrentWorkflow();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    WORKFLOW_BLL.MyBLL.Save(rec);                   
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
				if(InMemoryId != null)
					DisplayWorkflow(WORKFLOW_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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

        private void btnAddMember_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (InMemoryId == null)
            {
                CommonTasks.ShowPopup("Please Save Workflow First !");
            }
            else
            {
                WORKFLOWDETAIL_UI frm = new WORKFLOWDETAIL_UI(InMemoryId);
                frm.ShowDialog();
                RefreshWorkflowDetails();

            }
        }

        private void RefreshWorkflowDetails()
        {
            //gcMembers.DataSource = null;
            var res = WORKFLOWDETAIL_BLL.MyBLL.DAL.SelectByFK_WorkflowId(InMemoryId);
            if (res != null)
            {
                gcMembers.DataSource = null;
                gcMembers.DataSource = res;
                gvMembers.BestFitColumns();
                gvMembers.OptionsView.ColumnAutoWidth = true;
            }
        }     
    }
}





