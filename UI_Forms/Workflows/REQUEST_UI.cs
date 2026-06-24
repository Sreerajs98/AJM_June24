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
using Securities.BLL;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class REQUEST_UI : XtraForm
    {
        PHASE Phase = null;

        public REQUEST_UI()
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
            btnAdd_Click(null, null);
        }
        public REQUEST_UI(int? ReqId)
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
            var req = REQUEST_BLL.MyBLL.DAL.SelectBy_PK(ReqId);
            DisplayRequest(req);
        }
        public REQUEST_UI(PHASE ph)
        {
            InitializeComponent();
            Phase = ph;
            InitControls();
            this.SetControlsReadOnly(true);
            btnAdd_Click(null, null);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			CommonTasks.GetLookupEdit(ldtWorkflow,WORKFLOW_BLL.MyBLL.DAL.Select_All(),"NAME","ID");            
            CommonTasks.GetLookupEdit(ldtEmailGroup, EMAILGROUP_BLL.MyBLL.DAL.Select_All(), "EMAILGROUPNAME", "ID");
            var statuses = STATUSCONFIG_BLL.MyBLL.Select_AllActivePhaseStatuses(Departments.FIN.ToString(),true);
            CommonTasks.GetLookupEdit(ldtRequestedPhaseStatus,statuses ,"STATUSCODE", "ID");    

			dtpReqDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpReqDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;

            gcTargetPhases.DataSource = new List<REQUESTDETAIL>();
        }
        private void ClearControls()
        {
			txtId.Text = "";
			dtpReqDate.EditValue = DateTime.Now;
			txtApprovalStatus.Text = "";     
			//ldtRequestedPhaseStatus.EditValue = null;
            ldtEmailGroup.EditValue = null;
			txtRequestDesc.Text = "";
			txtRequestorId.Text = "";
			ldtWorkflow.EditValue = null;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;
			dtpReqDate.Properties.ReadOnly = true;
			txtApprovalStatus.Properties.ReadOnly = true;      
			ldtRequestedPhaseStatus.Properties.ReadOnly = state;
			txtRequestDesc.Properties.ReadOnly = state;
			txtRequestorId.Properties.ReadOnly = true;
			ldtWorkflow.Properties.ReadOnly = true;
            ldtEmailGroup.Properties.ReadOnly = true;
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
        private REQUEST GetCurrentRequest()
        {
            REQUEST rec = new REQUEST();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			if(dtpReqDate.EditValue != null)
				rec.REQUESTDATE = dtpReqDate.DateTime;
				else
				rec.REQUESTDATE = null;
			rec.APPROVALSTATUS = txtApprovalStatus.Text;
           
            if (ldtRequestedPhaseStatus.EditValue != null)
            {
                rec.REQUESTEDPHASESTATUS = int.Parse(ldtRequestedPhaseStatus.EditValue.ToString());
            }
            else
                rec.REQUESTEDPHASESTATUS = null;

		
			rec.REQUESTDESC = txtRequestDesc.Text;

            if (!string.IsNullOrEmpty(txtRequestorId.Text))
                rec.REQUESTORID = int.Parse(txtRequestorId.Text);
            else
                rec.REQUESTORID = null;

            if (ldtWorkflow.EditValue != null)
                rec.WORKFLOWID = int.Parse(ldtWorkflow.EditValue.ToString());
            else
                rec.WORKFLOWID = null;

            if (ldtEmailGroup.EditValue != null)
                rec.EMAILGROUPID = int.Parse(ldtEmailGroup.EditValue.ToString());
            else
                rec.EMAILGROUPID = null;
            return rec;
        }
        private List<REQUESTDETAIL> GetCurrentRequestDetails()
        {
            var targetPhases = gvTargetPhases.DataSource as List<REQUESTDETAIL>;
            return targetPhases;
        }
     
        private void DisplayRequest(REQUEST rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			dtpReqDate.EditValue = rec.REQUESTDATE;
			txtApprovalStatus.Text = rec.APPROVALSTATUS;

            if (rec.REQUESTEDPHASESTATUS != null)
                ldtRequestedPhaseStatus.EditValue = rec.REQUESTEDPHASESTATUS;
            else
                ldtRequestedPhaseStatus.EditValue = null;
			
			txtRequestDesc.Text = rec.REQUESTDESC;

            if (rec.REQUESTORID != null)
                txtRequestorId.Text = rec.REQUESTORID.ToString();
            else
                txtRequestorId.Text = "";

            if (rec.WORKFLOWID != null)
                ldtWorkflow.EditValue = rec.WORKFLOWID;
            else
                ldtWorkflow.EditValue = null;

            if (rec.EMAILGROUPID != null)
                ldtEmailGroup.EditValue = rec.EMAILGROUPID;
            else
                ldtEmailGroup.EditValue = null;

            if (rec.INNER_REQUESTDETAILREQUEST != null)
            {
                gcTargetPhases.DataSource = null;
                gcTargetPhases.DataSource = rec.INNER_REQUESTDETAILREQUEST;
            }
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.REQUEST_DAL.Singleton_Instance.Select_All().OrderByDescending(col => col.ID);
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            REQUEST rec = e.SelectedObject as REQUEST;
            DisplayRequest(rec);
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
                
                REQUEST req = new REQUEST();                
                req.APPROVALSTATUS = Approval_Statuses.ApprovalAwaited.ToString();
                req.REQUESTORID = AppSession.CurrentUser.ID;
                req.REQUESTDATE = DateTime.Now;              
                DisplayRequest(req);

            }
            else
            {
                REQUEST rec = GetCurrentRequest();
                List<REQUESTDETAIL> reqDtls = GetCurrentRequestDetails();              
                WAITPOPUP.Show("Processing...");
                try
                {
                    REQUEST_BLL.MyBLL.SaveRequest(rec,reqDtls);
                    rec = REQUEST_BLL.MyBLL.DAL.SelectBy_PK(rec.ID);
                    DisplayRequest(rec);
                    this.SetControlsReadOnly(true);
                    this.SetButtonsActiviation(btnAdd.Name, false);
                    this.btnAdd.Caption = "Add New";
                    WAITPOPUP.Hide();
                }
                catch(Exception ee)
                {                    
                    WAITPOPUP.Hide();
                    CommonTasks.ShowPopup(ee.Message);
                }               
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
                 REQUEST rec = GetCurrentRequest();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    REQUEST_BLL.MyBLL.Save(rec);					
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
                REQUEST rec = GetCurrentRequest();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    REQUEST_BLL.MyBLL.Save(rec);                   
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
					DisplayRequest(REQUEST_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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

        private void ldtRequestedPhaseStatus_EditValueChanged(object sender, EventArgs e)
        {
            STATUSCONFIG actsts = ldtRequestedPhaseStatus.GetSelectedDataRow() as STATUSCONFIG;
            if(actsts != null)
            {
                ldtWorkflow.EditValue = actsts.WORKFLOWID;
                ldtEmailGroup.EditValue = actsts.EMAILGROUPID;
            }
        }

        private void btnAddPhase_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(ldtRequestedPhaseStatus.EditValue == null)
            {
                CommonTasks.ShowPopup("Please Select Required Finance Status First !");
                return;
            }
            if (!ldtRequestedPhaseStatus.Properties.ReadOnly == true)
            {
                MULTISEARCH_UI frm = new MULTISEARCH_UI();
                frm.SearchSelection += new SearchSelectionHandler(OnPhaseMultiSelection);

                var allPhases = PHASE_BLL.MyBLL.DAL.SelectPhasesforRequestRaising();
                allPhases = allPhases.Where(x => x.FINANCESTATUS != (int)ldtRequestedPhaseStatus.EditValue).ToList();

                var preSelectedReqDtls = gcTargetPhases.DataSource as List<REQUESTDETAIL>;
                if(preSelectedReqDtls != null && preSelectedReqDtls.Count > 0)
                {
                    foreach (REQUESTDETAIL p in preSelectedReqDtls)
                    {
                        allPhases.RemoveAll(x=> x.SourceCode == p.TARGETPHASECODE && x.PHASEREVISION == p.TARGETPHASEREV);
                    }                    
                }
                frm.SearchSource = allPhases;
                frm.Visible = true;
            }
            else
            {
                CommonTasks.ShowPopup("Request is not in a Valid State to be Modified.");
            }

            //if (!ldtRequestedPhaseStatus.Properties.ReadOnly == true)
            //{
            //    SEARCHFORM_UI frm = new SEARCHFORM_UI();
            //    frm.SearchSelection += new SearchSelectionHandler(OnPhaseSelection);
            //    frm.SearchSource = PHASE_BLL.MyBLL.DAL.SelectPhasesforRequestRaising();
            //    frm.Visible = true;
            //}
            //else
            //{
            //    CommonTasks.ShowPopup("Request is not in a Valid State to be Modified.");
            //}
        }

        public void OnPhaseMultiSelection(object sender, SearchSelectionEventArg e)
        {
            List<object>  phaseObjectsList= e.SelectedObjects;
            List<PHASE> phasesSelected = phaseObjectsList.Cast<PHASE>().ToList();
            if (phasesSelected.Count <= 0)
            {
                CommonTasks.ShowPopup("No Phases Were Selected, Please ReTry");
                return;
            }


            foreach (PHASE rec in phasesSelected)
            {
                if (rec != null)
                {
                    REQUESTDETAIL reqDtl = new REQUESTDETAIL();
                    reqDtl.TARGETPHASECODE = rec.PHASECODE;
                    reqDtl.TARGETPHASEREV = rec.PHASEREVISION;

                    var gvsrc = gcTargetPhases.DataSource as List<REQUESTDETAIL>;

                    var existingReqDtl = gvsrc.Where(i => i.TARGETPHASECODE == rec.PHASECODE && i.TARGETPHASEREV == rec.PHASEREVISION).FirstOrDefault();
                    if (existingReqDtl != null)
                        CommonTasks.ShowPopup("This Phase Already Exists !");
                    else
                        gvsrc.Add(reqDtl);
                    gcTargetPhases.DataSource = null;
                    gcTargetPhases.DataSource = gvsrc;
                }

                //PHASE rec = e.SelectedObject as PHASE;
                //if (rec != null)
                //{
                //    REQUESTDETAIL reqDtl = new REQUESTDETAIL();
                //    reqDtl.TARGETPHASECODE = rec.PHASECODE;
                //    reqDtl.TARGETPHASEREV = rec.PHASEREVISION;

                //    var gvsrc = gcTargetPhases.DataSource as List<REQUESTDETAIL>;

                //    var existingReqDtl = gvsrc.Where(i => i.TARGETPHASECODE == rec.PHASECODE && i.TARGETPHASEREV == rec.PHASEREVISION).FirstOrDefault();
                //    if (existingReqDtl != null)
                //        CommonTasks.ShowPopup("This Phase Already Exists !");
                //    else
                //        gvsrc.Add(reqDtl);
                //    gcTargetPhases.DataSource = null;
                //    gcTargetPhases.DataSource = gvsrc;
            }
        }

        private void gvTargetPhases_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {         
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvTargetPhases.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmViewPhase = new DXMenuItem("Remove Phase", OnRemovePhaseClicked, AJM.Properties.Resources.Trash_16);
                e.Menu.Items.Add(mitmViewPhase);
               
            }
        }
        public void OnRemovePhaseClicked(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(txtId.Text)))
            {
                CommonTasks.ShowPopup("Request Modification is Locked Now");
                return;
            }
            var reqDtl = gvTargetPhases.GetFocusedRow() as REQUESTDETAIL;
            if (reqDtl != null)
            {
                gvTargetPhases.DeleteRow(gvTargetPhases.FocusedRowHandle);
                //reqDtl.CurrentState = RECORDSTATE.Record_Deleted;
                //REQUESTDETAIL_BLL.MyBLL.Save(reqDtl);
                //gcTargetPhases.DataSource = null;
                //gcTargetPhases.DataSource = REQUESTDETAIL_BLL.MyBLL.DAL.SelectByFK_RequestId(reqDtl.REQUESTID);
            }
        }
    }
}





