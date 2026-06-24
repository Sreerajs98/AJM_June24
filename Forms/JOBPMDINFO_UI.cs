/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using AJM.Properties;
using AJM.Entities;
using AJM.UtilityClasses;
using AJM.BusinessLogicLayer;
using GenericUtils.SearchControls;
using GenericUtils.CustomEventsAndDeligates;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class JOBPMDINFO_UI : XtraForm
    {            
        
        public JOBPMDINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtJobPMDNotes.Text = "";
			txtJobCode.Text = "";
			txtJobPMDRev.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = state;
			txtJobPMDNotes.Properties.ReadOnly = state;
			txtJobCode.Properties.ReadOnly = state;
			txtJobPMDRev.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;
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
        private JOBPMDINFO GetCurrentJobpmdinfo()
        {
            JOBPMDINFO rec = new JOBPMDINFO();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.JOBPMDNOTES = txtJobPMDNotes.Text;
			rec.JOBCODE = txtJobCode.Text;
			if (!(string.IsNullOrEmpty(txtJobPMDRev.Text)))
				rec.JOBPMDREV = int.Parse(txtJobPMDRev.Text);
			rec.CREATEDBY = txtCreatedBy.Text;
			rec.UPDATEDBY = txtUpdatedBy.Text;
			if(dtpCreatedDate.EditValue != null)
				rec.CREATEDDATE = dtpCreatedDate.DateTime;
				else
				rec.CREATEDDATE = null;
			if(dtpUpdatedDate.EditValue != null)
				rec.UPDATEDDATE = dtpUpdatedDate.DateTime;
				else
				rec.UPDATEDDATE = null;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayJobpmdinfo(JOBPMDINFO rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			txtJobPMDNotes.Text = rec.JOBPMDNOTES;
			txtJobCode.Text = rec.JOBCODE;
			if(rec.JOBPMDREV != null)
				txtJobPMDRev.Text = rec.JOBPMDREV.ToString();
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.JOBPMDINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            JOBPMDINFO rec = e.SelectedObject as JOBPMDINFO;
            DisplayJobpmdinfo(rec);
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
                JOBPMDINFO rec = GetCurrentJobpmdinfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                JOBPMDINFO_BLL.MyBLL.Save(rec);
                DisplayJobpmdinfo(rec);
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
                 JOBPMDINFO rec = GetCurrentJobpmdinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    JOBPMDINFO_BLL.MyBLL.Save(rec);					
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
                JOBPMDINFO rec = GetCurrentJobpmdinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    JOBPMDINFO_BLL.MyBLL.Save(rec);                   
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
					DisplayJobpmdinfo(JOBPMDINFO_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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





