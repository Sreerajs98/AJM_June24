/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using GenericUtils.SearchControls;
using AJM.Properties;
using Securities.Entities;
using Securities.UtilityClasses;
using Securities.BusinessLogicLayer;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace Securities.UI_Forms
{
    public partial class ROLE_UI : XtraForm
    {
        int? InMemId = null;

        public ROLE_UI()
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
			txtName.Text = "";
			txtDescription.Text = "";
			ckbIsactive.Checked = false;
			ldtApp.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtName.Properties.ReadOnly = state;
			txtDescription.Properties.ReadOnly = state;
			ckbIsactive.Properties.ReadOnly = true;
			ldtApp.Properties.ReadOnly = true;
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
        private ROLE GetCurrentRole()
        {
            ROLE rec = new ROLE();
            rec.ID = InMemId;
			rec.NAME = txtName.Text;
			rec.DESCRIPTION = txtDescription.Text;
			rec.ISACTIVE = ckbIsactive.Checked;

            if (ldtApp.EditValue != null)
                rec.APPID = int.Parse(ldtApp.EditValue.ToString());
            else
                rec.APPID = null;
			if (!(string.IsNullOrEmpty(ldtApp.Text)))
				rec.APPID = int.Parse(ldtApp.Text);
            return rec;
        }
     
        private void DisplayRole(ROLE rec)
        {
            InMemId = rec.ID;
			txtName.Text = rec.NAME;
			txtDescription.Text = rec.DESCRIPTION;
			ckbIsactive.Checked = rec.ISACTIVE==true?true:false;
            if (rec.APPID != null)
                ldtApp.EditValue = rec.APPID;
            else
                ldtApp.EditValue = null;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.ROLE_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ROLE rec = e.SelectedObject as ROLE;
            DisplayRole(rec);
            SetControlsReadOnly(true);
            tabbedControlGroup1.SelectedTabPage = tabbedControlGroup1.TabPages[0];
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

                ROLE role = new ROLE();
                role.APPID = 1;
                role.ISACTIVE = true;
                DisplayRole(role);
            }
            else
            {
                ROLE rec = GetCurrentRole();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                ROLE_BLL.MyBLL.Save(rec);
                DisplayRole(rec);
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
                 ROLE rec = GetCurrentRole();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    ROLE_BLL.MyBLL.Save(rec);					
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
                ROLE rec = GetCurrentRole();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ROLE_BLL.MyBLL.Save(rec);                   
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
				if(InMemId != null)
					DisplayRole(ROLE_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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

        private void btniAddPermission_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(InMemId != null)
            {
                ROLEPERMISSION_UI frm = new ROLEPERMISSION_UI(InMemId);
                frm.ShowDialog();
                RefreshUserPermissionsGrid();
            }
        }
        private void tabbedControlGroup1_SelectedPageChanged(object sender, DevExpress.XtraLayout.LayoutTabPageChangedEventArgs e)
        {
            if (e.Page.Text == "Role Permissions")
            {
                RefreshUserPermissionsGrid();
            }
        }

        private void RefreshUserPermissionsGrid()
        {
            if (InMemId != null)
                gcPermissions.DataSource = ROLEPERMISSION_BLL.MyBLL.DAL.Select_RolePermissions(InMemId);
            else
                CommonTasks.ShowPopup("Please Select a Valid User before Proceeding. !");

        }
      
    }
}





