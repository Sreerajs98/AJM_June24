/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using AJM.BusinessLogicLayer;
using AJM.Entities;
using AJM.Extended.DTOs;
using AJM.Properties;
using AJM.UI_BLL;
using AJM.UtilityClasses;
using AJM.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GenericUtils;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils.SearchControls;
using System.ComponentModel;
using Utils;

//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class BULKACTIVITYPLAN_BDG_UI : XtraForm
    {
        Departments InMemDept;      
        ISourceInfo InMemSource;
        SourceTypes InMemSrcType;
        public BULKACTIVITYPLAN_BDG_UI(Departments Dept , SourceTypes srcType)
        {
            InitializeComponent();
            InMemSrcType = srcType;
            //InMemSource = Src;
            InMemDept = Dept;
            //if (Src is BUILDING)
            //    CommonTasks.GetLookupEdit(ldtSourceCode, BUILDING_BLL.MyBLL.DAL.SelectAllActiveBuildings(), "BUILDINGCODE", "BUILDINGCODE");
            //else
            //    if (Src is PHASE)
            //      CommonTasks.GetLookupEdit(ldtSourceCode, PHASE_BLL.MyBLL.DAL.SelectAllActivePhases(), "PHASECODE", "PHASECODE");

            InitControls();
            this.SetControlsReadOnly(true);
            btnAdd_Click(null, null);
        }

        #region "UserInterface Interactions"

        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtActivity, ACTIVITY_BLL.MyBLL.DAL.Get_ConfiguredActivities(InMemDept.ToString(), InMemSrcType.ToString()), "ACTIVITYNAME", "ID");
            gcTargetBuildings.DataSource = new BindingList<ActivityPlannerSource_Dto>();
           
          
            cmbInitiatingDept.Properties.Items.AddRange(Enum.GetValues(typeof(Departments)));
            cmbInitiatingDept.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            cmbSourceType.Properties.Items.AddRange(Enum.GetValues(typeof(SourceTypes)));
            cmbSourceType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbSourceType.Text = InMemSrcType.ToString();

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
			//ldtSourceCode.EditValue= null;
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
			//ldtSourceCode.Properties.ReadOnly = true;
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
            //if (ldtSourceCode.EditValue != null)
            //    rec.SOURCECODE = ldtSourceCode.EditValue.ToString();
            //else
            //    rec.SOURCECODE = "";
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
            //if (rec.SOURCECODE != null)
            //    ldtSourceCode.EditValue = rec.SOURCECODE;
            //else
            //    ldtSourceCode.EditValue = null;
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
                plan.BRF_REVNO = 0;// ACTIVITYPLAN_BLL.MyBLL.GetCurrentBRF_RevNo(InMemSrcource.SourceCode, InMemSource.SourceRev);
                //plan.SOURCECODE = InMemSource.SourceCode;
                plan.SOURCEREV = 0;// InMemSource.SourceRev;
                plan.SOURCETYPE = InMemSrcType.ToString();
                plan.INITIATINGDEPT = InMemDept.ToString();
                plan.ACTIONDATE = null;
                plan.ISACTIVE = true;
                DisplayActivityplan(plan);
            }
            else
            {
                if (!InputsValidated()) return;

                WAITPOPUP.Show("Processing Please Wait..");
                try
                {
                    //List<string> buildings = new List<string>();
                    var srcs = gvTargetBuildings.DataSource as BindingList<ActivityPlannerSource_Dto>;
                   // List<string> jobs = GetJobBdgCode(srcs);
                    //List<SrcActivityPlan_Dto> activityPlans = GetListOfActivityPlans(srcs);


                    BSUHeader_Dto bsuHdr = new BSUHeader_Dto();

                    bsuHdr.ActivityId = int.Parse(ldtActivity.EditValue.ToString());
                    bsuHdr.ActivityActionId = int.Parse(ldtActivityAction.EditValue.ToString());
                    bsuHdr.DeptCode = InMemDept.ToString();
                    bsuHdr.BRF_RevNo = 0;
                    foreach(var src in srcs)
                    {
                        BSUDetails_Dto details = new BSUDetails_Dto();
                        details.SourceType = SourceTypes.Building.ToString();
                        details.SourceCode = src.SourceCode;
                        details.ActionDate = src.ActionDate;
                        bsuHdr.LineItems.Add(details);
                    }
                 
                    var ac = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(SourceTypes.Building.ToString(), bsuHdr.ActivityId, bsuHdr.ActivityActionId);
                    bool IsStatusChangeInvolved = (ac.SOURCEDESIREDSTATUS != null) ? true : false;
                    if (IsStatusChangeInvolved)
                    {
                        JOB_STATUS_BLL.SaveBuildingsBulkStatusupdate(bsuHdr);// .SaveBulkBuildingActivityPlans(activityPlans, jobs);
                    }
                    else
                        JOB_STATUS_BLL.SaveBuildingsBulkActivityPlans(bsuHdr);//Record ActivityPlans only.

                    
                    this.SetControlsReadOnly(true);
                    this.SetButtonsActiviation(btnAdd.Name, false);
                    this.btnAdd.Caption = "Add New";
                    WAITPOPUP.Hide();
                    this.btnQuit_Click(null,null);
                }
                catch (Exception ee)
                {
                    WAITPOPUP.Hide();
                    CommonTasks.ShowPopup(ee.Message);
                
                //DisplayActivityplan(rec);
              
                }
            }
        }

       

        private List<SrcActivityPlan_Dto> GetListOfActivityPlans2( int ActivityId , int ActivityActionId ,    BindingList<ActivityPlannerSource_Dto> activitySourcesGridData)
        {
            BSUContextHdr_Dto stsUpdDto = new BSUContextHdr_Dto();
            stsUpdDto.SourceType = SourceTypes.Building.ToString();
            stsUpdDto.SourceCode = ActivityPlannerHelpers.GetJobBdgCode(activitySourcesGridData);
           
            List<SrcActivityPlan_Dto> aps = new List<SrcActivityPlan_Dto>();
            foreach (ActivityPlannerSource_Dto src in activitySourcesGridData)
            {
           

                SrcActivityPlan_Dto sap = new SrcActivityPlan_Dto();

                ACTIVITYPLAN rec = GetCurrentActivityplan();
                rec.CurrentState = RECORDSTATE.Record_Added;
                rec.SOURCECODE = src.SourceCode;
                rec.ACTIONDATE = src.ActionDate;
                sap.ActivityPlan = rec;

                if (src.SourceType == SourceTypes.Phase.ToString())
                {
                    var ph = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(src.SourceCode);
                    sap.ActivitySource = ph;
                }
                else
                    if (src.SourceType == SourceTypes.Building.ToString())
                {
                    var bg = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(src.SourceCode);
                    sap.ActivitySource = bg;
                }
                aps.Add(sap);
            }
            return aps;
        }
        private List<SrcActivityPlan_Dto> GetListOfActivityPlans(BindingList<ActivityPlannerSource_Dto> activitySourcesGridData)
        {
            List<SrcActivityPlan_Dto> aps = new List<SrcActivityPlan_Dto>();
            foreach (ActivityPlannerSource_Dto src in activitySourcesGridData)
            {
                SrcActivityPlan_Dto sap = new SrcActivityPlan_Dto();

                ACTIVITYPLAN rec = GetCurrentActivityplan();
                rec.CurrentState = RECORDSTATE.Record_Added;
                rec.SOURCECODE = src.SourceCode;
                rec.ACTIONDATE = src.ActionDate;
                sap.ActivityPlan = rec;        

                if(src.SourceType == SourceTypes.Phase.ToString())
                {
                   var ph = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(src.SourceCode);
                   sap.ActivitySource = ph;
                }
                else
                    if(src.SourceType == SourceTypes.Building.ToString())
                    {
                        var bg = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(src.SourceCode);
                        sap.ActivitySource = bg;
                    }
                aps.Add(sap);
            }
            return aps;
        }
        private bool InputsValidated()
        {
            bool IsValid = true;

            if (ldtActivity.EditValue == null) { ldtActivity.ErrorText = " This Must be selected"; IsValid = false; }
            if (ldtActivityAction.EditValue == null) { ldtActivityAction.ErrorText = " This Must be selected"; IsValid = false; }
            if (dtpActionDate.EditValue == null) { dtpActionDate.ErrorText = " This Must be selected"; IsValid = false; }
          //  if (string.IsNullOrEmpty(txtBRFRevNo.Text)) { txtBRFRevNo.ErrorText = " This Must be selected"; IsValid = false; }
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
                var activityActions = ACTIVITYACTION_BLL.MyBLL.Get_ConfiguredActivityActions(activity.ID, InMemDept.ToString(),InMemSrcType.ToString());
                CommonTasks.GetLookupEdit(ldtActivityAction, activityActions, "ACTIONNAME", "ID");
            }
        }

        private void btnIAddSrc_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (dtpActionDate.EditValue == null || ldtActivityAction.EditValue == null || ldtActivity.EditValue == null)
            {
                CommonTasks.ShowPopup("Plz Select Valid Inputs Before Proceeding!");
                return;
            }

            List<ActivityPlannerSource_Dto> lstOfSourceInfo = new List<ActivityPlannerSource_Dto>();
            MULTISEARCH_UI frm = new MULTISEARCH_UI();
            frm.SearchSelection += new SearchSelectionHandler(OnBldgMultiSelection);

            if (cmbSourceType.EditValue.ToString() == SourceTypes.Building.ToString())
            {
                var stsId = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(SourceTypes.Building.ToString(), (int)ldtActivity.EditValue, (int)ldtActivityAction.EditValue);
              
                var listOfStsConfigs = STATUSCONFIG_BLL.MyBLL.DAL.Select_All();

                List<BUILDING> allBuildings = BUILDING_BLL.MyBLL.DAL.SelectAllActiveBuildings();
              //  lstOfSourceInfo = bdgs.Select(x => (ISourceInfo)x).ToList();
                var preSelectedBuildings = gcTargetBuildings.DataSource as BindingList<ActivityPlannerSource_Dto>;

                foreach (BUILDING bdg in allBuildings)
                {
                    var currentStatusCode = listOfStsConfigs.FirstOrDefault(x => x.ID == bdg.BUILDINGSTATUS)?.STATUSCODE;
                    
                    var apsdto = new ActivityPlannerSource_Dto
                    {
                        SourceType = SourceTypes.Building.ToString(),
                        SourceCode = bdg.BUILDINGCODE,
                        PriorStatusCode = currentStatusCode
                    };
                    lstOfSourceInfo.Add(apsdto);
                }

                if (preSelectedBuildings != null && preSelectedBuildings.Count > 0)
                {
                    foreach (ActivityPlannerSource_Dto p in preSelectedBuildings)
                    {
                        lstOfSourceInfo.RemoveAll(x => x.SourceCode == p.SourceCode);
                    }
                }
            }
            //else
            //if (cmbSourceType.EditValue.ToString() == SourceTypes.Phase.ToString())
            //    {
            //        var stsId = ACTIVITYCONFIG_BLL.MyBLL.Get_ActivityConfig(SourceTypes.Phase.ToString(), (int)ldtActivity.EditValue, (int)ldtActivityAction.EditValue);
            //        var listOfStsConfigs = STATUSCONFIG_BLL.MyBLL.DAL.Select_All();

            //        var allPhases = PHASE_BLL.MyBLL.DAL.SelectPhasesforBulkStatusChangeRequest();
            //           // allPhases = allPhases.Where(x => x.PHASESTATUS != stsId.SOURCEDESIREDSTATUS).ToList();

            //        foreach(PHASE ph in allPhases)
            //        {
            //            var currentStatusCode = listOfStsConfigs.FirstOrDefault(x=>x.ID == ph.PHASESTATUS)?.STATUSCODE;
            //           // var src = ((ISourceInfo)ph);
            //            var apsdto = new ActivityPlannerSource_Dto
            //            {
            //                SourceType = SourceTypes.Phase.ToString(),
            //                SourceCode = ph.PHASECODE,
            //                PriorStatusCode = currentStatusCode
            //            };
            //            lstOfSourceInfo.Add(apsdto);
            //        }

            //        var preSelectedReqDtls = gcTargetBuildings.DataSource as BindingList<ActivityPlannerSource_Dto>;
            //        if (preSelectedReqDtls != null && preSelectedReqDtls.Count > 0)
            //        {
            //            foreach (ActivityPlannerSource_Dto p in preSelectedReqDtls)
            //            {
            //                lstOfSourceInfo.RemoveAll(x => x.SourceCode == p.SourceCode);
            //            }
            //        }
            //    }

            
           

            //, PriorStatusCode = x.CurrentStatusId
            frm.SearchSource = lstOfSourceInfo.OrderBy(x=>x.SourceCode);//lstOfSourceInfo.Select(x => new ActivityPlannerSource_Dto { SourceCode = x.SourceCode , PriorStatusCode = x. }).ToList();
            frm.HideColumns("SourceType", "ActionDate");
            frm.Visible = true;
        }

        private void OnBldgMultiSelection(object sender, SearchSelectionEventArg e)
        {
            if (e.SelectedObjects == null || e.SelectedObjects.Count == 0)
                return;

            var newlySelectedItems = e.SelectedObjects.OfType<ActivityPlannerSource_Dto>().ToList();
            if (newlySelectedItems.Count <= 0)
            {
                CommonTasks.ShowPopup("Please do Valid Selection and ReTry");
                return;
            }

            lciActionDate.Enabled = false;
            lciActivityId.Enabled = false;
            lciActivityActionId.Enabled = false;
            lciBRFRevNo.Enabled = false;

            var newBuilding = TryGetSingleBuildingCode(newlySelectedItems);
            if (newBuilding == null)
            {
                // ERROR: user selected phases from multiple buildings (or invalid codes)
                CommonTasks.ShowPopup("Please select phases from a single building only, then retry.");
                return;
            }

            var preSelectedItems = gcTargetBuildings.DataSource as BindingList<ActivityPlannerSource_Dto>;


            // 2) If there are preselected items, new must match
            var preBuilding = TryGetSingleBuildingCode(preSelectedItems.ToList());
            if (preBuilding != null && !string.Equals(preBuilding, newBuilding, StringComparison.OrdinalIgnoreCase))
            {
                // ERROR: new selection is a different building than what was already selected
                CommonTasks.ShowPopup("You already have buildings from a differenct Job. Please select Buildings from the same Job and retry.");
                return;
            }

            // Use BindingList so that grid automatically refreshes
            BindingList<ActivityPlannerSource_Dto> sourceItems;

            if (gcTargetBuildings.DataSource == null)
            {
                sourceItems = new BindingList<ActivityPlannerSource_Dto>();
                gcTargetBuildings.DataSource = sourceItems;
            }
            else
            {
                // Try to cast existing DataSource
                sourceItems = gcTargetBuildings.DataSource as BindingList<ActivityPlannerSource_Dto>;
                if (sourceItems == null)
                {
                    // If it's a List, convert to BindingList
                    var tempList = gcTargetBuildings.DataSource as List<ActivityPlannerSource_Dto>;
                    sourceItems = tempList != null ? new BindingList<ActivityPlannerSource_Dto>(tempList) : new BindingList<ActivityPlannerSource_Dto>();
                    gcTargetBuildings.DataSource = sourceItems;
                }
            }

            // Add new items
            foreach (var item in newlySelectedItems)
            {

                var n = new ActivityPlannerSource_Dto
                {
                    SourceCode = item.SourceCode,
                    SourceType = cmbSourceType.EditValue.ToString(),
                    ActionDate = dtpActionDate.DateTime
                };
                sourceItems.Add(n);
            }

            // Optional: refresh grid view
            gcTargetBuildings.RefreshDataSource();

            
        }
        private static string TryGetSingleBuildingCode(IEnumerable<ActivityPlannerSource_Dto> items)
        {
            if (items == null || items.Count() <= 0 ) 
                return null;

            string building = null;

            foreach (ActivityPlannerSource_Dto it in items)
            {
                var jc = GetJobCode(it.SourceCode);
                if (jc == null) return null; // invalid code

                if (building == null)
                    building = jc;
                else if (!string.Equals(building, jc, StringComparison.OrdinalIgnoreCase))
                    return null; // mixed buildings
            }

            return building; // null if empty, or building code if consistent
        }

        //private static bool IsSingleBuilding(List<ActivityPlannerSource_Dto> newlySelectedItems)
        //{
        //    bool isSingleBuilding =   newlySelectedItems.Select(x => GetBuildingCode(x.SourceCode))
        //                                                .Where(b => b != null)
        //                                                .Distinct(StringComparer.OrdinalIgnoreCase)
        //                                                .Take(2)
        //                                                .Count() == 1;
        //    return isSingleBuilding;
        //}
        private static string GetJobCode(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode) || buildingCode.Length < 9)
            {
                return string.Empty; // Or handle as an error/log as needed
            }
            // Safely extract fixed number of characters
            return buildingCode.Substring(0, 9);
         
        }


        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var rows = new List<PhaseStatusBulkEmailRow_Dto>();

            rows.Add(new PhaseStatusBulkEmailRow_Dto
            {
                Phase = "001",
                CurrentStatus = "AIP",
                CompletedDate = "5-Nov-25",
                ScheduledDate = "20-Nov-25",
                EarlierStatus = "JIE",
                HighlightRed = true
            });

            rows.Add(new PhaseStatusBulkEmailRow_Dto
            {
                Phase = "101",
                CurrentStatus = "JIE"
            });

            string html = EmailTemplateHelperCopy.GeneratePhaseStatusEmail(
                "SN-A1039-01",
                rows,
                "John Doe"
            );

        }        
        private void gvTargetPhases_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType != GridMenuType.Row) return;

            var view = (GridView)sender;

            // Ensure the clicked row becomes focused
            view.FocusedRowHandle = e.HitInfo.RowHandle;

            // Add DevExpress built-in delete command
            e.Menu.Items.Add(new DXMenuItem("Delete row", (o, args) =>
            {
                if (view.FocusedRowHandle >= 0)
                {
                    view.DeleteRow(view.FocusedRowHandle);
                    var ds = view.DataSource as BindingList<ActivityPlannerSource_Dto>;
                    if(ds.Count() <= 0)
                    {
                        lciActionDate.Enabled = true;
                        lciActivityId.Enabled = true;
                        lciActivityActionId.Enabled = true;
                        lciBRFRevNo.Enabled = true;
                    }
                    else
                    {
                        lciActionDate.Enabled = false;
                        lciActivityId.Enabled = false;
                        lciActivityActionId.Enabled = false;
                        lciBRFRevNo.Enabled = false;
                    }
                }
            }));
        }

        private void ldtActivityAction_EditValueChanged(object sender, EventArgs e)
        {
            if (ldtActivityAction.EditValue != null)
            {
                if (ldtActivityAction.Text == "Completed")
                {
                   // CommonTasks.ShowPopup("Completed");
                    dtpActionDate.Properties.MaxValue = DateTime.Today;
                }
                else
                {
                    dtpActionDate.Properties.MaxValue = DateTime.MaxValue;
                }
            }
        }
    }
}





