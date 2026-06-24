
/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PIM.Properties;
using Securities.Entities;
using Securities.Entities.Queries;
using Securities.UtilityClasses;
using Securities.DataAccessLogic;
using Securities.DataAccessLogic.Queries;
using Securities.BusinessLogicLayer;
using UtilityClasses;

namespace Securities.UI_Forms
{
    public partial class ROLEUSER_UI : XtraForm
    {   
        public ROLEUSER_UI()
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
			txtUSERID.Text = "";
			txtROLEID.Text = "";
			dtpASSIGNEDDATE.EditValue = DateTime.Now;
			ckbISACTIVE.Checked = false;
			txtREMARKS.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {
			txtID.Properties.ReadOnly = state;
			txtUSERID.Properties.ReadOnly = state;
			txtROLEID.Properties.ReadOnly = state;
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
        private ROLEUSER GetCurrentROLEUSER()
        {
            ROLEUSER rec = new ROLEUSER();
			if (!(string.IsNullOrEmpty(txtID.Text)))
				rec.ID = int.Parse(txtID.Text);
			if (!(string.IsNullOrEmpty(txtUSERID.Text)))
				rec.USERID = int.Parse(txtUSERID.Tag.ToString());
			if (!(string.IsNullOrEmpty(txtROLEID.Text)))
				rec.ROLEID = int.Parse(txtROLEID.Tag.ToString());
			rec.ASSIGNEDDATE = dtpASSIGNEDDATE.DateTime;
			rec.ISACTIVE = ckbISACTIVE.Checked;
			rec.REMARKS = txtREMARKS.Text;
            return rec;
        }
     
        private void DisplayROLEUSER(ROLEUSER rec)
        {
			if(rec.ID != null)
				txtID.Text = rec.ID.ToString();
            if (rec.USERID != null)
            {
                txtUSERID.Text = rec.INNER_USER.NAME;
                txtUSERID.Tag = rec.USERID;
            }
            if (rec.ROLEID != null)
            {
                txtROLEID.Text = rec.INNER_ROLESINFO.NAME;
                txtROLEID.Tag = rec.ROLEID;
            }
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
            frm.SearchSource = ROLES_USERS_LISTING_DAL.GetRoleUsersListing();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ROLES_USERS_LISTING rec = e.SelectedObject as ROLES_USERS_LISTING;
            if(rec != null)
            DisplayROLEUSER(ROLEUSER_DAL.Singleton_Instance.SelectBy_PK(rec.ID));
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
                ROLEUSER rec = GetCurrentROLEUSER();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                ROLEUSER_BLL.MyBLL.Save(rec);
                DisplayROLEUSER(rec);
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
                 ROLEUSER rec = GetCurrentROLEUSER();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    ROLEUSER_BLL.MyBLL.Save(rec);					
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
                ROLEUSER rec = GetCurrentROLEUSER();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ROLEUSER_BLL.MyBLL.Save(rec);                    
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
					DisplayROLEUSER(ROLEUSER_DAL.Singleton_Instance.SelectBy_PK(int.Parse(txtID.Text)));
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

        private void txtUSERID_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSource = USER_DAL.Singleton_Instance.Select_All();
            frm.SearchSelection += new SearchSelectionHandler(frm_UserSelection);
            frm.Visible = true;
        }

        void frm_UserSelection(object sender, SearchSelectionEventArg e)
        {
            USER usr = e.SelectedObject as USER;
            txtUSERID.Text = usr.NAME;
            txtUSERID.Tag = usr.ID;
        }

        private void txtROLEID_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSource = ROLES_LISTING_APPLICATIONWISE_DAL.GetApplicationwiseRolesListing();
            frm.SearchSelection +=new SearchSelectionHandler(frm_RoleSelection);
            frm.Visible = true;
        }
        void frm_RoleSelection(object sender, SearchSelectionEventArg e)
        {
            ROLES_LISTING_APPLICATIONWISE role = e.SelectedObject as ROLES_LISTING_APPLICATIONWISE;
            txtROLEID.Text = role.ROLENAME;
            txtROLEID.Tag = role.ROLEID;
        }
      
    }
}





