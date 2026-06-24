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
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class JOBPPDINFO_UI : XtraForm
    {
        int? InMemoryId = null;
        string InMemoryJobCode;

        public JOBPPDINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtJob, JOB_BLL.MyBLL.DAL.Select_All(), "JOBCODE", "JOBCODE");
           jobSearchUC1.ConfigJobSearch(JOB_BLL.MyBLL.DAL.SelectAllActiveJobs());

			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtJobPPDNotes.Text = "";            
			ldtJob.EditValue = null;
            txtJobPPDRev.Text = "";
            txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;
			txtJobPPDNotes.Properties.ReadOnly = state;
			ldtJob.Properties.ReadOnly = true;
            txtJobPPDRev.Properties.ReadOnly = true;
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
        private JOBPPDINFO GetCurrentJobppdinfo()
        {
            JOBPPDINFO rec = new JOBPPDINFO();
            rec.ID = InMemoryId;
            rec.JOBCODE = InMemoryJobCode;
            if (!string.IsNullOrEmpty(txtJobPPDRev.Text))
                rec.JOBPPDREV = int.Parse(txtJobPPDRev.Text);
            else
                rec.JOBPPDREV = null;
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.JOBPPDNOTES = txtJobPPDNotes.Text;
            
			rec.CREATEDBY = txtCreatedBy.Text;
			rec.UPDATEDBY = txtUpdatedBy.Text;
            if (dtpCreatedDate.EditValue != null)
                rec.CREATEDDATE = dtpCreatedDate.DateTime;
            else
                rec.CREATEDDATE = null;
            if (dtpUpdatedDate.EditValue != null)
                rec.UPDATEDDATE = dtpUpdatedDate.DateTime;
            else
                rec.UPDATEDDATE = null;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayJobppdinfo(JOBPPDINFO rec)
        {
            InMemoryId = rec.ID;
        
            txtJobPPDNotes.Text = rec.JOBPPDNOTES;

            if (rec.JOBCODE != null)
            {
                ldtJob.EditValue = rec.JOBCODE;
                InMemoryJobCode = rec.JOBCODE;
            }
            else
            {
                ldtJob.EditValue = null;
                InMemoryJobCode = null;
            }
            if (rec.JOBPPDREV != null)
                txtJobPPDRev.Text = rec.JOBPPDREV.ToString();
            else
                txtJobPPDRev.Text = "";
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
            frm.SearchSource = DataAccessLogic.JOBPPDINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            JOBPPDINFO rec = e.SelectedObject as JOBPPDINFO;
            DisplayJobppdinfo(rec);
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
                JOBPPDINFO rec = GetCurrentJobppdinfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                JOBPPDINFO_BLL.MyBLL.Save(rec);
                DisplayJobppdinfo(rec);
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
                 JOBPPDINFO rec = GetCurrentJobppdinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    JOBPPDINFO_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                JOBPPDINFO rec = GetCurrentJobppdinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    JOBPPDINFO_BLL.MyBLL.Save(rec);                   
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
					DisplayJobppdinfo(JOBPPDINFO_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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

        private void jobSearchUC1_JobSearchSelection(object sender, UserControls.JobSearchEvents e)
        {
            if (e.SelectedJob != null)
            {
                JOBPPDINFO jobPPDInfo = JOBPPDINFO_BLL.MyBLL.DAL.SelectActive_ByJobCode(e.SelectedJob.JOBCODE);
                if (jobPPDInfo != null)
                {
                    DisplayJobppdinfo(jobPPDInfo);
                }
                else
                {
                    jobPPDInfo = new JOBPPDINFO();
                    jobPPDInfo.CurrentState = RECORDSTATE.Record_Added;
                    jobPPDInfo.JOBCODE = e.SelectedJob.JOBCODE;
                    jobPPDInfo.JOBPPDREV = e.SelectedJob.JOBREVISION;
                    jobPPDInfo.ISACTIVE = true;
                    jobPPDInfo.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    jobPPDInfo.CREATEDDATE = DateTime.Now;
                    JOBPPDINFO_BLL.MyBLL.Save(jobPPDInfo);
                    DisplayJobppdinfo(jobPPDInfo);
                }
                //CommonTasks.ShowPopup(e.SelectedJob.JOBCODE);
            }
        }
      
    }
}





