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
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class STATUSCONFIG_UI : XtraForm
    {            
        
        public STATUSCONFIG_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtWorkflow, WORKFLOW_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
            CommonTasks.GetLookupEdit(ldtEmailGroup, EMAILGROUP_BLL.MyBLL.DAL.Select_All(), "EMAILGROUPNAME", "ID");

            cmbDepartment.Properties.Items.AddRange(Enum.GetValues(typeof(Departments)));         
            cmbDepartment.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            cmbSourceType.Properties.Items.AddRange(Enum.GetValues(typeof(SourceTypes))); 
            cmbSourceType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtStatusCode.Text = "";
			txtStatusDesc.Text = "";
			cmbDepartment.Text = "";
			cmbSourceType.Text = "";
			ldtWorkflow.EditValue = null;
            ldtEmailGroup.EditValue = null;
			ckbUserSelectable.Checked = false;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;
			txtStatusCode.Properties.ReadOnly = state;
			txtStatusDesc.Properties.ReadOnly = state;
			cmbDepartment.Properties.ReadOnly = state;
			cmbSourceType.Properties.ReadOnly = state;
			ldtWorkflow.Properties.ReadOnly = state;
			ldtEmailGroup.Properties.ReadOnly = state;
			ckbUserSelectable.Properties.ReadOnly = state;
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
        private STATUSCONFIG GetCurrentStatusactionsconfig()
        {
            STATUSCONFIG rec = new STATUSCONFIG();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.STATUSCODE = txtStatusCode.Text;
			rec.STATUSDESC = txtStatusDesc.Text;
			rec.DEPARTMENT = cmbDepartment.Text;
			rec.SOURCETYPE = cmbSourceType.Text;

            if (ldtWorkflow.EditValue != null)
                rec.WORKFLOWID = int.Parse(ldtWorkflow.EditValue.ToString());
            else
                rec.WORKFLOWID = null;

            if (ldtEmailGroup.EditValue != null)
                rec.EMAILGROUPID = int.Parse(ldtEmailGroup.EditValue.ToString());
            else
                rec.EMAILGROUPID = null;

			rec.USERSELECTABLE = ckbUserSelectable.Checked;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayStatusactionsconfig(STATUSCONFIG rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			txtStatusCode.Text = rec.STATUSCODE;
			txtStatusDesc.Text = rec.STATUSDESC;
			cmbDepartment.Text = rec.DEPARTMENT;
			cmbSourceType.Text = rec.SOURCETYPE;

            if (rec.WORKFLOWID != null)
                ldtWorkflow.EditValue = rec.WORKFLOWID;
            else
                ldtWorkflow.EditValue = null;

            if (rec.EMAILGROUPID != null)
                ldtEmailGroup.EditValue = rec.EMAILGROUPID;
            else
                ldtEmailGroup.EditValue = null;

            ckbUserSelectable.Checked = rec.USERSELECTABLE == true ? true : false;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.STATUSCONFIG_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            STATUSCONFIG rec = e.SelectedObject as STATUSCONFIG;
            DisplayStatusactionsconfig(rec);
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
                ckbUserSelectable.Checked = true;
                
            }
            else
            {
                STATUSCONFIG rec = GetCurrentStatusactionsconfig();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                STATUSCONFIG_BLL.MyBLL.Save(rec);
                DisplayStatusactionsconfig(rec);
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
                 STATUSCONFIG rec = GetCurrentStatusactionsconfig();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    STATUSCONFIG_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "  ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                STATUSCONFIG rec = GetCurrentStatusactionsconfig();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    STATUSCONFIG_BLL.MyBLL.Save(rec);                   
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
					DisplayStatusactionsconfig(STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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





