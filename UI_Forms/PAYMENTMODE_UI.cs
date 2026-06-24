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
using GenericUtils.CustomEventsAndDeligates;

namespace AJM.UI_Forms
{
    public partial class PAYMENTMODE_UI : XtraForm
    {
        int? InMemoryId = null;

        public PAYMENTMODE_UI()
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
			txtCode.Text = "";
			txtNotes.Text = "";
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtName.Properties.ReadOnly = state;
			txtCode.Properties.ReadOnly = state;
			txtNotes.Properties.ReadOnly = state;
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
        private PAYMENTMODE GetCurrentPAYMENTMODE()
        {
            PAYMENTMODE rec = new PAYMENTMODE();
            rec.ID = InMemoryId;
			rec.NAME = txtName.Text;
			rec.CODE = txtCode.Text;
			rec.NOTES = txtNotes.Text;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayPAYMENTMODE(PAYMENTMODE rec)
        {
            InMemoryId = rec.ID;
			txtName.Text = rec.NAME;
			txtCode.Text = rec.CODE;
			txtNotes.Text = rec.NOTES;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.PAYMENTMODE_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PAYMENTMODE rec = e.SelectedObject as PAYMENTMODE;
            DisplayPAYMENTMODE(rec);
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
            }
            else
            {
                PAYMENTMODE rec = GetCurrentPAYMENTMODE();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PAYMENTMODE_BLL.MyBLL.Save(rec);
                DisplayPAYMENTMODE(rec);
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
                 PAYMENTMODE rec = GetCurrentPAYMENTMODE();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PAYMENTMODE_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", " ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                PAYMENTMODE rec = GetCurrentPAYMENTMODE();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PAYMENTMODE_BLL.MyBLL.Save(rec);                   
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
                if (InMemoryId != null)
                    DisplayPAYMENTMODE(PAYMENTMODE_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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





