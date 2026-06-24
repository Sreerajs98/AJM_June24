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
using AJM.UI_Forms.CustomForms;
using AJM.Utils;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class PHASEPMDINFO_UI : XtraForm
    {
        int? InMemId = null;
        PHASE InMemPhase = null;
        bool InMemIsActive = false;
        
        public PHASEPMDINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
            phaseSearchUC1.InitPhaseSearchUC();

            gclmnApproverWFRoleId.ColumnEdit = CommonTasks.GetRepItemLookup(WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");
            gclmnRequestedStatus.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.Select_AllActivePhaseStatuses(Departments.FIN.ToString()), "STATUSCODE", "ID");     
  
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
			txtPhasePMDNotes.Text = "";   
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;			
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtPhasePMDNotes.Properties.ReadOnly = state;         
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
        private PHASEPMDINFO GetCurrentPhasepmdinfo()
        {
            PHASEPMDINFO rec = new PHASEPMDINFO();
            rec.ID = InMemId;
            rec.ISACTIVE = InMemIsActive;
            rec.PHASECODE = InMemPhase.PHASECODE;
            rec.PHASEPMDREV = InMemPhase.PHASEREVISION;
            rec.PHASEPMDNOTES = txtPhasePMDNotes.Text;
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
     
        private void DisplayPhasepmdinfo(PHASEPMDINFO rec)
        {
            InMemId = rec.ID;
            InMemIsActive = rec.ISACTIVE==true?true:false;
            InMemPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(rec.PHASECODE, rec.PHASEPMDREV);            
			txtPhasePMDNotes.Text = rec.PHASEPMDNOTES;		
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
            frm.SearchSource = DataAccessLogic.PHASEPMDINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PHASEPMDINFO rec = e.SelectedObject as PHASEPMDINFO;
            DisplayPhasepmdinfo(rec);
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
                PHASEPMDINFO rec = GetCurrentPhasepmdinfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PHASEPMDINFO_BLL.MyBLL.Save(rec);
                DisplayPhasepmdinfo(rec);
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
                 PHASEPMDINFO rec = GetCurrentPhasepmdinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PHASEPMDINFO_BLL.MyBLL.Save(rec);					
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
            PHASE rec = phaseSearchUC1.SelectedPhase;
            if (rec.ID != null)
            {
                if (btnDelete.Caption == "Delete")
                {
                    this.btnDelete.Caption = "Confirm Delete";
                    this.SetButtonsActiviation(btnDelete.Name, true);

                }
                else
                {
                    var actplans = ACTIVITYPLAN_BLL.MyBLL.DAL.Get_SourceActivityPlans(rec.PHASECODE, rec.PHASEREVISION);
                    if (actplans.Count > 1)
                    {
                        CommonTasks.ShowPopup("Cant be deleted as activity plans found against this phase");
                    }
                    else
                    {
                        rec.CurrentState = RECORDSTATE.Record_Deleted;
                        PHASE_BLL.MyBLL.DAL.DeletePhase(rec.PHASECODE, rec.PHASEREVISION);
                        this.btnDelete.Caption = "Delete";
                        this.ClearControls();
                        this.SetButtonsActiviation(btnDelete.Name, false);
                        phaseSearchUC1.SelectedPhase = null;
                        phaseSearchUC1.InitPhaseSearchUC();
                    }
                }
            }
            else
                MessageBox.Show("Please Select a Valid Record to Delete ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnCancel_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnUpdate.Caption == "Apply Changes" || btnDelete.Caption == "Confirm Delete")
            {
				if(InMemId != null)
                    DisplayPhasepmdinfo(PHASEPMDINFO_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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

        private void phaseSearchUC1_SearchSelection(object sender, UserControls.PhaseSearchEvents e)
        {
            if (e.SelectedPhase != null)
            {
                InMemPhase = e.SelectedPhase;
                PHASEPMDINFO pheng = PHASEPMDINFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(InMemPhase.PHASECODE);
                if (pheng == null)
                {
                    pheng = new PHASEPMDINFO();
                    pheng.CurrentState = RECORDSTATE.Record_Added;
                    pheng.PHASECODE = InMemPhase.PHASECODE;
                    pheng.PHASEPMDREV = e.SelectedPhase.PHASEREVISION;
                    pheng.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    pheng.CREATEDDATE = DateTime.Now;
                    pheng.UPDATEDBY = null;
                    pheng.UPDATEDDATE = null;
                    pheng.ISACTIVE = true;                   
                    PHASEPMDINFO_BLL.MyBLL.Save(pheng);
                }

                DisplayPhasepmdinfo(pheng);

                gcApprovalRequests.DataSource = WORKFLOWTRAN_BLL.MyBLL.DAL.Get_ApprovalsHistoryBySourceCode(e.SelectedPhase.PHASECODE);
                activityPlannerUC1.InitActivityPlanner(e.SelectedPhase, Utils.Departments.PMD);
            }
        }
               
        private void sbtnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sbtnReqFinStsChange_Click(object sender, EventArgs e)
        {
            if(InMemPhase != null)
            {
                REQUEST_UI frm = new REQUEST_UI(InMemPhase);
                frm.ShowDialog();
                phaseSearchUC1.InitPhaseSearchUC();
                gcApprovalRequests.DataSource = WORKFLOWTRAN_BLL.MyBLL.DAL.Get_ApprovalsHistoryBySourceCode(InMemPhase.PHASECODE);
            }          
        }

        private void sbtnChangePhaseStatus_Click(object sender, EventArgs e)
        {
            CommonTasks.ShowPopup("Functionality has been Moved to BulkStatus Update Screen.");
            return;

            if (InMemPhase != null)
            {
                STATUSCHANGE_UI frm = new STATUSCHANGE_UI(InMemPhase, Utils.Departments.PMD);
                frm.ShowDialog();
                phaseSearchUC1.InitPhaseSearchUC();
            }
            else
                CommonTasks.ShowPopup("Please Select Valid Phase before Proceeding");
        }

        private void activityPlannerUC1_ActivityPlanChanged(object sender, EventArgs e)
        {
            phaseSearchUC1.InitPhaseSearchUC();
        }
    }
}





