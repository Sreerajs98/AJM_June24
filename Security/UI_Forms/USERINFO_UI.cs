
/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
 
using PIM.Properties;
using Securities.Entities;
using Securities.Entities.Queries;
using UtilityClasses;
using Securities.BLL;
using Securities.BusinessLogicLayer;
using Securities.DataAccessLogic.Queries;
using Securities.DataAccessLogic;
using Securities.UtilityClasses;

namespace Securities.UI_Forms
{
    public partial class USER_UI : XtraForm
    {   
        public USER_UI()
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
        }
        private void ClearControls()
        {
			txtID.Text = "";
			txtNAME.Text = "";
			txtPASSWORD.Text = "";
			txtEMPNO.Text = "";
			ckbISACTIVE.Checked = false;
			txtREMARKS.Text = "";
            rdgUserType.DeselectAll();
            txtEMPNO.ErrorText = "";
            txtNAME.ErrorText = "";
            txtPASSWORD.ErrorText = "";
        }
        private void SetControlsReadOnly(bool state)
        {
            txtID.Properties.ReadOnly = true;
			txtNAME.Properties.ReadOnly = state;
			txtPASSWORD.Properties.ReadOnly = state;
			txtEMPNO.Properties.ReadOnly = state;
			ckbISACTIVE.Properties.ReadOnly = state;
            txtREMARKS.Properties.ReadOnly = state;
            rdgUserType.Properties.ReadOnly = state;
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
                    btnAdd.Text = "Add New";
                    btnUpdate.Text = "Update";
                    btnDelete.Text = "Delete";
                    break;
            }
        }
        private USER GetCurrentUSER()
        {
            USER rec = new USER();
			if (!(string.IsNullOrEmpty(txtID.Text)))
				rec.ID = int.Parse(txtID.Text);     
			rec.NAME = txtNAME.Text;
			rec.PASSWORD = SecurityManagement.EncryptString(txtPASSWORD.Text.ToUpper());
            if (rdgUserType.EditValue.ToString() == "HR")
                rec.EMPNO = txtEMPNO.Text;
            else
                rec.EMPNO = null;
			rec.ISACTIVE = ckbISACTIVE.Checked;
			rec.REMARKS = txtREMARKS.Text;
            return rec;
        }
     
        private void DisplayUSER(USER rec)
        {
			if(rec.ID != null)
				txtID.Text = rec.ID.ToString();
			txtNAME.Text = rec.NAME;
			txtPASSWORD.Text = SecurityManagement.DeCryptString(rec.PASSWORD);
            if (!(string.IsNullOrEmpty(rec.EMPNO)))
            {
                rdgUserType.EditValue = "HR";
                txtEMPNO.Text = rec.EMPNO;
            }
            else
            {
                rdgUserType.EditValue = "APP";
                DisplayEmployeeInfo(null);
            }
			ckbISACTIVE.Checked = rec.ISACTIVE;
			txtREMARKS.Text = rec.REMARKS;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.USER_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            USER rec = e.SelectedObject as USER;
            DisplayUSER(rec);
            SetControlsReadOnly(true);           
        }

        #endregion 
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "Add New")
            {
                this.ClearControls();
                this.SetControlsReadOnly(true);
                this.SetButtonsActiviation(btnAdd.Name,true);
                this.btnAdd.Text = "Save Item";
                this.rdgUserType.Properties.ReadOnly = false;
                this.rdgUserType.EditValue = "HR";
                this.ckbISACTIVE.Checked = true;
                DisplayEmployeeInfo(null);
            }
            else
            {
                if (ValidInputs())
                {
                    USER rec = GetCurrentUSER();
                    rec.CurrentState = RECORDSTATE.Record_Added;
                    USER_BLL.MyBLL.Save(rec);
                    DisplayUSER(rec);
                    this.SetControlsReadOnly(true);
                    this.SetButtonsActiviation(btnAdd.Name, false);
                    this.btnAdd.Text = "Add New";
                }
                //else
                //    CommonTasks.ShowPopup("Validate Your Inputs !");
            }
        }    
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (btnUpdate.Text == "Update")
            {
                this.btnUpdate.Text = "Apply Changes";
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnUpdate.Name, true);
            }
            else
            {
                if (ValidInputs())
                {
                    USER rec = GetCurrentUSER();
                    if (rec.ID != null)
                    {
                        rec.CurrentState = RECORDSTATE.Record_Updated;
                        USER_BLL.MyBLL.Save(rec);
                        this.SetButtonsActiviation(btnUpdate.Name, false);
                        this.SetControlsReadOnly(true);
                        this.btnUpdate.Text = "Update";
                    }
                    else
                        MessageBox.Show("Please Select a Valid Record to Update ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (btnDelete.Text == "Delete")            
            {   
                this.btnDelete.Text = "Confirm Delete";                
                this.SetButtonsActiviation(btnDelete.Name, true);               
            }
            else
            {
                USER rec = GetCurrentUSER();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    USER_BLL.MyBLL.Save(rec);                    
                    this.btnDelete.Text = "Delete";
                    this.ClearControls();
                    this.SetButtonsActiviation(btnDelete.Name, false);
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Delete ", "Alert !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (btnUpdate.Text == "Apply Changes" || btnDelete.Text == "Confirm Delete")
            {
                if (txtID.Text != "")
                {
                    int id = int.Parse(txtID.Text);
                    this.ClearControls();
                    USER usr = USER_DAL.Singleton_Instance.SelectBy_PK(id);
                    DisplayUSER(usr);
                    DisplayEmployeeInfo(ERP_EMPLOYEES_ONJOB_DAL.GetOnJob_ERP_Employee(usr.EMPNO));
                }
            }
            else
            {
                this.ClearControls();
                DisplayEmployeeInfo(null);
            }
            this.SetControlsReadOnly(true);
            this.SetButtonsActiviation(btnCancel.Name, false);
        }
        
        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioGroup1_Properties_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.SetControlsReadOnly(false);
            if (rdgUserType.EditValue.ToString() == "APP")
            {
                txtEMPNO.Properties.ReadOnly = true;
                lciEmpDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;                
                DisplayEmployeeInfo(null);
                layoutControl1.Enabled = false;
            }
            else
            {
                txtEMPNO.Properties.ReadOnly = false;
                lciEmpDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                layoutControl1.Enabled = true;
            }
        }
        private bool ValidInputs()
        {
            bool IsValid = true;
            if (string.IsNullOrEmpty(txtNAME.Text))
            {
                txtNAME.ErrorText = "Please Validate Your Input !";
                txtNAME.ErrorIconAlignment = ErrorIconAlignment.MiddleRight;
                IsValid = false;
            }
            else
                txtNAME.ErrorText = "";
            if (string.IsNullOrEmpty(txtPASSWORD.Text))
            {
                txtPASSWORD.ErrorText = "Please Validate Your Input !";
                txtPASSWORD.ErrorIconAlignment = ErrorIconAlignment.MiddleRight;
                IsValid = false;
            }
            else
                txtPASSWORD.ErrorText = "";
            if (rdgUserType.EditValue.ToString() == "HR")
            {
                if (string.IsNullOrEmpty(txtEMPNO.Text))
                {
                    txtEMPNO.ErrorText = "Please Validate Employee Number !";
                    txtEMPNO.ErrorIconAlignment = ErrorIconAlignment.MiddleRight;
                    IsValid = false;
                }
                else
                    txtEMPNO.ErrorText = "";
            }
            return IsValid;
        }

        private void txtEMPNO_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection+=new SearchSelectionHandler(emp_SearchSelection);
            frm.SearchSource = ERP_EMPLOYEES_ONJOB_DAL.GetOnJob_ERP_EmployeesListing();
            frm.Visible = true;
        }
        public void emp_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ERP_EMPLOYEES_ONJOB emp = e.SelectedObject as ERP_EMPLOYEES_ONJOB;
            DisplayEmployeeInfo(emp);           
        }
        private void DisplayEmployeeInfo(ERP_EMPLOYEES_ONJOB emp)
        {
            if (emp != null)
            {
                txtEMPNO.Text = emp.EMPLOYEE_NUMBER;
                txtEmpName.Text = emp.EMP_NAME;
                txtEmpDept.Text = emp.DEPARTMENT;
                txtEmpPosition.Text = emp.POSITION;
                txtEmpPhoneNo.Text = emp.PHONE_NUMBER;
                txtEmpEmailAdd.Text = emp.EMAIL_ADDRESS;
                dtpEffectiveStart.EditValue = emp.EFFECTIVE_START_DATE;
                dtpEffectiveEnd.EditValue = emp.EFFECTIVE_END_DATE;
                peEmpImage.Image = ERP_EMPLOYEES_ONJOB_DAL.GetEmployeePhoto(emp.EMPLOYEE_NUMBER);
            }
            else
            {
                txtEMPNO.Text = "";
                txtEmpName.Text = "";
                txtEmpDept.Text = "";
                txtEmpEmailAdd.Text = "";
                txtEmpPhoneNo.Text = "";
                txtEmpPosition.Text = "";
                dtpEffectiveEnd.EditValue = null;
                dtpEffectiveStart.EditValue = null;
                peEmpImage.Image = null;
            }

        }

        private void txtEMPNO_Properties_EditValueChanged(object sender, EventArgs e)
        {
            if (txtEMPNO.Text != "")
            {
                ERP_EMPLOYEES_ONJOB emp = ERP_EMPLOYEES_ONJOB_DAL.GetOnJob_ERP_Employee(txtEMPNO.Text);
                DisplayEmployeeInfo(emp);
                
            }
        }

    }
}





