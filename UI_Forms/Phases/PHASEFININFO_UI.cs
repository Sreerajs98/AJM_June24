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
using System.Collections.Generic;
using AJM.UI_Forms.CustomForms;
using Securities.BLL;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;


namespace AJM.UI_Forms
{
    public partial class PHASEFININFO_UI : XtraForm
    {
        int? InMemId = null;
        PHASE InMemPhase= null;
        bool InMemIsActive = false;

        
        public PHASEFININFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            dtpPCRequestedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpPCRequestedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpPCGivenDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpPCGivenDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpSCRequestedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpSCRequestedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpSCGivenDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpSCGivenDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpLastShipDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpLastShipDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;

            phaseSearchUC1.InitPhaseSearchUC();

            gcPaymentTrans.DataSource = new List<PAYMENT>();
            gclmnSubcontractor.ColumnEdit = CommonTasks.GetRepItemLookup(PARTY_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
            gclmnSubcontractor.ColumnEdit.NullText = ""; 
            gclmnRequestedStatus.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.Select_AllStatuses(), "STATUSCODE", "ID");

            gcApprovalRequests.DataSource = new List<WORKFLOWTRAN>();
            gclmnApproverWFRoleId.ColumnEdit = CommonTasks.GetRepItemLookup(WORKFLOWROLE_BLL.MyBLL.DAL.Select_All(), "WORKFLOWROLENAME", "ID");
        }
        private void ClearControls()
        {
            dtpPCRequestedDate.EditValue = DateTime.Now;
            dtpPCGivenDate.EditValue = DateTime.Now;
            dtpSCRequestedDate.EditValue = DateTime.Now;
            dtpSCGivenDate.EditValue = DateTime.Now;

			dtpLastShipDate.EditValue = DateTime.Now;
         
            txtPhaseFinNotes.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;			
        }
        private void SetControlsReadOnly(bool state)
        {
            dtpPCRequestedDate.Properties.ReadOnly = true;
            dtpPCGivenDate.Properties.ReadOnly = true;
            dtpSCRequestedDate.Properties.ReadOnly = true;
            dtpSCGivenDate.Properties.ReadOnly = true;

			dtpLastShipDate.Properties.ReadOnly = state;

            txtPhaseFinNotes.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = true;
            txtUpdatedBy.Properties.ReadOnly = true;
            dtpCreatedDate.Properties.ReadOnly = true;
            dtpUpdatedDate.Properties.ReadOnly = true;		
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
        private PHASEFININFO GetCurrentPhasefininfo()
        {
            PHASEFININFO rec = new PHASEFININFO();
            rec.ID = InMemId;
            rec.ISACTIVE = InMemIsActive;
            rec.PHASECODE = InMemPhase.PHASECODE;
            rec.PHASEFINREV = InMemPhase.PHASEREVISION;

            if (dtpPCRequestedDate.EditValue != null)
                rec.PC_REQUESTEDDATE = dtpPCRequestedDate.DateTime;
            else
                rec.PC_REQUESTEDDATE = null;
            if (dtpPCGivenDate.EditValue != null)
                rec.PC_GIVENDATE = dtpPCGivenDate.DateTime;
            else
                rec.PC_GIVENDATE = null;
            if (dtpSCRequestedDate.EditValue != null)
                rec.SC_REQUESTEDDATE = dtpSCRequestedDate.DateTime;
            else
                rec.SC_REQUESTEDDATE = null;
            if (dtpSCGivenDate.EditValue != null)
                rec.SC_GIVENDATE = dtpSCGivenDate.DateTime;
            else
                rec.SC_GIVENDATE = null;


            if (dtpLastShipDate.EditValue != null)
                rec.LASTSHIPDATE = dtpLastShipDate.DateTime;
            else
                rec.LASTSHIPDATE = null;
          
            rec.PHASEFINNOTES = txtPhaseFinNotes.Text;
	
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
     
        private void DisplayPhasefininfo(PHASEFININFO rec)
        {
            InMemId = rec.ID;        
            InMemIsActive = rec.ISACTIVE==true?true:false;
            InMemPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(rec.PHASECODE , rec.PHASEFINREV);
            dtpPCRequestedDate.EditValue = rec.PC_REQUESTEDDATE;
            dtpPCGivenDate.EditValue = rec.PC_GIVENDATE;
            dtpSCRequestedDate.EditValue = rec.SC_REQUESTEDDATE;
            dtpSCGivenDate.EditValue = rec.SC_GIVENDATE;

			dtpLastShipDate.EditValue = rec.LASTSHIPDATE;		

            txtPhaseFinNotes.Text = rec.PHASEFINNOTES;
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
                        
            if (!string.IsNullOrEmpty(rec.PHASECODE))
                gcPaymentTrans.DataSource = PAYMENT_BLL.MyBLL.DAL.Select_PhasePayments(rec.PHASECODE);
            else
                gcPaymentTrans.DataSource = null;			
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.PHASEFININFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PHASEFININFO rec = e.SelectedObject as PHASEFININFO;
            DisplayPhasefininfo(rec);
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
                PHASEFININFO rec = GetCurrentPhasefininfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PHASEFININFO_BLL.MyBLL.Save(rec);
                DisplayPhasefininfo(rec);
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
                 PHASEFININFO rec = GetCurrentPhasefininfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PHASEFININFO_BLL.MyBLL.Save(rec);					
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
                PHASEFININFO rec = GetCurrentPhasefininfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PHASEFININFO_BLL.MyBLL.Save(rec);                   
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
                    DisplayPhasefininfo(PHASEFININFO_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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
                PHASEFININFO phfin = PHASEFININFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(InMemPhase.PHASECODE);
                if (phfin == null)
                {
                    phfin = new PHASEFININFO();
                    phfin.CurrentState = RECORDSTATE.Record_Added;
                    phfin.PHASECODE = InMemPhase.PHASECODE;
                    phfin.PHASEFINREV = e.SelectedPhase.PHASEREVISION;
                    phfin.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    phfin.CREATEDDATE = DateTime.Now;
                    phfin.UPDATEDBY = null;
                    phfin.UPDATEDDATE = null;
                    phfin.ISACTIVE = true;                  
                    PHASEFININFO_BLL.MyBLL.Save(phfin);
                }               
                DisplayPhasefininfo(phfin);
            }
        }

        private void btniNewPayment_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
           
            if (InMemPhase != null)
            {
                PAYMENT_UI frm = new PAYMENT_UI(InMemPhase);
                frm.ShowDialog();
                gcPaymentTrans.DataSource = PAYMENT_BLL.MyBLL.DAL.Select_PhasePayments(InMemPhase.PHASECODE);
            }
            else
            {
                CommonTasks.ShowPopup("Please select a Valid Phase to proceed.");
            }
        }

        private void PHASEFININFO_UI_Load(object sender, EventArgs e)
        {
            RefreshRequestsList();

        }
        private void RefreshRequestsList()
        {
            gcApprovalRequests.DataSource = WORKFLOWTRAN_BLL.MyBLL.DAL.Get_PendingApprovalsByUser(AppSession.CurrentUser.ID);
        }
        private void gcApprovalRequests_DoubleClick(object sender, EventArgs e)
        {
            TakeAction();
        }

        private void TakeAction()
        {
            var selectedRow = gvbApprovalRequests.GetFocusedRow() as WORKFLOWTRAN;
            if (selectedRow != null)
            {
                if (string.IsNullOrEmpty(selectedRow.APPROVALSTATUS))
                {
                    RWFAPPROVAL_UI frm = new RWFAPPROVAL_UI(selectedRow);
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.ShowDialog();
                    RefreshRequestsList();
                }
                else
                {
                    CommonTasks.ShowPopup("Current Status Does not Allow Approvals");
                }
            }
        }
        
        private void gvbApprovalRequests_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvbApprovalRequests.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmViewRequest = new DXMenuItem("View Request", OnViewRequestClicked, AJM.Properties.Resources.Search_16);
                e.Menu.Items.Add(mitmViewRequest);

                var mitmTakeAction = new DXMenuItem("Take Action", OnTakeActionClicked, AJM.Properties.Resources.Update_16);
                e.Menu.Items.Add(mitmTakeAction);
            }
        }
        private void OnViewRequestClicked(object sender, EventArgs e)
        {
            var wfTran = gvbApprovalRequests.GetFocusedRow() as WORKFLOWTRAN;
            if (wfTran != null)
            {
                REQUEST_UI frm = new REQUEST_UI(wfTran.REQID);
                frm.ShowDialog();
            }
        }
        private void OnTakeActionClicked(object sender, EventArgs e)
        {
            var wfTran = gvbApprovalRequests.GetFocusedRow() as WORKFLOWTRAN;
            if (wfTran != null)
            {
                TakeAction();
            }
        }
    }
}





