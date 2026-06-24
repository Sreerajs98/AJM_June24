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
using Securities.BLL;
using AJM.UI_Forms.CustomForms;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class BUILDINGENGINFO_UI : XtraForm
    {            
        
        public BUILDINGENGINFO_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            buildingSearchUC1.InitBuildingSearchUC();

			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtBuildingEngNotes.Text = "";
			txtBuildingCode.Text = "";
			txtBuildingEngRev.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = state;
			txtBuildingEngNotes.Properties.ReadOnly = state;
			txtBuildingCode.Properties.ReadOnly = state;
			txtBuildingEngRev.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;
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
        private BUILDINGENGINFO GetCurrentBuildingenginfo()
        {
            BUILDINGENGINFO rec = new BUILDINGENGINFO();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.BUILDINGENGNOTES = txtBuildingEngNotes.Text;
			rec.BUILDINGCODE = txtBuildingCode.Text;
			if (!(string.IsNullOrEmpty(txtBuildingEngRev.Text)))
				rec.BUILDINGENGREV = int.Parse(txtBuildingEngRev.Text);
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
     
        private void DisplayBuildingenginfo(BUILDINGENGINFO rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			txtBuildingEngNotes.Text = rec.BUILDINGENGNOTES;
			txtBuildingCode.Text = rec.BUILDINGCODE;
			if(rec.BUILDINGENGREV != null)
				txtBuildingEngRev.Text = rec.BUILDINGENGREV.ToString();
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
            buildingSearchUC1.InitBuildingSearchUC();
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.BUILDINGENGINFO_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            BUILDINGENGINFO rec = e.SelectedObject as BUILDINGENGINFO;
            DisplayBuildingenginfo(rec);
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
                BUILDINGENGINFO rec = GetCurrentBuildingenginfo();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                BUILDINGENGINFO_BLL.MyBLL.Save(rec);
                DisplayBuildingenginfo(rec);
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
                 BUILDINGENGINFO rec = GetCurrentBuildingenginfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    BUILDINGENGINFO_BLL.MyBLL.Save(rec);					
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
                BUILDINGENGINFO rec = GetCurrentBuildingenginfo();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    BUILDINGENGINFO_BLL.MyBLL.Save(rec);                   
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
					DisplayBuildingenginfo(BUILDINGENGINFO_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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
        private void tabbedControlGroup1_SelectedPageChanged(object sender, DevExpress.XtraLayout.LayoutTabPageChangedEventArgs e)
        {
            if (e.Page.Text == "Drawing Planner")
            {
                ReLoadPlannerInfo();
            }
        }

        private void ReLoadPlannerInfo()
        {
            var bdg = buildingSearchUC1.SelectedBuilding;
            if (bdg != null)
            {
                activityPlannerUC1.InitActivityPlanner(bdg, Utils.Departments.ENG);

            }
        }
        private void buildingSearchUC1_SearchSelection(object sender, UserControls.BuildingSearchEvents e)
        {
            if (e.SelectedBuilding != null)
            {
                BUILDINGENGINFO bdgEngInfo = BUILDINGENGINFO_BLL.MyBLL.DAL.SelectActive_ByBuildingCode(e.SelectedBuilding.BUILDINGCODE);
                if (bdgEngInfo != null)
                {
                    DisplayBuildingenginfo(bdgEngInfo);
                }
                else
                {
                    bdgEngInfo = new BUILDINGENGINFO();
                    bdgEngInfo.CurrentState = RECORDSTATE.Record_Added;
                    bdgEngInfo.BUILDINGCODE = e.SelectedBuilding.BUILDINGCODE;
                    bdgEngInfo.BUILDINGENGREV = e.SelectedBuilding.BUILDINGREVISION;
                    bdgEngInfo.ISACTIVE = true;
                    bdgEngInfo.CREATEDBY = AppSession.CurrentUser.NAME;
                    bdgEngInfo.CREATEDDATE = DateTime.Now;
                    BUILDINGENGINFO_BLL.MyBLL.Save(bdgEngInfo);
                    DisplayBuildingenginfo(bdgEngInfo);
                }
                ReLoadPlannerInfo();              
            }
        }       

        private void drawingPlannerUC1_DrawingPlansChanged(object sender, EventArgs e)
        {
            buildingSearchUC1.InitBuildingSearchUC();
        }

        private void sbtnChangeStatus_Click(object sender, EventArgs e)
        {
            var  BuidlingEngInfo = GetCurrentBuildingenginfo();
            if (BuidlingEngInfo != null)
            {
                BUILDING bdg = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(BuidlingEngInfo.BUILDINGCODE);
                if (bdg != null)
                {
                    STATUSCHANGE_UI frm = new STATUSCHANGE_UI(bdg, Utils.Departments.ENG);
                    frm.ShowDialog();
                    buildingSearchUC1.InitBuildingSearchUC();
                }
                else
                    CommonTasks.ShowPopup("Please Select Valid Building before Proceeding");
            }
            else
                CommonTasks.ShowPopup("Please Select Valid Building before Proceeding");
        }

        private void sbtnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }      
    }
}





