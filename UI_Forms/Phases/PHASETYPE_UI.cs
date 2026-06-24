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
    public partial class PHASETYPE_UI : XtraForm
    {            
        
        public PHASETYPE_UI()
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
			txtId.Text = "";
			txtPhaseTypeCode.Text = "";
			txtPhaseDesc.Text = "";
			txtPhaseRange.Text = "";
			txtRangeStart.Text = "";
			txtRangeEnd.Text = "";
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = state;
			txtPhaseTypeCode.Properties.ReadOnly = state;
			txtPhaseDesc.Properties.ReadOnly = state;
			txtPhaseRange.Properties.ReadOnly = state;
			txtRangeStart.Properties.ReadOnly = state;
			txtRangeEnd.Properties.ReadOnly = state;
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
        private PHASETYPE GetCurrentPhasetype()
        {
            PHASETYPE rec = new PHASETYPE();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.PHASETYPECODE = txtPhaseTypeCode.Text;
			rec.PHASEDESC = txtPhaseDesc.Text;
			rec.PHASERANGE = txtPhaseRange.Text;
			if (!(string.IsNullOrEmpty(txtRangeStart.Text)))
				rec.RANGESTART = int.Parse(txtRangeStart.Text);
			if (!(string.IsNullOrEmpty(txtRangeEnd.Text)))
				rec.RANGEEND = int.Parse(txtRangeEnd.Text);
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayPhasetype(PHASETYPE rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			txtPhaseTypeCode.Text = rec.PHASETYPECODE;
			txtPhaseDesc.Text = rec.PHASEDESC;
			txtPhaseRange.Text = rec.PHASERANGE;
			if(rec.RANGESTART != null)
				txtRangeStart.Text = rec.RANGESTART.ToString();
			if(rec.RANGEEND != null)
				txtRangeEnd.Text = rec.RANGEEND.ToString();
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.PHASETYPE_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PHASETYPE rec = e.SelectedObject as PHASETYPE;
            DisplayPhasetype(rec);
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
                PHASETYPE rec = GetCurrentPhasetype();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PHASETYPE_BLL.MyBLL.Save(rec);
                DisplayPhasetype(rec);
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
                 PHASETYPE rec = GetCurrentPhasetype();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PHASETYPE_BLL.MyBLL.Save(rec);					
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
                PHASETYPE rec = GetCurrentPhasetype();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PHASETYPE_BLL.MyBLL.Save(rec);                   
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
					DisplayPhasetype(PHASETYPE_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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





