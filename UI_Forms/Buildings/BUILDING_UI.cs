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

namespace AJM.UI_Forms
{
    public partial class BUILDING_UI : XtraForm
    {
        int? InMemId = null;
        string InMemJobCode = null;
        int? InMemJobRev = 0;

        public BUILDING_UI(string JobCode , int JobRev)
        {
            InitializeComponent();           
            this.SetControlsReadOnly(true);
            InMemJobCode = JobCode;
            InMemJobRev = JobRev;
            InitControls();
            btnAdd_Click(null, null);
        }
        public BUILDING_UI(BUILDING bdg)
        {
            InitializeComponent();           
            this.SetControlsReadOnly(true);
            InMemJobCode = bdg.JOBCODE;
            InMemId = bdg.ID;
            InitControls();
            DisplayBuilding(bdg);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtJob, JOB_BLL.MyBLL.DAL.Select_All(), "JOBCODE", "JOBCODE");
            CommonTasks.GetLookupEdit(ldtBuildingStatus, STATUSCONFIG_BLL.MyBLL.DAL.Select_All(), "STATUSCODE", "ID");
            CommonTasks.GetLookupEdit(ldtIdenticalTo, BUILDING_BLL.MyBLL.DAL.GetCandidateIdenticalBuildings(InMemJobCode), "BUILDINGNUMBER", "ID");

			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
            txtBuildingCode.Text = "";
			txtBuildingNumber.Text = "";
            txtBuildingRevision.Text = "";
			txtBuildingDetails.Text = "";
			txtSiteInfo.Text = "";
			txtQuantity.Text = "";			
			txtEstimatedWeight.Text = "";
			ldtBuildingStatus.Text = "";

