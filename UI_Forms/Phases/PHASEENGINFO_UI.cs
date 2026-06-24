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
    public partial class PHASEENGINFO_UI : XtraForm
    {
        int? InMemId = null;
        PHASE InMemPhase = null;
        bool InMemIsActive = false;
        
        public PHASEENGINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        { 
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
			txtBOMWeight.Text = "";
			txtEngPhaseNotes.Text = "";		
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			
        }
        private void SetControlsReadOnly(bool state)
        {  
			txtBOMWeight.Properties.ReadOnly = state;
			txtEngPhaseNotes.Properties.ReadOnly = state;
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
        private PHASEENGINFO GetCurrentPhaseenginfo()
        {
            PHASEENGINFO rec = new PHASEENGINFO();
            rec.ID = InMemId;
            rec.PHASECODE = InMemPhase.PHASECODE;
            rec.PHASEENGREV = InMemPhase.PHASEREVISION;
            rec.ISACTIVE = InMemIsActive;

            if (!(string.IsNullOrEmpty(txtBOMWeight.Text)))
                rec.BOMWEIGHT = decimal.Parse(txtBOMWeight.Text);
            else
                rec.BOMWEIGHT = 0;

			rec.PHASEENGNOTES = txtEngPhaseNotes.Text;                       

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
     
        private void DisplayPhaseenginfo(PHASEENGINFO rec)
        {
            InMemId = rec.ID;
            InMemIsActive = rec.ISACTIVE==true?true:false;
            InMemPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(rec.PHASECODE , rec.PHASEENGREV);
            if (rec.BOMWEIGHT != null)
                txtBOMWeight.Text = rec.BOMWEIGHT.ToString();
            else
                txtBOMWeight.Text = "";
            txtEngPhaseNotes.Text = rec.PHASEENGNOTES;          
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
            frm.SearchSource = DataAccessLogic.PHASEENGINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PHASEENGINFO rec = e.SelectedObject as PHASEENGINFO;
            DisplayPhaseenginfo(rec);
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
                PHASEENGINFO rec = GetCurrentPhaseenginfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PHASEENGINFO_BLL.MyBLL.Save(rec);
                DisplayPhaseenginfo(rec);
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
                 PHASEENGINFO rec = GetCurrentPhaseenginfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PHASEENGINFO_BLL.MyBLL.Save(rec);					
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
                PHASEENGINFO rec = GetCurrentPhaseenginfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PHASEENGINFO_BLL.MyBLL.Save(rec);                   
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
					DisplayPhaseenginfo(PHASEENGINFO_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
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
                PHASEENGINFO pheng = PHASEENGINFO_BLL.MyBLL.DAL.SelectBy_PhaseCode(InMemPhase.PHASECODE);
                if (pheng == null)
                {
                    pheng = new PHASEENGINFO();
                    pheng.CurrentState = RECORDSTATE.Record_Added;
                    pheng.PHASECODE = InMemPhase.PHASECODE;
                    pheng.PHASEENGREV = e.SelectedPhase.PHASEREVISION;
                    pheng.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    pheng.CREATEDDATE = DateTime.Now;
                    pheng.UPDATEDBY = null;
                    pheng.UPDATEDDATE = null;
                    pheng.ISACTIVE = true;
                    pheng.BOMWEIGHT = 0;
                    PHASEENGINFO_BLL.MyBLL.Save(pheng);
                }

                DisplayPhaseenginfo(pheng);
                activityPlannerUC1.InitActivityPlanner(e.SelectedPhase, Utils.Departments.ENG);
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
                STATUSCHANGE_UI frm = new STATUSCHANGE_UI(InMemPhase, Utils.Departments.ENG);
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





