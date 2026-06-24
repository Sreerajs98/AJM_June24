
/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls; 
using PIM.Properties;
using Securities.Entities;
using Securities.UtilityClasses;
using Securities.DataAccessLogic;
using Securities.BusinessLogicLayer;
using UtilityClasses;

namespace Securities.UI_Forms
{
    public partial class APPLICATIONUSER_UI : XtraForm
    {   
        public APPLICATIONUSER_UI()
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			dtpASSIGNEDDATE.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpASSIGNEDDATE.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtID.Text = "";
			txtAPPID.Text = "";
			txtUSERID.Text = "";
			dtpASSIGNEDDATE.EditValue = DateTime.Now;
			ckbISACTIVE.Checked = false;
			txtREMARKS.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {
			txtID.Properties.ReadOnly = state;
			txtAPPID.Properties.ReadOnly = state;
			txtUSERID.Properties.ReadOnly = state;
			dtpASSIGNEDDATE.Properties.ReadOnly = state;
			ckbISACTIVE.Properties.ReadOnly = state;
			txtREMARKS.Properties.ReadOnly = state;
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
        private APPLICATIONUSER GetCurrentAPPLICATIONUSER()
        {
            APPLICATIONUSER rec = new APPLICATIONUSER();
			if (!(string.IsNullOrEmpty(txtID.Text)))
				rec.ID = int.Parse(txtID.Text);
			if (!(string.IsNullOrEmpty(txtAPPID.Text)))
				rec.APPID = int.Parse(txtAPPID.Text);
			if (!(string.IsNullOrEmpty(txtUSERID.Text)))
				rec.USERID = int.Parse(txtUSERID.Text);
			rec.ASSIGNEDDATE = dtpASSIGNEDDATE.DateTime;
			rec.ISACTIVE = ckbISACTIVE.Checked;
			rec.REMARKS = txtREMARKS.Text;
            return rec;
        }
     
        private void DisplayAPPLICATIONUSER(APPLICATIONUSER rec)
        {
			if(rec.ID != null)
				txtID.Text = rec.ID.ToString();
			if(rec.APPID != null)
				txtAPPID.Text = rec.APPID.ToString();
			if(rec.USERID != null)
				txtUSERID.Text = rec.USERID.ToString();
			dtpASSIGNEDDATE.EditValue = rec.ASSIGNEDDATE;
			ckbISACTIVE.Checked = rec.ISACTIVE;
			txtREMARKS.Text = rec.REMARKS;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.APPLICATIONUSER_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            APPLICATIONUSER rec = e.SelectedObject as APPLICATIONUSER;
            DisplayAPPLICATIONUSER(rec);
            SetControlsReadOnly(true);           
        }

        #endregion 
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "Add New")
            {
                this.ClearControls();
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnAdd.Name,true);
                this.btnAdd.Text = "Save Item";
            }
            else
            {
                APPLICATIONUSER rec = GetCurrentAPPLICATIONUSER();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                APPLICATIONUSER_BLL.MyBLL.Save(rec);
                DisplayAPPLICATIONUSER(rec);
                this.SetControlsReadOnly(true);
                this.SetButtonsActiviation(btnAdd.Name, false);
                this.btnAdd.Text = "Add New";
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
                 APPLICATIONUSER rec = GetCurrentAPPLICATIONUSER();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    APPLICATIONUSER_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Text = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "Alert !", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                APPLICATIONUSER rec = GetCurrentAPPLICATIONUSER();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    APPLICATIONUSER_BLL.MyBLL.Save(rec);                    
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
				if(txtID.Text != "")
					DisplayAPPLICATIONUSER(APPLICATIONUSER_DAL.Singleton_Instance.SelectBy_PK(int.Parse(txtID.Text)));
            }
            else
                this.ClearControls();
            this.SetControlsReadOnly(true);
            this.SetButtonsActiviation(btnCancel.Name, false);
        }
        
        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
      
    }
}





