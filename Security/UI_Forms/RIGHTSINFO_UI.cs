
/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
 
using Securities.Entities;
using Securities.UtilityClasses;
using Securities.DataAccessLogic;
using System.Collections.Generic;
using Securities.BLL;
using Securities.BusinessLogicLayer;
using UtilityClasses;

//using PIM.BusinessLogicLayer;

namespace Securities.UI_Forms
{
    public partial class RIGHTSINFO_UI : XtraForm
    {
        public RIGHTSINFO_UI()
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
            txtFORMNAME.Text = "";
            txtCONTROLNAME.Text = "";
            txtCONTROLTYPE.Text = "";
            txtAPPID.Text = "";
            txtAPPID.Tag = null;
            txtREMARKS.Text = "";
            imglstAssignedRoles.DataSource = null;
            imglstAllRoles.DataSource = null;
        }
    
        private void SetControlsReadOnly(bool state)
        {            
            txtFORMNAME.Properties.ReadOnly = state;
            txtFORMNAME.Properties.Buttons[0].Enabled = !state;
            txtCONTROLNAME.Properties.ReadOnly = state;
            txtCONTROLNAME.Properties.Buttons[0].Enabled = !state;
            txtCONTROLTYPE.Properties.ReadOnly = state;
            txtAPPID.Properties.ReadOnly = state;
            txtAPPID.Enabled = !state;
            txtREMARKS.Properties.ReadOnly = state;
            imglstAllRoles.Enabled = !state;
            imglstAssignedRoles.Enabled = !state;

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
     
        private RIGHTSINFO GetCurrentRIGHTSINFO()
        {
            RIGHTSINFO rec = new RIGHTSINFO();
            if (!(string.IsNullOrEmpty(txtID.Text)))
                rec.ID = int.Parse(txtID.Text);
            rec.FORMNAME = txtFORMNAME.Text;
            rec.CONTROLNAME = txtCONTROLNAME.Text;
            rec.CONTROLTYPE = txtCONTROLTYPE.Text;
            if (!(string.IsNullOrEmpty(txtAPPID.Text)))
                rec.APPID = int.Parse(txtAPPID.Tag.ToString());
            rec.REMARKS = txtREMARKS.Text;
            return rec;
        }

        private void DisplayRelevantRoles(int? rightID)
        {
            imglstAllRoles.DataSource = ROLESINFO_DAL.Singleton_Instance.Select_All();
            imglstAllRoles.DisplayMember = "NAME";
            imglstAllRoles.ValueMember = "ID";

            List<ROLESINFO> rlsInfo = ROLESINFO_DAL.Singleton_Instance.GetActiveRolesbyRight(rightID);
            imglstAssignedRoles.DataSource = rlsInfo;
            imglstAssignedRoles.DisplayMember = "NAME";
            imglstAssignedRoles.ValueMember = "ID";

        }
   
        private void DisplayRIGHTSINFO(RIGHTSINFO rec)
        {
            if (rec.ID != null)
            {
                txtID.Text = rec.ID.ToString();
                DisplayRelevantRoles(rec.ID);

            }
            txtFORMNAME.Text = rec.FORMNAME;
            txtCONTROLNAME.Text = rec.CONTROLNAME;
            txtCONTROLTYPE.Text = rec.CONTROLTYPE;
            if (rec.APPID != null)
            {
                APPLICATION app = APPLICATION_DAL.Singleton_Instance.SelectBy_PK(rec.APPID);
                txtAPPID.Text = app.NAME;
                txtAPPID.Tag = app.ID;
            }
            else
            {
                txtAPPID.Text = "";
                txtAPPID.Tag = null;
            }
            txtREMARKS.Text = rec.REMARKS;
        }

        #endregion

        #region  "Search Activities"

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection += new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.RIGHTSINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            RIGHTSINFO rec = e.SelectedObject as RIGHTSINFO;
            DisplayRIGHTSINFO(rec);
            SetControlsReadOnly(true);
        }

