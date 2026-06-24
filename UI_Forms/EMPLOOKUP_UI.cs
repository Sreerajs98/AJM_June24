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
using Securities.BusinessLogicLayer;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class EMPLOOKUP_UI : XtraForm
    {
        bool AddOnly = false;

        public EMPLOOKUP createdEmp = null;
        
        public EMPLOOKUP_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        public EMPLOOKUP_UI(EmpTypes empType)
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
            createdEmp = null;
            btnAdd_Click(null, null);
            cmbEmpType.EditValue = empType;
            btnCancel.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            cmbEmpType.Properties.ReadOnly = true;
            AddOnly = true;
        }
        #region "UserInterface Interactions"
        
        private void InitControls()
        {            
            cmbEmpType.Properties.Items.AddRange(Enum.GetValues(typeof(AJM.Utils.EmpTypes)));
            cmbEmpType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            CommonTasks.GetLookupEdit(ldtUsersList, USER_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");

			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtEmpName.Text = "";
			txtEMPDETAILS.Text = "";
			cmbEmpType.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
            ldtUsersList.EditValue = null;
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;
			txtEmpName.Properties.ReadOnly = state;
			txtEMPDETAILS.Properties.ReadOnly = state;
            cmbEmpType.Properties.ReadOnly = state;
            ldtUsersList.Properties.ReadOnly = state;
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
        private EMPLOOKUP GetCurrentEmplookup()
        {
            EMPLOOKUP rec = new EMPLOOKUP();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.EMPNAME = txtEmpName.Text;
			rec.EMPDETAILS = txtEMPDETAILS.Text;
            if (cmbEmpType.EditValue != null)
            {
                rec.EMPTYPE = cmbEmpType.EditValue.ToString();
            }
            else
                rec.EMPTYPE = null;

            if (ldtUsersList.EditValue != null)
                rec.USERID = int.Parse(ldtUsersList.EditValue.ToString());
            else
                rec.USERID = null;
			rec.CREATEDBY = txtCreatedBy.Text;
			rec.UPDATEDBY = txtUpdatedBy.Text;
			if(dtpCreatedDate.EditValue != null)
				rec.CREATEDDATE = dtpCreatedDate.DateTime;
				else
				rec.CREATEDDATE = null;
			if(dtpUpdatedDate.EditValue != null)
				rec.UPDATEDDATE = dtpUpdatedDate.DateTime;
				else
				rec.UPDATEDDATE = null;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayEmplookup(EMPLOOKUP rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			txtEmpName.Text = rec.EMPNAME;
            txtEMPDETAILS.Text = rec.EMPDETAILS;
            if (rec.EMPTYPE != null)
            {
                cmbEmpType.EditValue = rec.EMPTYPE;
            }
            else
            {
                cmbEmpType.EditValue = null;
            }
            if (rec.USERID != null)
            {
                ldtUsersList.EditValue = rec.USERID;
            }
            else
                ldtUsersList.EditValue = null;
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
            frm.SearchSource = DataAccessLogic.EMPLOOKUP_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            EMPLOOKUP rec = e.SelectedObject as EMPLOOKUP;
            DisplayEmplookup(rec);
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
                EMPLOOKUP rec = GetCurrentEmplookup();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                EMPLOOKUP_BLL.MyBLL.Save(rec);
                DisplayEmplookup(rec);
                this.SetControlsReadOnly(true);
                this.SetButtonsActiviation(btnAdd.Name, false);
                this.btnAdd.Caption = "Add New";
                if (AddOnly)
                {
                    createdEmp = rec;
                    this.Close();
                }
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
                 EMPLOOKUP rec = GetCurrentEmplookup();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    EMPLOOKUP_BLL.MyBLL.Save(rec);					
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
                EMPLOOKUP rec = GetCurrentEmplookup();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    EMPLOOKUP_BLL.MyBLL.Save(rec);                   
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
					DisplayEmplookup(EMPLOOKUP_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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





