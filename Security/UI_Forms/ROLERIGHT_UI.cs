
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
using Securities.DataAccessLogic.Queries;
using Securities.Entities.Queries;

namespace Securities.UI_Forms
{
    public partial class ROLERIGHT_UI : XtraForm
    {   
        public ROLERIGHT_UI()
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
			txtROLEID.Text = "";
			txtRIGHTID.Text = "";
			dtpASSIGNEDDATE.EditValue = DateTime.Now;
			ckbISACTIVE.Checked = false;
			txtREMARKS.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {
			txtID.Properties.ReadOnly = state;
			txtROLEID.Properties.ReadOnly = state;
			txtRIGHTID.Properties.ReadOnly = state;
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
        private ROLERIGHT GetCurrentROLERIGHT()
        {
            ROLERIGHT rec = new ROLERIGHT();
			if (!(string.IsNullOrEmpty(txtID.Text)))
				rec.ID = int.Parse(txtID.Text);
			if (!(string.IsNullOrEmpty(txtROLEID.Text)))
				rec.ROLEID = int.Parse(txtROLEID.Tag.ToString());
			if (!(string.IsNullOrEmpty(txtRIGHTID.Text)))
				rec.RIGHTID = int.Parse(txtRIGHTID.Tag.ToString());
			rec.ASSIGNEDDATE = dtpASSIGNEDDATE.DateTime;
			rec.ISACTIVE = ckbISACTIVE.Checked;
			rec.REMARKS = txtREMARKS.Text;
            return rec;
        }
     
        private void DisplayROLERIGHT(ROLERIGHT rec)
        {
			if(rec.ID != null)
				txtID.Text = rec.ID.ToString();
            if (rec.ROLEID != null)
            {
                txtROLEID.Text = ROLESINFO_DAL.Singleton_Instance.SelectBy_PK(rec.ROLEID).NAME;
                txtROLEID.Tag = rec.ROLEID;
            }
            if (rec.RIGHTID != null)
            {
                txtRIGHTID.Text = RIGHTSINFO_DAL.Singleton_Instance.SelectBy_PK(rec.RIGHTID).CONTROLNAME;
                txtRIGHTID.Tag = rec.RIGHTID;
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
            frm.SearchSource = ROLES_RIGHTS_LISTING_DAL.GetRoleRightListing();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ROLES_RIGHTS_LISTING rec = e.SelectedObject as ROLES_RIGHTS_LISTING;
            if(rec.ID != null)
                DisplayROLERIGHT( ROLERIGHT_DAL.Singleton_Instance.SelectBy_PK(rec.ID));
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
                ROLERIGHT rec = GetCurrentROLERIGHT();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                ROLERIGHT_BLL.MyBLL.Save(rec);
                DisplayROLERIGHT(rec);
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
                 ROLERIGHT rec = GetCurrentROLERIGHT();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    ROLERIGHT_BLL.MyBLL.Save(rec);					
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
                ROLERIGHT rec = GetCurrentROLERIGHT();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ROLERIGHT_BLL.MyBLL.Save(rec);                    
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
					DisplayROLERIGHT(ROLERIGHT_DAL.Singleton_Instance.SelectBy_PK(int.Parse(txtID.Text)));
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

        private void txtROLEID_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection += new SearchSelectionHandler(ApplicationwiseRolesSearch);
            frm.SearchSource = ROLES_LISTING_APPLICATIONWISE_DAL.GetApplicationwiseRolesListing();
            frm.Visible = true;
        }

        void ApplicationwiseRolesSearch(object sender, SearchSelectionEventArg e)
        {
            ROLES_LISTING_APPLICATIONWISE role = e.SelectedObject as ROLES_LISTING_APPLICATIONWISE;
            txtROLEID.Text = role.ROLENAME;
            txtROLEID.Tag = role.ROLEID;
        }

        private void txtRIGHTID_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection += new SearchSelectionHandler(ApplicationwiseRightSearch);
            frm.SearchSource = RIGHTS_LISTING_APPLICATIONWISE_DAL.GetApplicationwiseRightsListing();
            frm.Visible = true;
        }
        void ApplicationwiseRightSearch(object sender, SearchSelectionEventArg e)
        {
            RIGHTS_LISTING_APPLICATIONWISE right = e.SelectedObject as RIGHTS_LISTING_APPLICATIONWISE;
            txtRIGHTID.Text = right.CONTROLNAME;
            txtRIGHTID.Tag = right.RIGHTID;
        }
      
    }
}





