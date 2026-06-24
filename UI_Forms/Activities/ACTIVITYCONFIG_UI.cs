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
using AJM.Entities.Queries;
using GenericUtils;
using GenericUtils.CustomEventsAndDeligates;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class ACTIVITYCONFIG_UI : XtraForm
    {            
        
        public ACTIVITYCONFIG_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtActivity, ACTIVITY_BLL.MyBLL.DAL.Select_All(), "ACTIVITYNAME", "ID");
            CommonTasks.GetLookupEdit(ldtActivityAction, ACTIVITYACTION_BLL.MyBLL.DAL.Select_All(), "ACTIONNAME", "ID");
            CommonTasks.GetLookupEdit(ldtSourceDesiredStatus, STATUSCONFIG_BLL.MyBLL.Select_AllActiveStatuses(), "STATUSCODE", "ID");
            cmbSourceType.Properties.Items.AddRange(Enum.GetValues(typeof(AJM.Utils.SourceTypes)));
            cmbSourceType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            
        }
        private void ClearControls()
        {
			txtId.Text = "";
			ldtActivity.EditValue = null;
			ldtActivityAction.EditValue = null;
			ldtSourceDesiredStatus.EditValue = null;
			txtRemarks.Text = "";
			ckbIsActive.Checked = false;
			txtDepartment.Text = "";
			txtSortOrder.Text = "";
			cmbSourceType.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = state;
			ldtActivity.Properties.ReadOnly = state;
			ldtActivityAction.Properties.ReadOnly = state;
            ldtSourceDesiredStatus.Properties.ReadOnly = state;
			txtRemarks.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;
			txtDepartment.Properties.ReadOnly = state;
			txtSortOrder.Properties.ReadOnly = state;
			cmbSourceType.Properties.ReadOnly = state;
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
        private ACTIVITYCONFIG GetCurrentActivityconfig()
        {
            ACTIVITYCONFIG rec = new ACTIVITYCONFIG();
            if (!(string.IsNullOrEmpty(txtId.Text)))
                rec.ID = int.Parse(txtId.Text);

            if (ldtActivity.EditValue != null)
                rec.ACTIVITYID = int.Parse(ldtActivity.EditValue.ToString());
            else
                rec.ACTIVITYID = null;

            if (ldtActivityAction.EditValue != null)
                rec.ACTIVITYACTIONID = int.Parse(ldtActivityAction.EditValue.ToString());
            else
                rec.ACTIVITYACTIONID = null;
			
            if (ldtSourceDesiredStatus.EditValue != null)
                rec.SOURCEDESIREDSTATUS = int.Parse(ldtSourceDesiredStatus.EditValue.ToString());
            else
                rec.SOURCEDESIREDSTATUS = null;

			rec.REMARKS = txtRemarks.Text;
			rec.ISACTIVE = ckbIsActive.Checked;
			rec.DEPARTMENT = txtDepartment.Text;
			if (!(string.IsNullOrEmpty(txtSortOrder.Text)))
				rec.SORTORDER = int.Parse(txtSortOrder.Text);
			rec.SOURCETYPE = cmbSourceType.Text;
            return rec;
        }
     
        private void DisplayActivityconfig(ACTIVITYCONFIG rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
            if (rec.ACTIVITYID != null)
                ldtActivity.EditValue = rec.ACTIVITYID;
            else
                ldtActivity.EditValue = null;

            if (rec.ACTIVITYACTIONID != null)
                ldtActivityAction.EditValue = rec.ACTIVITYACTIONID;
            else
                ldtActivityAction.EditValue = null;
            if (rec.SOURCEDESIREDSTATUS != null)
                ldtSourceDesiredStatus.EditValue = rec.SOURCEDESIREDSTATUS;
            else
                ldtSourceDesiredStatus.EditValue = null;
			txtRemarks.Text = rec.REMARKS;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
			txtDepartment.Text = rec.DEPARTMENT;
			if(rec.SORTORDER != null)
				txtSortOrder.Text = rec.SORTORDER.ToString();
			cmbSourceType.Text = rec.SOURCETYPE;
        }
        
        #endregion
        
        #region  "Search Activities"

        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection += new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = Query_BLL.ACTIVITYACTIONSLIST.GetACTIVITYACTIONSLIST();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ACTIVITYCONFIGLIST rec = e.SelectedObject as ACTIVITYCONFIGLIST;
            DisplayActivityconfig(ACTIVITYCONFIG_BLL.MyBLL.DAL.SelectBy_PK(rec.ID));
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
                ckbIsActive.Checked = true;
                
            }
            else
            {
                ACTIVITYCONFIG rec = GetCurrentActivityconfig();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                ACTIVITYCONFIG_BLL.MyBLL.Save(rec);
                DisplayActivityconfig(rec);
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
                 ACTIVITYCONFIG rec = GetCurrentActivityconfig();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    ACTIVITYCONFIG_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT !", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                ACTIVITYCONFIG rec = GetCurrentActivityconfig();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ACTIVITYCONFIG_BLL.MyBLL.Save(rec);                   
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
				if(txtId.Text != "")
					DisplayActivityconfig(ACTIVITYCONFIG_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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





