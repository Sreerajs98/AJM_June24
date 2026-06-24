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
    public partial class JOBENGINFO_UI : XtraForm
    {
        int? InMemoryId = null;
        string InMemoryJobCode = null;
        bool InMemoryIsActive = false;        

        public JOBENGINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtJobId, JOB_BLL.MyBLL.DAL.Select_All(), "JOBCODE", "JOBCODE");
            CommonTasks.GetLookupEdit(ldtApprovalEngGroupId, ENGGROUP_BLL.MyBLL.DAL.SelectApprovalGroups(), "GROUPNAME", "ID");
            CommonTasks.GetLookupEdit(ldtDetailingEngGroupId, ENGGROUP_BLL.MyBLL.DAL.SelectDetailingGroups(), "GROUPNAME", "ID");

            jobSearchUC1.ConfigJobSearch(JOB_BLL.MyBLL.DAL.SelectAllActiveJobs());

			dtpERDSchStartDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpERDSchStartDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpERDActRelDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpERDActRelDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpAPDActRelDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpAPDActRelDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpAPDSchStartDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpAPDSchStartDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
		
			dtpERDSchStartDate.EditValue = DateTime.Now;
			dtpERDActRelDate.EditValue = DateTime.Now;
			txtEngJobNotes.Text = "";
			ldtJobId.EditValue= null;
            txtJobEngRev.Text = null;
            
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
		
			dtpAPDActRelDate.EditValue = DateTime.Now;
			dtpAPDSchStartDate.EditValue = DateTime.Now;
			ldtApprovalEngGroupId.EditValue = null;
            ldtDetailingEngGroupId.EditValue = null;
        }
        private void SetControlsReadOnly(bool state)
        {
            ldtJobId.Properties.ReadOnly = true;
            txtJobEngRev.Properties.ReadOnly = true;
            dtpERDSchStartDate.Properties.ReadOnly = state;
			dtpERDActRelDate.Properties.ReadOnly = state;
			txtEngJobNotes.Properties.ReadOnly = state;			
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;		
			dtpAPDActRelDate.Properties.ReadOnly = state;
			dtpAPDSchStartDate.Properties.ReadOnly = state;
			ldtApprovalEngGroupId.Properties.ReadOnly = state;
			ldtDetailingEngGroupId.Properties.ReadOnly = state;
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
        private JOBENGINFO GetCurrentJobenginfo()
        {
            JOBENGINFO rec = new JOBENGINFO();
            rec.ID = InMemoryId;
            rec.ISACTIVE = InMemoryIsActive;
            rec.JOBCODE = InMemoryJobCode;

            if (dtpERDSchStartDate.EditValue != null)
                rec.ERD_SCHSTARTDATE = dtpERDSchStartDate.DateTime;
            else
                rec.ERD_SCHSTARTDATE = null;

            if (dtpERDActRelDate.EditValue != null)
                rec.ERD_ACTRELDATE = dtpERDActRelDate.DateTime;
            else
                rec.ERD_ACTRELDATE = null;

			rec.JOBENGNOTES = txtEngJobNotes.Text;

            if (!string.IsNullOrEmpty(txtJobEngRev.Text))
                rec.JOBENGREV = int.Parse(txtJobEngRev.Text);
            else
                rec.JOBENGREV = null;

            //if (ldtJobId.EditValue != null)
            //    rec.JOBID = int.Parse(ldtJobId.EditValue.ToString());
            //else
            //    rec.JOBID = null;

            if (ldtApprovalEngGroupId.EditValue != null)
                rec.APPROVALENGGROUPID = int.Parse(ldtApprovalEngGroupId.EditValue.ToString());
            else
                rec.APPROVALENGGROUPID = null;

            if (ldtDetailingEngGroupId.EditValue != null)
                rec.DETAILINGENGGROUPID = int.Parse(ldtDetailingEngGroupId.EditValue.ToString());
            else
                rec.DETAILINGENGGROUPID = null;			
            
            if(dtpAPDSchStartDate.EditValue != null)
                rec.APD_SCHSTARTDATE = dtpAPDSchStartDate.DateTime; 
            else
                rec.APD_SCHSTARTDATE = null;

            if (dtpAPDActRelDate.EditValue != null)
                rec.APD_ACTRELDATE = dtpAPDActRelDate.DateTime;
            else
                rec.APD_ACTRELDATE = null;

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
     
        private void DisplayJobenginfo(JOBENGINFO rec)
        {
            InMemoryId = rec.ID;          
            InMemoryIsActive = rec.ISACTIVE==true?true:false;

			dtpERDSchStartDate.EditValue = rec.ERD_SCHSTARTDATE;
			dtpERDActRelDate.EditValue = rec.ERD_ACTRELDATE;
            txtEngJobNotes.Text = rec.JOBENGNOTES;
            if (rec.JOBCODE != null)
            {
                ldtJobId.EditValue = rec.JOBCODE;
                InMemoryJobCode = rec.JOBCODE;
            }
            else
            {
                ldtJobId.EditValue = null;
                InMemoryJobCode = null;
            }
            if (rec.JOBENGREV != null)
                txtJobEngRev.Text = rec.JOBENGREV.ToString();
            else
                txtJobEngRev.Text = "";
            if (rec.APPROVALENGGROUPID != null)
                ldtApprovalEngGroupId.EditValue = rec.APPROVALENGGROUPID;
            else
                ldtApprovalEngGroupId.EditValue = null;
            if (rec.DETAILINGENGGROUPID != null)
                ldtDetailingEngGroupId.EditValue = rec.DETAILINGENGGROUPID;
            else
                ldtDetailingEngGroupId.EditValue = null;
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;			
			dtpAPDActRelDate.EditValue = rec.APD_ACTRELDATE;
			dtpAPDSchStartDate.EditValue = rec.APD_SCHSTARTDATE;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.JOBENGINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            JOBENGINFO rec = e.SelectedObject as JOBENGINFO;
            DisplayJobenginfo(rec);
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
                JOBENGINFO rec = GetCurrentJobenginfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                JOBENGINFO_BLL.MyBLL.Save(rec);
                DisplayJobenginfo(rec);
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
                 JOBENGINFO rec = GetCurrentJobenginfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    rec.UPDATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    rec.UPDATEDDATE = DateTime.Now;
                    JOBENGINFO_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";

                    DisplayJobenginfo(JOBENGINFO_BLL.MyBLL.DAL.SelectBy_PK(rec.ID));
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                JOBENGINFO rec = GetCurrentJobenginfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    JOBENGINFO_BLL.MyBLL.Save(rec);                   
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
				if(InMemoryId != null)
					DisplayJobenginfo(JOBENGINFO_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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
                JOBENGINFO jobEngInfo = JOBENGINFO_BLL.MyBLL.DAL.SelectActive_ByJobCode(e.SelectedJob.JOBCODE);
                if (jobEngInfo != null)
                {
                    DisplayJobenginfo(jobEngInfo);                
                }
                else
                {
                    jobEngInfo = new JOBENGINFO();
                    jobEngInfo.CurrentState = RECORDSTATE.Record_Added;
                    jobEngInfo.JOBCODE = e.SelectedJob.JOBCODE; 
                    jobEngInfo.JOBENGREV = e.SelectedJob.JOBREVISION;
                    jobEngInfo.ISACTIVE = true;
                    jobEngInfo.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    jobEngInfo.CREATEDDATE = DateTime.Now;
                    JOBENGINFO_BLL.MyBLL.Save(jobEngInfo);
                    DisplayJobenginfo(jobEngInfo);
                }
                //CommonTasks.ShowPopup(e.SelectedJob.JOBCODE);
            }
        }
      
    }
}