            ldtIdenticalTo.EditValue = null;
			ckbIsOutSourced.Checked = false;
			ldtJob.EditValue = null;
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
			txtProcessingStatus.Text = "";
			txtRevisionStatus.Text = "";			
		
        }
        private void SetControlsReadOnly(bool state)
        {
            txtBuildingCode.Properties.ReadOnly = true;
			txtBuildingNumber.Properties.ReadOnly = state;
            txtBuildingRevision.Properties.ReadOnly = true;
            ldtBuildingStatus.Properties.ReadOnly = true;
			txtBuildingDetails.Properties.ReadOnly = state;
			txtSiteInfo.Properties.ReadOnly = state;
			txtQuantity.Properties.ReadOnly = state;			
			txtEstimatedWeight.Properties.ReadOnly = state;			
			ckbIsOutSourced.Properties.ReadOnly = state;          
			ldtJob.Properties.ReadOnly = true;
			txtCreatedBy.Properties.ReadOnly = true;
			txtUpdatedBy.Properties.ReadOnly = true;
			dtpCreatedDate.Properties.ReadOnly = true;
			dtpUpdatedDate.Properties.ReadOnly = true;
			ckbIsActive.Properties.ReadOnly = true;
			txtProcessingStatus.Properties.ReadOnly = true;
			txtRevisionStatus.Properties.ReadOnly = true;
            ldtIdenticalTo.Properties.ReadOnly = state;	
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
        private BUILDING GetCurrentBuilding()
        {
            BUILDING rec = new BUILDING();
            rec.ID = InMemId;
            rec.JOBCODE = InMemJobCode;
            rec.JOBREV = InMemJobRev;

            if (!string.IsNullOrEmpty(txtBuildingNumber.Text))
                rec.BUILDINGNUMBER = int.Parse(txtBuildingNumber.Text);
           
            rec.BUILDINGCODE = txtBuildingCode.Text;
            rec.BUILDINGDETAILS = txtBuildingDetails.Text;
            rec.SITEINFO = txtSiteInfo.Text;
            if (!(string.IsNullOrEmpty(txtQuantity.Text)))
                rec.QUANTITY = int.Parse(txtQuantity.Text);
            if (!(string.IsNullOrEmpty(txtBuildingRevision.Text)))
                rec.BUILDINGREVISION = int.Parse(txtBuildingRevision.Text);
            if (!(string.IsNullOrEmpty(txtEstimatedWeight.Text)))
                rec.ESTIMATEDWEIGHT = decimal.Parse(txtEstimatedWeight.Text);
            if (ldtBuildingStatus.EditValue != null)
                rec.BUILDINGSTATUS = int.Parse(ldtBuildingStatus.EditValue.ToString());
            else
                rec.BUILDINGSTATUS = null;
            if (ldtIdenticalTo.EditValue != null)
                rec.IDENTICALTOBDGID = int.Parse(ldtIdenticalTo.EditValue.ToString());
            else
                rec.IDENTICALTOBDGID = null;
            rec.ISOUTSOURCED = ckbIsOutSourced.Checked;
            if (ldtJob.EditValue != null)
                rec.JOBCODE = ldtJob.EditValue.ToString();
            else
                rec.JOBCODE = null;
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
            rec.ISACTIVE = ckbIsActive.Checked;
            rec.PROCESSINGSTATUS = txtProcessingStatus.Text;
            rec.REVISIONSTATUS = txtRevisionStatus.Text;           
            return rec;
        }
     
        private void DisplayBuilding(BUILDING rec)
        {
            rec.ID = InMemId;
            rec.JOBCODE = InMemJobCode;
            rec.JOBREV = InMemJobRev;
       
            if (rec.BUILDINGNUMBER!=null)
                txtBuildingNumber.Text = string.Format("{0:D2}", rec.BUILDINGNUMBER);
            else
                txtBuildingNumber.Text = "";
			txtBuildingDetails.Text = rec.BUILDINGDETAILS;
			txtSiteInfo.Text = rec.SITEINFO;
			if(rec.QUANTITY != null)
				txtQuantity.Text = rec.QUANTITY.ToString();
			if(rec.BUILDINGREVISION != null)
				txtBuildingRevision.Text = rec.BUILDINGREVISION.ToString();
			if(rec.ESTIMATEDWEIGHT != null)
				txtEstimatedWeight.Text = rec.ESTIMATEDWEIGHT.ToString();
			if(rec.BUILDINGSTATUS != null)
				ldtBuildingStatus.EditValue = rec.BUILDINGSTATUS;

            if (rec.IDENTICALTOBDGID != null)
            {
                ldtIdenticalTo.EditValue = rec.IDENTICALTOBDGID;
            }
            else
                ldtIdenticalTo.EditValue = null;

            ckbIsOutSourced.Checked = rec.ISOUTSOURCED == true ? true : false;
            if (rec.JOBCODE != null)
                ldtJob.EditValue = rec.JOBCODE;
            else
                ldtJob.EditValue = null;
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
			txtProcessingStatus.Text = rec.PROCESSINGSTATUS;
			txtRevisionStatus.Text = rec.REVISIONSTATUS;

            txtBuildingNumber_TextChanged(this, null);
			
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.BUILDING_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            BUILDING rec = e.SelectedObject as BUILDING;
            DisplayBuilding(rec);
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

                if (InMemJobCode != null)
                {
                   // var job = JOB_BLL.MyBLL.DAL.SelectBy_PK(InMemoryJobCode);
                    BUILDING bdg = new BUILDING();                  
                    bdg.BUILDINGNUMBER = int.Parse(BUILDING_BLL.MyBLL.DAL.GetNextBuildingNumber(InMemJobCode));                  
                    bdg.BUILDINGREVISION = 0;                   
                    bdg.BUILDINGSTATUS = (int)ActionStatuses.JIE;
                    bdg.QUANTITY = 1;
                    bdg.ESTIMATEDWEIGHT = 0;                
                    bdg.CREATEDDATE = DateTime.Now;
                    bdg.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    bdg.UPDATEDDATE = null;
                    bdg.UPDATEDBY = null;
                    bdg.ISACTIVE = true;
                    bdg.PROCESSINGSTATUS = "ENTERED";
                    bdg.REVISIONSTATUS = "UNREVISED";
                    bdg.JOBCODE = InMemJobCode;
                    bdg.JOBREV = InMemJobRev;
                    bdg.ISACTIVE = true;
                    DisplayBuilding(bdg);

                   
                }

            }
            else
            {
                if (InputsValidated())
                {
                    BUILDING rec = GetCurrentBuilding();
                    rec.CurrentState = RECORDSTATE.Record_Added;
                    BUILDING_BLL.MyBLL.SaveBuildingInfo(rec);
                    rec = BUILDING_BLL.MyBLL.DAL.SelectBy_PK(rec.ID);
                    DisplayBuilding(rec);
                    this.SetControlsReadOnly(true);
                    this.SetButtonsActiviation(btnAdd.Name, false);
                    this.btnAdd.Caption = "Add New";
                    this.btnAdd.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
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
                txtBuildingNumber.Properties.ReadOnly = true;
            }
            else
            {
                 BUILDING rec = GetCurrentBuilding();
                if (rec.ID != null)
                {   
                    if(rec.ID == rec.IDENTICALTOBDGID)
                    {
                        CommonTasks.ShowPopup("Building Cant be Identical to Itself");
                        return;
                    }
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    BUILDING_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", " ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                BUILDING rec = GetCurrentBuilding();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    BUILDING_BLL.MyBLL.Save(rec);                   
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
            this.Close();
            //if (btnUpdate.Caption == "Apply Changes" || btnDelete.Caption == "Confirm Delete")
            //{
            //    if (InMemoryId!=null)
            //        DisplayBuilding(BUILDING_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
            //}
            //else
            //    this.ClearControls();
            //this.SetControlsReadOnly(true);
            //this.SetButtonsActiviation(btnCancel.Name, false);
        }
        
        private void btnQuit_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        private void txtBuildingNumber_TextChanged(object sender, EventArgs e)
        {
            txtBuildingCode.Text = ldtJob.EditValue + "-" + string.Format("{0:D2}", txtBuildingNumber.Text);
        }


        private bool IsBuildingNumberValid()
        {
            bool isValid = true;
            if (txtBuildingNumber.Text.Contains("_") || string.IsNullOrEmpty(txtBuildingNumber.Text))// || txtBuildingNumber.Text.Length < 2) 
            {
                txtBuildingNumber.ErrorText = "Building Number Should be 2 digit!";
                txtBuildingNumber.Focus();
                isValid = false;
            }
            if (isValid)
                txtBuildingNumber.ErrorText = null;
            return isValid;

        }
        private bool IsBuildingCodeValid()
        {
            bool isValid = true;
            bool IsBuildingExists = BUILDING_BLL.MyBLL.DAL.IsBuildingExists(txtBuildingCode.Text);
            if (IsBuildingExists)
            {
                txtBuildingNumber.ErrorText = "Building Already Exists!";
                txtBuildingNumber.Focus();
                isValid = false;
            }
            else
                txtBuildingNumber.ErrorText = null;

            if (isValid)
                txtBuildingNumber.ErrorText = null;
            return isValid;
        }

        private bool InputsValidated()
        {
            bool isValid = true;
            isValid = IsBuildingNumberValid();
            if(isValid)
                isValid = IsBuildingCodeValid();

            return isValid;
        }

        private void txtBuildingNumber_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(!(txtBuildingNumber.Properties.ReadOnly))
                InputsValidated();
        }
      
    }
}