        #endregion

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "Add New")
            {
                this.ClearControls();
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnAdd.Name, true);
                this.btnAdd.Text = "Save Item";
                this.txtAPPID.Text = DataAccessLogic.APPLICATION_DAL.Singleton_Instance.SelectBy_PK(AppLevelInstance.ApplicationID).NAME;
                this.txtAPPID.Tag = AppLevelInstance.ApplicationID;                
            }
            else
            {
                RIGHTSINFO rec = GetCurrentRIGHTSINFO();
                rec.CurrentState = RECORDSTATE.Record_Added;
                RIGHTSINFO_BLL.MyBLL.Save(rec);
                DisplayRIGHTSINFO(rec);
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
                RIGHTSINFO rec = GetCurrentRIGHTSINFO();
                if (rec.ID != null)
                {
                    rec.CurrentState = RECORDSTATE.Record_Updated;
                    RIGHTSINFO_BLL.MyBLL.Save(rec);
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
                RIGHTSINFO rec = GetCurrentRIGHTSINFO();
                if (rec.ID != null)
                {
                    rec.CurrentState = RECORDSTATE.Record_Deleted;
                    RIGHTSINFO_BLL.MyBLL.Save(rec);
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
                    DisplayRIGHTSINFO(RIGHTSINFO_DAL.Singleton_Instance.SelectBy_PK(int.Parse(txtID.Text)));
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

        private void txtAPPID_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection += new SearchSelectionHandler(frm_ApplicationSelection);
            frm.SearchSource = APPLICATION_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }
        public void frm_ApplicationSelection(object sender, SearchSelectionEventArg e)
        {
            APPLICATION rec = e.SelectedObject as APPLICATION;
            txtAPPID.Text = rec.NAME;
            txtAPPID.Tag = rec.ID;
        }
        private void btnAddRole_Click(object sender, EventArgs e)
        {
            try
            {
                if ((imglstAllRoles.SelectedItem as ROLESINFO) != null)
                {
                    if (!(string.IsNullOrEmpty(txtID.Text)))
                    {
                        ROLESINFO selectedRole = (imglstAllRoles.SelectedItem as ROLESINFO);
                        ROLERIGHT rlrgt = new ROLERIGHT();
                        rlrgt.ROLEID = selectedRole.ID;
                        rlrgt.RIGHTID = int.Parse(txtID.Text);
                        rlrgt.ASSIGNEDDATE = DateTime.Now;
                        rlrgt.ISACTIVE = true;
                        rlrgt.CurrentState = RECORDSTATE.Record_Added;
                        ROLERIGHT_BLL.MyBLL.Save(rlrgt);
                        DisplayRIGHTSINFO(RIGHTSINFO_DAL.Singleton_Instance.SelectBy_PK(int.Parse(txtID.Text)));
                    }

                }
            }
            catch (Exception ee)
            {
                CommonTasks.ShowPopup(ee.Message);
            }
        }

        private void btnRemoveRole_Click(object sender, EventArgs e)
        {
            try
            {
                if ((imglstAssignedRoles.SelectedItem as ROLESINFO) != null)
                {
                    if (!(string.IsNullOrEmpty(txtID.Text)))
                    {
                        ROLESINFO selectedRole = (imglstAssignedRoles.SelectedItem as ROLESINFO);
                        ROLERIGHT_DAL.Singleton_Instance.DeleteRoleFromRight(selectedRole.ID, int.Parse(txtID.Text));
                        DisplayRIGHTSINFO(RIGHTSINFO_DAL.Singleton_Instance.SelectBy_PK(int.Parse(txtID.Text)));
                    }
                }
            }
            catch (Exception ee)
            {
                CommonTasks.ShowPopup(ee.Message);
            }
        }

        private void txtFORMNAME_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            txtCONTROLTYPE.Text = "";
            txtCONTROLNAME.Text = "";
            DYNAMIC_SELECTOR_UI frm = new DYNAMIC_SELECTOR_UI();
            frm.NodeSelectionNotify += new SelectionNotificationHandler(frm_FormSelected);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
        }

        void frm_FormSelected(object sender, SelectionEventArgs e)
        {
            if (!(string.IsNullOrEmpty(e.SelectedObject.ToString())))
            {
                txtFORMNAME.Text = e.SelectedObject.ToString();
            }
        }

        private void txtCONTROLNAME_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            DYNAMIC_SELECTOR_UI frm = null;
            if (string.IsNullOrEmpty(txtFORMNAME.Text) || string.IsNullOrEmpty(txtCONTROLTYPE.Text))
            {
                txtCONTROLNAME.ErrorText = " Please Validate Pre-Requisites !";
            }
            else
            {
                frm = new DYNAMIC_SELECTOR_UI(txtFORMNAME.Text,txtCONTROLTYPE.Text);
                frm.NodeSelectionNotify += new SelectionNotificationHandler(frm_ControlSelected);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowDialog();
            }
        }
        void frm_ControlSelected(object sender, SelectionEventArgs e)
        {
            if (!(string.IsNullOrEmpty(e.SelectedObject.ToString())))
            {
                txtCONTROLNAME.Text = e.SelectedObject.ToString();
            }
        }
    }
}





