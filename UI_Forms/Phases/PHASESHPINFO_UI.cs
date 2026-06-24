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
using AJM.UserControls;
using AJM.UI_Forms.CustomForms;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class PHASESHPINFO_UI : XtraForm
    {
        int? InMemId = null;
        PHASE InMemPhase = null;
        bool InMemIsActive = false;

        public PHASESHPINFO_UI()
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
        }

        #region "UserInterface Interactions"

        private void InitControls()
        {           
            dtpSHPSchStartDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpSHPSchStartDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpSHPActualStartDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpSHPActualStartDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpSHPSchCompDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpSHPSchCompDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpSHPActualCompDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpSHPActualCompDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;

            phaseSearchUC1.InitPhaseSearchUC();            
        }
        private void ClearControls()
        {
            InMemId = null;
            InMemPhase = null;
            InMemIsActive = false;           
            dtpSHPSchStartDate.EditValue = DateTime.Now;
            dtpSHPActualStartDate.EditValue = DateTime.Now;
            dtpSHPSchCompDate.EditValue = DateTime.Now;
            dtpSHPActualCompDate.EditValue = DateTime.Now;
            txtNotes.Text = "";
            txtShippedWeight.Text = "";
            txtCreatedBy.Text = "";
            txtUpdatedBy.Text = "";
            dtpCreatedDate.EditValue = DateTime.Now;
            dtpUpdatedDate.EditValue = DateTime.Now;
        }
        private void SetControlsReadOnly(bool state)
        {          
            dtpSHPSchStartDate.Properties.ReadOnly = state;
            dtpSHPActualStartDate.Properties.ReadOnly = state;
            dtpSHPSchCompDate.Properties.ReadOnly = state;
            dtpSHPActualCompDate.Properties.ReadOnly = state;
            txtShippedWeight.Properties.ReadOnly = state;
            txtNotes.Properties.ReadOnly = state;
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
        private PHASESHPINFO GetCurrentPhaseshpinfo()
        {
            PHASESHPINFO rec = new PHASESHPINFO();
            rec.ID = InMemId;
            rec.ISACTIVE = InMemIsActive;
            rec.PHASECODE = InMemPhase.PHASECODE;
            rec.PHASESHPREV = InMemPhase.PHASEREVISION;

            if (!string.IsNullOrEmpty(txtShippedWeight.Text))
             rec.SHIPPEDWEIGHT = decimal.Parse(txtShippedWeight.Text);           

            if (dtpSHPSchStartDate.EditValue != null)
                rec.SHP_SCHSTARTDATE = dtpSHPSchStartDate.DateTime;
            else
                rec.SHP_SCHSTARTDATE = null;

            if (dtpSHPActualStartDate.EditValue != null)
                rec.SHP_ACTUALSTARTDATE = dtpSHPActualStartDate.DateTime;
            else
                rec.SHP_ACTUALSTARTDATE = null;

            if (dtpSHPSchCompDate.EditValue != null)
                rec.SHP_SCHCOMPDATE = dtpSHPSchCompDate.DateTime;
            else
                rec.SHP_SCHCOMPDATE = null;

            if (dtpSHPActualCompDate.EditValue != null)
                rec.SHP_ACTUALCOMPDATE = dtpSHPActualCompDate.DateTime;
            else
                rec.SHP_ACTUALCOMPDATE = null;
         
            rec.PHASESHPNOTES = txtNotes.Text;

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

        private void DisplayPhaseshpinfo(PHASESHPINFO rec)
        {
            InMemId = rec.ID;
            InMemIsActive = rec.ISACTIVE==true?true:false;
            InMemPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(rec.PHASECODE, rec.PHASESHPREV);
            dtpSHPSchStartDate.EditValue = rec.SHP_SCHSTARTDATE;
            dtpSHPActualStartDate.EditValue = rec.SHP_ACTUALSTARTDATE;
            dtpSHPSchCompDate.EditValue = rec.SHP_SCHCOMPDATE;
            dtpSHPActualCompDate.EditValue = rec.SHP_ACTUALCOMPDATE;
            txtNotes.Text = rec.PHASESHPNOTES;
            txtShippedWeight.Text = rec.SHIPPEDWEIGHT.ToString();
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
            frm.SearchSelection += new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.PHASESHPINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PHASESHPINFO rec = e.SelectedObject as PHASESHPINFO;
            DisplayPhaseshpinfo(rec);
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
            }
            else
            {
                PHASESHPINFO rec = GetCurrentPhaseshpinfo();
                rec.CurrentState = RECORDSTATE.Record_Added;
                PHASESHPINFO_BLL.MyBLL.Save(rec);
                DisplayPhaseshpinfo(rec);
                this.SetControlsReadOnly(true);
                this.SetButtonsActiviation(btnAdd.Name, false);
                this.btnAdd.Caption = "Add New";
            }
        }
        private void btnUpdate_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnUpdate.Caption == "Update")
            {
                if (InMemPhase == null)
                {
                    CommonTasks.ShowPopup("Please Select Phase before Update !");
                    return;
                }
                else
                {
                    this.btnUpdate.Caption = "Apply Changes";
                    this.SetControlsReadOnly(false);
                    this.SetButtonsActiviation(btnUpdate.Name, true);
                }
            }
            else
            {
                PHASESHPINFO rec = GetCurrentPhaseshpinfo();
                if (rec.ID != null)
                {
                    rec.CurrentState = RECORDSTATE.Record_Updated;
                    PHASESHPINFO_BLL.MyBLL.Save(rec);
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
                PHASESHPINFO rec = GetCurrentPhaseshpinfo();
                if (rec.ID != null)
                {
                    rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PHASESHPINFO_BLL.MyBLL.Save(rec);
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
                if (InMemId != null)
                    DisplayPhaseshpinfo(PHASESHPINFO_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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

        private void phaseSearchUC_SearchSelection(object sender, PhaseSearchEvents e)
        {
            if (e.SelectedPhase != null)
            {
                InMemPhase = e.SelectedPhase;
            
                PHASESHPINFO phshp = PHASESHPINFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(InMemPhase.PHASECODE);
                if(phshp == null)
                {
                    phshp = new PHASESHPINFO();
                    phshp.CurrentState = RECORDSTATE.Record_Added;
                    phshp.PHASECODE = InMemPhase.PHASECODE;
                    phshp.PHASESHPREV = InMemPhase.PHASEREVISION;
                    phshp.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    phshp.CREATEDDATE = DateTime.Now;
                    phshp.UPDATEDBY = null;
                    phshp.UPDATEDDATE = null;
                    phshp.ISACTIVE = true;
                    phshp.SHIPPEDWEIGHT = 0;
                    PHASESHPINFO_BLL.MyBLL.Save(phshp);
                }
                DisplayPhaseshpinfo(phshp);
                activityPlannerUC1.InitActivityPlanner(InMemPhase, Utils.Departments.SHP);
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
                STATUSCHANGE_UI frm = new STATUSCHANGE_UI(InMemPhase, Utils.Departments.SHP);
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





