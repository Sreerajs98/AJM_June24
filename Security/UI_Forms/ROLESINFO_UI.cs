
/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PIM.Properties;

using UtilityClasses;
using System.Xml;
using Securities.BusinessLogicLayer;
using Securities.Entities;
using Securities.DataAccessLogic;
using Securities.UtilityClasses;

namespace Securities.UI_Forms
{
    public partial class ROLESINFO_UI : XtraForm
    {   
        public ROLESINFO_UI()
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
			txtDESCRIPTION.Text = "";
			ckbISACTIVE.Checked = false;
			txtAPPID.Text = "";
            txtAPPID.Tag = null;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtID.Properties.ReadOnly = state;
			txtNAME.Properties.ReadOnly = state;
			txtDESCRIPTION.Properties.ReadOnly = state;
			ckbISACTIVE.Properties.ReadOnly = state;
			txtAPPID.Properties.ReadOnly = state;
            txtAPPID.Enabled = !state;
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
        private ROLESINFO GetCurrentROLESINFO()
        {
            ROLESINFO rec = new ROLESINFO();
			if (!(string.IsNullOrEmpty(txtID.Text)))
				rec.ID = int.Parse(txtID.Text);
			rec.NAME = txtNAME.Text;
			rec.DESCRIPTION = txtDESCRIPTION.Text;
			rec.ISACTIVE = ckbISACTIVE.Checked;
            if (!(string.IsNullOrEmpty(txtAPPID.Text)))
            {
                rec.APPID = int.Parse(txtAPPID.Tag.ToString());

            }
            return rec;
        }
     
        private void DisplayROLESINFO(ROLESINFO rec)
        {
			if(rec.ID != null)
				txtID.Text = rec.ID.ToString();
			txtNAME.Text = rec.NAME;
			txtDESCRIPTION.Text = rec.DESCRIPTION;
			ckbISACTIVE.Checked = rec.ISACTIVE;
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
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.ROLESINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ROLESINFO rec = e.SelectedObject as ROLESINFO;
            DisplayROLESINFO(rec);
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
                ROLESINFO rec = GetCurrentROLESINFO();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                ROLESINFO_BLL.MyBLL.Save(rec);
                DisplayROLESINFO(rec);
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
                 ROLESINFO rec = GetCurrentROLESINFO();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    ROLESINFO_BLL.MyBLL.Save(rec);					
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
                ROLESINFO rec = GetCurrentROLESINFO();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ROLESINFO_BLL.MyBLL.Save(rec);                    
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
					DisplayROLESINFO(ROLESINFO_DAL.Singleton_Instance.SelectBy_PK(int.Parse(txtID.Text)));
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
            frm.SearchSelection +=new SearchSelectionHandler(frm_ApplicationSelection);
            frm.SearchSource = APPLICATION_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }
        public void frm_ApplicationSelection(object sender, SearchSelectionEventArg e)
        {
            APPLICATION rec = e.SelectedObject as APPLICATION;
            txtAPPID.Text = rec.NAME;
            txtAPPID.Tag = rec.ID;
            
        }

    }
}





