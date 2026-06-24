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
using AJM.Utils;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class ACTIVITYPLAN_UI : XtraForm
    {
        Departments InMemDept;      
        ISourceInfo InMemSource;
        int? InMemTargetStatusId;

        public ACTIVITYPLAN_UI(ISourceInfo Src, Departments Dept)
        {
            InitializeComponent();
            InMemSource = Src;
            InMemDept = Dept;
            if (Src is BUILDING)
                CommonTasks.GetLookupEdit(ldtSourceCode, BUILDING_BLL.MyBLL.DAL.SelectAllActiveBuildings(), "BUILDINGCODE", "BUILDINGCODE");
            else
                if (Src is PHASE)
                  CommonTasks.GetLookupEdit(ldtSourceCode, PHASE_BLL.MyBLL.DAL.SelectAllActivePhases(), "PHASECODE", "PHASECODE");

            InitControls();
            this.SetControlsReadOnly(true);
            btnAdd_Click(null, null);
        }

        public ACTIVITYPLAN_UI(ACTIVITYPLAN ap, ISourceInfo Src, Departments Dept)
        {
            InitializeComponent();
            InMemSource = Src;
            InMemDept = Dept;
            if (Src is BUILDING)
                CommonTasks.GetLookupEdit(ldtSourceCode, BUILDING_BLL.MyBLL.DAL.SelectAllActiveBuildings(), "BUILDINGCODE", "BUILDINGCODE");
            else
                if (Src is PHASE)
                    CommonTasks.GetLookupEdit(ldtSourceCode, PHASE_BLL.MyBLL.DAL.SelectAllActivePhases(), "PHASECODE", "PHASECODE");

            InitControls();
            this.SetControlsReadOnly(true);
          
            var activityActions = ACTIVITYACTION_BLL.MyBLL.Get_ConfiguredActivityActions(ap.ACTIVITYID, InMemDept.ToString(), InMemSource.SourceType);
            CommonTasks.GetLookupEdit(ldtActivityAction, activityActions, "ACTIONNAME", "ID");
          
            DisplayActivityplan(ap);
            btnUpdate_Click(null, null);
        }


        #region "UserInterface Interactions"

        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtActivity, ACTIVITY_BLL.MyBLL.DAL.Get_ConfiguredActivities(InMemDept.ToString(), InMemSource.SourceType), "ACTIVITYNAME", "ID");
           
            cmbInitiatingDept.Properties.Items.AddRange(Enum.GetValues(typeof(Departments)));
            cmbInitiatingDept.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            cmbSourceType.Properties.Items.AddRange(Enum.GetValues(typeof(SourceTypes)));
            cmbSourceType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbSourceType.Text = InMemSource.SourceType;

            dtpActionDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpActionDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
            cmbSourceType.Text = "";
			ldtSourceCode.EditValue= null;
			txtSourceRev.Text = "";
			txtBRFRevNo.Text = "";
            ldtActivity.EditValue = null;
			ldtActivityAction.EditValue = null;
			dtpActionDate.EditValue = DateTime.Now;
			cmbInitiatingDept.Text = "";
			txtRemarks.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;
			cmbSourceType.Properties.ReadOnly = true;
			ldtSourceCode.Properties.ReadOnly = true;
			txtSourceRev.Properties.ReadOnly = true;
			txtBRFRevNo.Properties.ReadOnly = state;
			ldtActivity.Properties.ReadOnly = state;
			ldtActivityAction.Properties.ReadOnly = state;
			dtpActionDate.Properties.ReadOnly = state;
			cmbInitiatingDept.Properties.ReadOnly = true;
			txtRemarks.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = true;
			txtUpdatedBy.Properties.ReadOnly = true;
			dtpCreatedDate.Properties.ReadOnly = true;
			dtpUpdatedDate.Properties.ReadOnly = true;
			ckbIsActive.Properties.ReadOnly = true;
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
        private ACTIVITYPLAN GetCurrentActivityplan()
        {
            ACTIVITYPLAN rec = new ACTIVITYPLAN();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.SOURCETYPE = cmbSourceType.Text;
            if (ldtSourceCode.EditValue != null)
                rec.SOURCECODE = ldtSourceCode.EditValue.ToString();
            else
                rec.SOURCECODE = "";
			if (!(string.IsNullOrEmpty(txtSourceRev.Text)))
				rec.SOURCEREV = int.Parse(txtSourceRev.Text);
			if (!(string.IsNullOrEmpty(txtBRFRevNo.Text)))
				rec.BRF_REVNO = int.Parse(txtBRFRevNo.Text);
            if (ldtActivity.EditValue != null)
                rec.ACTIVITYID = int.Parse(ldtActivity.EditValue.ToString());
            else
                rec.ACTIVITYID = null;
            if (ldtActivityAction.EditValue != null)
                rec.ACTIVITYACTIONID = int.Parse(ldtActivityAction.EditValue.ToString());
            else
                rec.ACTIVITYACTIONID = null;
			if(dtpActionDate.EditValue != null)
				rec.ACTIONDATE = dtpActionDate.DateTime;
				else
				rec.ACTIONDATE = null;

            if (InMemTargetStatusId != null)
                rec.TARGETSTATUSID =InMemTargetStatusId;
            else
                rec.TARGETSTATUSID = null;

			rec.INITIATINGDEPT = cmbInitiatingDept.Text;
			rec.REMARKS = txtRemarks.Text;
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
     
        private void DisplayActivityplan(ACTIVITYPLAN rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			cmbSourceType.Text = rec.SOURCETYPE;
            if (rec.SOURCECODE != null)
                ldtSourceCode.EditValue = rec.SOURCECODE;
            else
                ldtSourceCode.EditValue = null;
			if(rec.SOURCEREV != null)
				txtSourceRev.Text = rec.SOURCEREV.ToString();
			if(rec.BRF_REVNO != null)
				txtBRFRevNo.Text = rec.BRF_REVNO.ToString();
            if (rec.ACTIVITYID != null)
                ldtActivity.EditValue = rec.ACTIVITYID;
            else
                ldtActivity.EditValue = null;

            if (rec.ACTIVITYACTIONID != null)
                ldtActivityAction.EditValue = rec.ACTIVITYACTIONID;
            else
                ldtActivityAction.EditValue = null;

            if (rec.TARGETSTATUSID != null)
                InMemTargetStatusId = rec.TARGETSTATUSID;
            else
                InMemTargetStatusId = null;

			dtpActionDate.EditValue = rec.ACTIONDATE;
			cmbInitiatingDept.Text = rec.INITIATINGDEPT;
			txtRemarks.Text = rec.REMARKS;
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
            frm.SearchSource = DataAccessLogic.ACTIVITYPLAN_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ACTIVITYPLAN rec = e.SelectedObject as ACTIVITYPLAN;
            DisplayActivityplan(rec);
            SetControlsReadOnly(true);           
        }

        #endregion 
        
        private void btnAdd_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnAdd.Caption == "Add New")
            {
                this.ClearControls();
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnAdd.Name, true);
                this.btnAdd.Caption = "Save Item";

                ACTIVITYPLAN plan = new ACTIVITYPLAN();
               // plan.BRF_REVNO = ACTIVITYPLAN_BLL.MyBLL.GetCurrentBRF_RevNo(InMemSource.SourceCode, InMemSource.SourceRev);
                plan.SOURCECODE = InMemSource.SourceCode;
                plan.SOURCEREV = InMemSource.SourceRev;
                plan.SOURCETYPE = InMemSource.SourceType;
                var jbBrfNo = JOB_BLL.MyBLL.DAL.GetJobBrfRevNoFromPhaseBuildingJobCode(InMemSource.SourceCode);
                plan.BRF_REVNO = jbBrfNo;
                plan.INITIATINGDEPT = InMemDept.ToString();
                plan.ACTIONDATE = null;               
                plan.ISACTIVE = true;
                DisplayActivityplan(plan);
            }
            else
            {
                if (!InputsValidated())return;
              
                ACTIVITYPLAN rec = GetCurrentActivityplan();              
                rec.CurrentState = RECORDSTATE.Record_Added;
                WAITPOPUP.Show("Processing Please Wait..");
                try
                {
                    ACTIVITYPLAN_BLL.MyBLL.SaveAtivityPlan(InMemSource, rec,false);
                    WAITPOPUP.Hide();
                }
                catch (Exception ee)
                {
                    WAITPOPUP.Hide();
                    CommonTasks.ShowPopup(ee.Message);
                }
                DisplayActivityplan(rec);
                this.SetControlsReadOnly(true);
                this.SetButtonsActiviation(btnAdd.Name, false);
                this.btnAdd.Caption = "Add New";
            }
        }
        private bool InputsValidated()
        {
            bool IsValid = true;

            if (ldtActivity.EditValue == null) { ldtActivity.ErrorText = " This Must be selected"; IsValid = false; }
            if (ldtActivityAction.EditValue == null) { ldtActivityAction.ErrorText = " This Must be selected"; IsValid = false; }
            if (dtpActionDate.EditValue == null) { dtpActionDate.ErrorText = " This Must be selected"; IsValid = false; }
            if (string.IsNullOrEmpty(txtBRFRevNo.Text)) { txtBRFRevNo.ErrorText = " This Must be selected"; IsValid = false; }
            if (cmbInitiatingDept.EditValue == null) { cmbInitiatingDept.ErrorText = " This Must be selected"; IsValid = false; }

            if (InMemSource is BUILDING)
            {
                if (InMemDept == Departments.ENG)
                {
                    if (int.Parse(ldtActivity.EditValue.ToString()) == (int)Activities.Approval)
                        if ((InMemSource.CurrentStatusId != (int)ActionStatuses.JIE)
                              &&
                            (InMemSource.CurrentStatusId != (int)ActionStatuses.AIP)
                              &&
                            (InMemSource.CurrentStatusId != (int)ActionStatuses.AIC)
                            )
                        {
                            IsValid = false;
                            CommonTasks.ShowPopup("Building Status is not Valid for Approval");
                        }
                }
            }
            else
            if (InMemSource is PHASE)
            {
                if (InMemDept == Departments.ENG)
                {
                    if (int.Parse(ldtActivity.EditValue.ToString()) == (int)Activities.Detailing)
                        if ((InMemSource.CurrentStatusId != (int)ActionStatuses.AIC)
                             &&
                            (InMemSource.CurrentStatusId != (int)ActionStatuses.DIP)
                             &&
                            (InMemSource.CurrentStatusId != (int)ActionStatuses.DIC)
                            )
                        {
                            IsValid = false;
                            CommonTasks.ShowPopup("Phase Status is not Valid for Detailing");
                        }
                }
                else
                    if (InMemDept == Departments.PPD)
                    {
                        if (int.Parse(ldtActivity.EditValue.ToString()) == (int)Activities.Fabrication)
                            if ((InMemSource.FinanceStatusId != (int)FinanceStatuses.PC)
                                 &&
                                (InMemSource.FinanceStatusId != (int)FinanceStatuses.SPC)
                                 &&
                                (InMemSource.FinanceStatusId != (int)FinanceStatuses.SPPC)
                                 &&
                                 (InMemSource.FinanceStatusId != (int)FinanceStatuses.SPSC)
                                 &&
                                 (InMemSource.FinanceStatusId != (int)FinanceStatuses.SC)                                
                                 &&
                                 (InMemSource.FinanceStatusId != (int)FinanceStatuses.SSC)
                                 )                            
                            {
                                IsValid = false;
                                CommonTasks.ShowPopup("Finance Status is not Valid for Fabrication");
                            }
                    }

                    else
                        if (InMemDept == Departments.SHP)
                        {
                            if (int.Parse(ldtActivity.EditValue.ToString()) == (int)Activities.Shipping)
                                if ((InMemSource.FinanceStatusId != (int)FinanceStatuses.SC)
                                     &&
                                    (InMemSource.FinanceStatusId != (int)FinanceStatuses.SSC)
                                     &&
                                    (InMemSource.FinanceStatusId != (int)FinanceStatuses.SPSC)
                                     )
                                {
                                    IsValid = false;
                                    CommonTasks.ShowPopup("Finance Status is not Valid for Shipping");
                                }
                        }

            }
            return IsValid;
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
                 ACTIVITYPLAN rec = GetCurrentActivityplan();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;

                    var ac = ACTIVITYCONFIG_BLL.MyBLL.DAL.Get_ActivityConfig(rec.SOURCETYPE, rec.ACTIVITYID, rec.ACTIVITYACTIONID);
                    if (ac.Count > 0)
                        rec.TARGETSTATUSID = ac[0].SOURCEDESIREDSTATUS;
                    else
                        rec.TARGETSTATUSID = null;
                    ACTIVITYPLAN_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT !", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                ACTIVITYPLAN rec = GetCurrentActivityplan();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ACTIVITYPLAN_BLL.MyBLL.Save(rec);                   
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
					DisplayActivityplan(ACTIVITYPLAN_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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

        private void ldtActivity_EditValueChanged(object sender, EventArgs e)
        {
            var activity = ldtActivity.GetSelectedDataRow() as ACTIVITY;
            if(activity != null)
            {
                var activityActions = ACTIVITYACTION_BLL.MyBLL.Get_ConfiguredActivityActions(activity.ID, InMemDept.ToString(),InMemSource.SourceType);
                CommonTasks.GetLookupEdit(ldtActivityAction, activityActions, "ACTIONNAME", "ID");
            }
        }
      
    }
}





