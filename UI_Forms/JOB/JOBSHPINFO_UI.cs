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
    public partial class JOBSHPINFO_UI : XtraForm
    {
        int? InMemId = null;
        string InMemJobCode = "";
        bool InMemIsActive = false;

        public JOBSHPINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtJob, JOB_BLL.MyBLL.DAL.SelectAllActiveJobs(), "JOBCODE", "JOBCODE");
            jobSearchUC1.ConfigJobSearch(JOB_BLL.MyBLL.DAL.SelectAllActiveJobs());
           
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
            InMemId = null;
            InMemIsActive = false;
            InMemJobCode = "";
			txtShippingNotes.Text = "";
            ldtJob.EditValue = null;
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
		
        }
        private void SetControlsReadOnly(bool state)
        {
            ldtJob.Properties.ReadOnly = true;
			txtShippingNotes.Properties.ReadOnly = state;		
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;			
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
        private JOBSHPINFO GetCurrentJobshpinfo()
        {
            JOBSHPINFO rec = new JOBSHPINFO();
            rec.ID = InMemId;
            rec.ISACTIVE = InMemIsActive;
            rec.JOBCODE = InMemJobCode;
			rec.JOBSHPNOTES = txtShippingNotes.Text;

            //if (ldtJob.EditValue != null)
            //    rec.JOBID = int.Parse(ldtJob.EditValue.ToString());
            //else
            //    rec.JOBID = null;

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
            return rec;
        }
     
        private void DisplayJobshpinfo(JOBSHPINFO rec)
        {
            InMemId = rec.ID;
            InMemIsActive = rec.ISACTIVE==true?true:false;
            txtShippingNotes.Text = rec.JOBSHPNOTES;

            if (rec.JOBCODE != null)
            {
                ldtJob.EditValue = rec.JOBCODE;
                InMemJobCode = rec.JOBCODE;
            }
            else
            {
                ldtJob.EditValue = null;
                InMemJobCode = null;
            }

			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.JOBSHPINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            JOBSHPINFO rec = e.SelectedObject as JOBSHPINFO;
            DisplayJobshpinfo(rec);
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
                JOBSHPINFO rec = GetCurrentJobshpinfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                JOBSHPINFO_BLL.MyBLL.Save(rec);
                DisplayJobshpinfo(rec);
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
                 JOBSHPINFO rec = GetCurrentJobshpinfo();
                
                if (rec.ID != null)
                {
                    rec.UPDATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    rec.UPDATEDDATE = DateTime.Now;
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    JOBSHPINFO_BLL.MyBLL.Save(rec);					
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
                JOBSHPINFO rec = GetCurrentJobshpinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    JOBSHPINFO_BLL.MyBLL.Save(rec);                   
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
					DisplayJobshpinfo(JOBSHPINFO_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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
                JOBSHPINFO jbshp = JOBSHPINFO_BLL.MyBLL.DAL.SelectActive_ByJobCode(e.SelectedJob.JOBCODE);
                if(jbshp != null)
                {
                    DisplayJobshpinfo(jbshp);
                }
                else
                {
                    jbshp = new JOBSHPINFO();
                    jbshp.CurrentState = RECORDSTATE.Record_Added;
                    jbshp.JOBCODE = e.SelectedJob.JOBCODE;
                    jbshp.JOBSHPREV = e.SelectedJob.JOBREVISION;
                    jbshp.ISACTIVE = true;
                    jbshp.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    jbshp.CREATEDDATE = DateTime.Now;
                    JOBSHPINFO_BLL.MyBLL.Save(jbshp);
                    DisplayJobshpinfo(jbshp);
                }
            }
        }
      
    }
}





