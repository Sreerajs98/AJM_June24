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
using Securities.BLL;
using System.Linq;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using System.Collections.Generic;
using Securities.DataAccessLogic;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace Securities.UI_Forms
{
    public partial class USER_UI : XtraForm
    {
        int? InMemId = null;

        
        public USER_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            gcUserRoles.DataSource = new List<USERROLE>();
            gclmnRoleName.ColumnEdit = CommonTasks.GetRepItemLookup(ROLE_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
            
        }
        private void ClearControls()
        {
			txtName.Text = "";
			txtPassword.Text = "";
			txtEmpno.Text = "";
			ckbIsactive.Checked = false;
			txtRemarks.Text = "";
            txtEmail.Text = "";
            gcUserRoles.DataSource = new List<USERROLE>();
            tabbedControlGroup1.SelectedTabPage = tabbedControlGroup1.TabPages[0];

        }
        private void SetControlsReadOnly(bool state)
        {			
			txtName.Properties.ReadOnly = state;
			txtPassword.Properties.ReadOnly = state;
			txtEmpno.Properties.ReadOnly = state;		
			txtRemarks.Properties.ReadOnly = state;
            txtEmail.Properties.ReadOnly = state;
            ckbIsactive.Properties.ReadOnly = true;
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
        private USER GetCurrentUser()
        {
            USER rec = new USER();
            rec.ID = InMemId;
			rec.NAME = txtName.Text;
            rec.PASSWORD = SecurityManagement.EncryptString(txtPassword.Text.ToUpper());
			rec.EMPNO = txtEmpno.Text;
            rec.EMAIL = txtEmail.Text;
			rec.ISACTIVE = ckbIsactive.Checked;
			rec.REMARKS = txtRemarks.Text;
            return rec;
        }
     
        private void DisplayUser(USER rec)
        {
            InMemId = rec.ID;
			txtName.Text = rec.NAME;
            txtPassword.Text = SecurityManagement.DeCryptString(rec.PASSWORD);
			txtEmpno.Text = rec.EMPNO;
            txtEmail.Text = rec.EMAIL;
			ckbIsactive.Checked = rec.ISACTIVE==true?true:false;
			txtRemarks.Text = rec.REMARKS;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = USER_BLL.MyBLL.DAL.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            USER rec = e.SelectedObject as USER;
            DisplayUser(rec);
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
                ckbIsactive.Checked = true;
                InMemId = null;
            }
            else
            {
                USER rec = GetCurrentUser();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                USER_BLL.MyBLL.Save(rec);
                DisplayUser(rec);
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
                 USER rec = GetCurrentUser();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    USER_BLL.MyBLL.Save(rec);					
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
                USER rec = GetCurrentUser();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    USER_BLL.MyBLL.Save(rec);                   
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
					DisplayUser(USER_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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

        private void btniAssignRole_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(InMemId != null)
            {                
                SEARCHFORM_UI frm = new SEARCHFORM_UI();
                frm.SearchSelection += new SearchSelectionHandler(OnRoleSearchSelection);
                frm.SearchSource = ROLE_BLL.MyBLL.DAL.Select_All();
                frm.Visible = true;
            }
            else
                CommonTasks.ShowPopup("Please Select a Valid User before Proceeding. !");
        }

        public void OnRoleSearchSelection(object sender, SearchSelectionEventArg e)
        {
            ROLE role = e.SelectedObject as ROLE;
            if (role != null)
            {
                try
                {
                    USERROLE_BLL.MyBLL.AssignUserRole(InMemId, role.ID);
                    RefreshUserRolesGrid();
                }
                catch(Exception ee)
                {
                    CommonTasks.ShowPopup(ee.Message);
                }              
            }
        }
       
        private void tabbedControlGroup1_SelectedPageChanged(object sender, DevExpress.XtraLayout.LayoutTabPageChangedEventArgs e)
        {
            if(e.Page.Text == "User Roles")
            {
                RefreshUserRolesGrid();
            }
        }

        private void RefreshUserRolesGrid()
        {
            if (InMemId != null)
                gcUserRoles.DataSource = USERROLE_BLL.MyBLL.DAL.SelectByFK_Userid(InMemId);
            else
                CommonTasks.ShowPopup("Please Select a Valid User before Proceeding. !");            
        }
        private void gvRolePermissions_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvUserRoles.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmUnAssignRole = new DXMenuItem("UnAssign Role", OnUnAssignRoleClicked, AJM.Properties.Resources.Cancel_16);
                e.Menu.Items.Add(mitmUnAssignRole);
                
            }
        }
        private void OnUnAssignRoleClicked(object sender, EventArgs e)
        {
            var roleUser = gvUserRoles.GetFocusedRow() as USERROLE ;
            if (roleUser != null)
            {
                roleUser.CurrentState = RECORDSTATE.Record_Deleted;
                USERROLE_BLL.MyBLL.Save(roleUser);
                RefreshUserRolesGrid();
            }
        }
    }
}





