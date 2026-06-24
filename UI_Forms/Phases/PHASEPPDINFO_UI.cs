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
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class PHASEPPDINFO_UI : XtraForm
    {
        int? InMemId = null;
        PHASE InMemPhase = null;
        bool InMemIsActive = false;
        
        public PHASEPPDINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {          
			dtpFABSchStartDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpFABSchStartDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpFABActRelDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpFABActRelDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpFABCompSchDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpFABCompSchDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpFABCompActDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpFABCompActDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;

            phaseSearchUC1.InitPhaseSearchUC();
          
        }
        private void ClearControls()
        {
            InMemId = null;
            InMemIsActive = false;
            dtpFABSchStartDate.EditValue = null;
            dtpFABActRelDate.EditValue = null;
            dtpFABCompSchDate.EditValue = null;
            dtpFABCompActDate.EditValue = null;
			txtFabVarianceReason.Text = "";		
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
            dtpCreatedDate.EditValue = null;
            dtpUpdatedDate.EditValue = null;
			
        }
        private void SetControlsReadOnly(bool state)
        {			
			dtpFABSchStartDate.Properties.ReadOnly = state;
			dtpFABActRelDate.Properties.ReadOnly = state;
			dtpFABCompSchDate.Properties.ReadOnly = state;
			dtpFABCompActDate.Properties.ReadOnly = state;
			txtFabVarianceReason.Properties.ReadOnly = state;		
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
        private PHASEPPDINFO GetCurrentPhaseppdinfo()
        {
            PHASEPPDINFO rec = new PHASEPPDINFO();
            rec.ID = InMemId;
            rec.PHASECODE = InMemPhase.PHASECODE;
            rec.PHASEPPDREV = InMemPhase.PHASEREVISION;
            rec.ISACTIVE = InMemIsActive;
            

            if (dtpFABSchStartDate.EditValue != null)
                rec.FAB_SCHSTARTDATE = dtpFABSchStartDate.DateTime;
            else
                rec.FAB_SCHSTARTDATE = null;

            if (dtpFABActRelDate.EditValue != null)
                rec.FAB_ACTRELDATE = dtpFABActRelDate.DateTime;
            else
                rec.FAB_ACTRELDATE = null;

            if (dtpFABCompSchDate.EditValue != null)
                rec.FAB_COMPSCHDATE = dtpFABCompSchDate.DateTime;
            else
                rec.FAB_COMPSCHDATE = null;

            if (dtpFABCompActDate.EditValue != null)
                rec.FAB_COMPACTDATE = dtpFABCompActDate.DateTime;
            else
                rec.FAB_COMPACTDATE = null;

            rec.FABVARIANCEREASON = txtFabVarianceReason.Text;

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
     
        private void DisplayPhaseppdinfo(PHASEPPDINFO rec)
        {
            InMemId = rec.ID;
            InMemIsActive = rec.ISACTIVE==true?true:false;
            InMemPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(rec.PHASECODE);

			dtpFABSchStartDate.EditValue = rec.FAB_SCHSTARTDATE;
			dtpFABActRelDate.EditValue = rec.FAB_ACTRELDATE;
			dtpFABCompSchDate.EditValue = rec.FAB_COMPSCHDATE;
			dtpFABCompActDate.EditValue = rec.FAB_COMPACTDATE;
			txtFabVarianceReason.Text = rec.FABVARIANCEREASON;           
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
            frm.SearchSource = DataAccessLogic.PHASEPPDINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PHASEPPDINFO rec = e.SelectedObject as PHASEPPDINFO;
            DisplayPhaseppdinfo(rec);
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
                PHASEPPDINFO rec = GetCurrentPhaseppdinfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PHASEPPDINFO_BLL.MyBLL.Save(rec);
                DisplayPhaseppdinfo(rec);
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
                 PHASEPPDINFO rec = GetCurrentPhaseppdinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PHASEPPDINFO_BLL.MyBLL.Save(rec);					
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
                PHASEPPDINFO rec = GetCurrentPhaseppdinfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PHASEPPDINFO_BLL.MyBLL.Save(rec);                   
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
                    DisplayPhaseppdinfo(PHASEPPDINFO_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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
                PHASEPPDINFO phshp = PHASEPPDINFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(InMemPhase.PHASECODE);
                if (phshp == null)
                {
                    phshp = new PHASEPPDINFO();
                    phshp.CurrentState = RECORDSTATE.Record_Added;
                    phshp.PHASECODE = InMemPhase.PHASECODE;
                    phshp.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    phshp.CREATEDDATE = DateTime.Now;                  
                    phshp.ISACTIVE = true;                  
                    PHASEPPDINFO_BLL.MyBLL.Save(phshp);
                }
                DisplayPhaseppdinfo(phshp);
                activityPlannerUC1.InitActivityPlanner(InMemPhase, Utils.Departments.PPD);
            }
        }

        private void sbtnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sbtnChangeStatus_Click(object sender, EventArgs e)
        {
            if (InMemPhase != null)
            {
                STATUSCHANGE_UI frm = new STATUSCHANGE_UI(InMemPhase, Utils.Departments.PPD);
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





