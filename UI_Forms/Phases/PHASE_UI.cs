/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using AJM.Properties;
using AJM.Entities;
using AJM.UtilityClasses;
using AJM.BusinessLogicLayer;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using AJM.Utils;
using GenericUtils;
using GenericUtils.SearchControls;
using GenericUtils.CustomEventsAndDeligates;

namespace AJM.UI_Forms
{
    public partial class PHASE_UI : XtraForm
    {
        int?  InMemoryId;
        string InMemoryBuildingCode;
        bool InMemoryIsUpdateMode = false;
        public PHASE_UI(string BuildingCode)
        {
            if (string.IsNullOrEmpty(BuildingCode))
            {
                return;
            }
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
            InMemoryBuildingCode = BuildingCode;
            btnAdd_Click(null, null);
        }

        public PHASE_UI(PHASE phase)
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
            InMemoryId = phase.ID;
            InMemoryBuildingCode = phase.BUILDINGCODE;
            DisplayPhase(phase);
        }
        public PHASE_UI(PHASE phase , bool IsUpdateMode)
        {
            InMemoryIsUpdateMode = IsUpdateMode;
            if (InMemoryIsUpdateMode)
            {
                InitializeComponent();
                InitControls();
                this.SetControlsReadOnly(true);
                InMemoryId = phase.ID;
                InMemoryBuildingCode = phase.BUILDINGCODE;
                DisplayPhase(phase);
                btnUpdate_Click(null, null);
            }
            else
                return;
        }
        #region "UserInterface Interactions"
        
        private void InitControls()
        {            
			CommonTasks.GetLookupEdit(ldtBuilding,BUILDING_BLL.MyBLL.DAL.Select_All(),"BUILDINGCODE","ID");
            CommonTasks.GetLookupEdit(ldtPhaseTypeId, PHASETYPE_BLL.MyBLL.DAL.Select_All(), "PHASERANGE", "ID");
            CommonTasks.GetLookupEdit(ldtMfgUnit, MFGUNIT_BLL.MyBLL.DAL.Select_All(), "MFGUNITCODE", "ID");
            CommonTasks.GetLookupEdit(ldtPhaseStatus, STATUSCONFIG_BLL.MyBLL.Select_AllActivePhaseStatuses(), "STATUSCODE", "ID");
            CommonTasks.GetLookupEdit(ldtFinanceStatus, STATUSCONFIG_BLL.MyBLL.Select_AllActivePhaseStatuses(Departments.FIN.ToString()), "STATUSCODE", "ID");

            CommonTasks.GetLookupEdit(ldtCurrency, CURRENCY_BLL.MyBLL.DAL.Select_All(), "CODE", "CODE");
            CommonTasks.GetLookupEdit(ldtSubContractor, PARTY_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");   

			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			
			txtPhaseNumber.Text = "";
			ldtPhaseTypeId.EditValue = null;
			txtPhaseCode.Text = "";
			txtPhaseDetails.Text = "";
			txtPhaseRevision.Text = "";
            ldtPhaseStatus.EditValue = null;
            ldtFinanceStatus.EditValue = null;            
			txtEstimatedWeight.Text = "";
			ckbIsOutSourced.Checked = false;
			ldtBuilding.EditValue = null;
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;

            ldtSubContractor.EditValue = null;
            ldtCurrency.EditValue = null;
            txtSubcValue.Text="";
            txtRate.Text = "";

			txtProcessingStatus.Text = "";
			txtRevisionStatus.Text = "";
            txtPhaseDesc.Text = "";
            txtInitialEstWeight.Text = "";
            ldtMfgUnit.EditValue = null;

			
        }
        private void SetControlsReadOnly(bool state)
        {
			
			txtPhaseNumber.Properties.ReadOnly = true;			
			txtPhaseCode.Properties.ReadOnly = true;
            txtPhaseRevision.Properties.ReadOnly = true;		
			ldtPhaseStatus.Properties.ReadOnly = true;
			ckbIsOutSourced.Properties.ReadOnly = true;
            ldtBuilding.Properties.ReadOnly = true; 
            txtEstimatedWeight.Properties.ReadOnly = state;
            txtPhaseDetails.Properties.ReadOnly = state;
            ldtPhaseTypeId.Properties.ReadOnly = state;
            txtPhaseDesc.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;
			ldtFinanceStatus.Properties.ReadOnly = true;
			txtProcessingStatus.Properties.ReadOnly = state;
			txtRevisionStatus.Properties.ReadOnly = state;
            lcSecInfo.Enabled = false;
            ldtMfgUnit.Properties.ReadOnly = state;
            ldtSubContractor.Properties.ReadOnly = state;
            ldtCurrency.Properties.ReadOnly = state;
            txtSubcValue.Properties.ReadOnly = state;
            txtRate.Properties.ReadOnly = state;
            txtInitialEstWeight.Properties.ReadOnly = state;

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
        private PHASE GetCurrentPhase()
        {
            PHASE rec = new PHASE();
            rec.ID = InMemoryId;
            rec.BUILDINGCODE = InMemoryBuildingCode;

			if (!(string.IsNullOrEmpty(txtPhaseNumber.Text)))
				rec.PHASENUMBER = int.Parse(txtPhaseNumber.Text);
            if (ldtPhaseTypeId.EditValue != null)
                rec.PHASETYPEID = int.Parse(ldtPhaseTypeId.EditValue.ToString());
            else
                rec.PHASETYPEID = null;

            if (ldtMfgUnit.EditValue != null)
                rec.MFGUNITID = int.Parse(ldtMfgUnit.EditValue.ToString());
            else
                rec.MFGUNITID = null;

			rec.PHASECODE = txtPhaseCode.Text;
			rec.PHASEDETAILS = txtPhaseDetails.Text;
			if (!(string.IsNullOrEmpty(txtPhaseRevision.Text)))
				rec.PHASEREVISION = int.Parse(txtPhaseRevision.Text);

            if (ldtPhaseStatus.EditValue != null)
                rec.PHASESTATUS = int.Parse(ldtPhaseStatus.EditValue.ToString());
            else
                rec.PHASESTATUS = null;

            if (!(string.IsNullOrEmpty(txtEstimatedWeight.Text)))
                rec.ESTIMATEDWEIGHT = decimal.Parse(txtEstimatedWeight.Text);

            if (ldtFinanceStatus.EditValue != null)
                rec.FINANCESTATUS = int.Parse(ldtFinanceStatus.EditValue.ToString());
            else
                rec.FINANCESTATUS = null;

	//		rec.ISOUTSOURCED = ckbIsOutSourced.Checked;
            //if (ldtBuildingId.EditValue != null)
            //    rec.BUILDINGID = int.Parse(ldtBuildingId.EditValue.ToString());
            //else
            //    rec.BUILDINGID = null;

            if (ldtSubContractor.EditValue != null)
                rec.SUBCONTRACTORID = int.Parse(ldtSubContractor.EditValue.ToString());
            else
                rec.SUBCONTRACTORID = null;

            if (ldtCurrency.EditValue != null)
                rec.SUBCONTCURRENCY = ldtCurrency.EditValue.ToString();
            else
                rec.SUBCONTCURRENCY = null;

            if (!string.IsNullOrEmpty(txtSubcValue.Text))
                rec.SUBCONTRACTVALUE = decimal.Parse(txtSubcValue.Text);
            else
                rec.SUBCONTRACTVALUE = null;

            if (!string.IsNullOrEmpty(txtRate.Text))
                rec.SUBCONTCURRENCYRATE = decimal.Parse(txtRate.Text);
            else
                rec.SUBCONTCURRENCYRATE = null;

            rec.ISOUTSOURCED = ckbIsOutSourced.Checked;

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

            rec.PHASEDESCRIPTION = txtPhaseDesc.Text;

            if (!(string.IsNullOrEmpty(txtInitialEstWeight.Text)))
                rec.INITIALESTWEIGHT = decimal.Parse(txtInitialEstWeight.Text);


            return rec;
        }

        private void DisplayPhase(PHASE rec)
        {
            if (rec.ID != null)
                InMemoryId = rec.ID;
            if (!(string.IsNullOrEmpty(rec.BUILDINGCODE)))
            {
                InMemoryBuildingCode = rec.BUILDINGCODE;
                ldtBuilding.EditValue = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(rec.BUILDINGCODE).ID;
            }
            else
            {
                InMemoryBuildingCode = "";
                ldtBuilding.EditValue = null;
            }

            if (rec.PHASENUMBER != null)
                txtPhaseNumber.Text = string.Format("{0:D3}", rec.PHASENUMBER);

            if (rec.PHASETYPEID != null)
                ldtPhaseTypeId.EditValue = rec.PHASETYPEID;
            else
                ldtPhaseTypeId.EditValue = null;
            txtPhaseCode.Text = rec.PHASECODE;
            txtPhaseDetails.Text = rec.PHASEDETAILS;
            if (rec.PHASEREVISION != null)
                txtPhaseRevision.Text = rec.PHASEREVISION.ToString();           

            if (rec.PHASESTATUS != null)
                ldtPhaseStatus.EditValue = rec.PHASESTATUS;
            else
                ldtPhaseStatus.EditValue = null;

            if (rec.ESTIMATEDWEIGHT != null)
                txtEstimatedWeight.Text = rec.ESTIMATEDWEIGHT.ToString();

            if (rec.FINANCESTATUS != null)
                ldtFinanceStatus.EditValue = rec.FINANCESTATUS;
            else
                ldtFinanceStatus.EditValue = null;

          
         //   ckbIsOutSourced.Checked = rec.ISOUTSOURCED;
            //if (rec.BUILDINGID != null)
            //    ldtBuildingId.EditValue = rec.BUILDINGID;
            //else
            //    ldtBuildingId.EditValue = null;

            if (rec.SUBCONTRACTORID != null)
                ldtSubContractor.EditValue = rec.SUBCONTRACTORID;
            else
                ldtSubContractor.EditValue = null;


            if (rec.SUBCONTCURRENCY != null)
                ldtCurrency.EditValue = rec.SUBCONTCURRENCY;
            else
                ldtCurrency.EditValue = null;

            if (rec.SUBCONTRACTVALUE != null)
                txtSubcValue.Text = rec.SUBCONTRACTVALUE.ToString();
            else
                txtSubcValue.Text = "";

            if (rec.SUBCONTCURRENCYRATE != null)
                txtRate.Text = rec.SUBCONTCURRENCYRATE.ToString();
            else
                txtRate.Text = "";

            ckbIsOutSourced.Checked = rec.ISOUTSOURCED == true ? true : false;

            txtCreatedBy.Text = rec.CREATEDBY;
            txtUpdatedBy.Text = rec.UPDATEDBY;
            dtpCreatedDate.EditValue = rec.CREATEDDATE;
            dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
            ckbIsActive.Checked = rec.ISACTIVE==true?true:false;            
            txtProcessingStatus.Text = rec.PROCESSINGSTATUS;
            txtRevisionStatus.Text = rec.REVISIONSTATUS;
            txtPhaseDesc.Text = rec.PHASEDESCRIPTION;

            if (rec.INITIALESTWEIGHT != null)
                txtInitialEstWeight.Text = rec.INITIALESTWEIGHT.ToString();
            else
                txtInitialEstWeight.Text = "";

            if (rec.MFGUNITID != null)
                ldtMfgUnit.EditValue = rec.MFGUNITID;
            else
               ldtMfgUnit.EditValue = null;

        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.PHASE_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PHASE rec = e.SelectedObject as PHASE;
            DisplayPhase(rec);
            SetControlsReadOnly(true);           
        }

        #endregion 
        
        private bool IsPhaseNumberValid()
        {
            bool isValid = true;
            if (txtPhaseNumber.Text.Contains("_") || txtPhaseNumber.Text.Length < 3)
            {
                txtPhaseNumber.ErrorText = "Phase Number Should be 3 digit!";
                txtPhaseNumber.Focus();
                isValid = false;
            }          
            if (isValid)
                txtPhaseNumber.ErrorText = null;
            return isValid;

        }
        private bool IsPhaseCodeValid()
        {
            bool isValid = true;
            bool isPhaseExists = PHASE_BLL.MyBLL.DAL.IsPhaseExists(txtPhaseCode.Text);
            if (isPhaseExists)
            {
                txtPhaseNumber.ErrorText = "Phase Already Exists!";
                txtPhaseNumber.Focus();
                isValid = false;
            }           
            if (isValid)
                txtPhaseCode.ErrorText = null;
            return isValid;
        }
        
        private bool InputsValidated()
        {
            bool isValid = true;
            isValid = IsPhaseNumberValid();
            if(isValid)
             isValid = IsPhaseCodeValid();  
                     
            return isValid;
        }
        private void btnAdd_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            
            if (btnAdd.Caption == "Add New")
            {
                this.ClearControls();
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnAdd.Name,true);
                this.btnAdd.Caption = "Save Item";

                if (!string.IsNullOrEmpty(InMemoryBuildingCode ))
                {
                    PHASE phase = new PHASE();
                    phase.BUILDINGCODE = InMemoryBuildingCode;
                    phase.PHASEREVISION = 0;
                    phase.ESTIMATEDWEIGHT = 0;
                    phase.INITIALESTWEIGHT = 0;
                    phase.PROCESSINGSTATUS = "ENTERED";
                    phase.REVISIONSTATUS = "UNREVISED";
                    phase.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    phase.CREATEDDATE = DateTime.Now;
                    phase.UPDATEDBY = null;
                    phase.UPDATEDDATE = null;
                    phase.FINANCESTATUS = 18;// Not cleared.
                    phase.PHASESTATUS = (int)ActionStatuses.JIE; // JIE.    
                    phase.ISACTIVE = true;
                    phase.MFGUNITID = 1; // its UAE Default one.
                    DisplayPhase(phase);
                }
                else
                    return;
            }
            else
            {
                if (InputsValidated())
                {
                    PHASE rec = GetCurrentPhase();
                    rec.CurrentState = RECORDSTATE.Record_Added;
                    if (rec.SUBCONTRACTORID != null)
                        rec.ISOUTSOURCED = true;
                    rec = PHASE_BLL.MyBLL.SaveNewPhase(rec);
                    DisplayPhase(rec);
                    this.SetControlsReadOnly(true);
                    this.SetButtonsActiviation(btnAdd.Name, false);
                    this.btnAdd.Caption = "Add New";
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
                ldtPhaseTypeId.Properties.ReadOnly = true;
                txtPhaseNumber.Properties.ReadOnly = true;
                
            }
            else
            {
                 PHASE rec = GetCurrentPhase();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    if (rec.SUBCONTRACTORID != null)
                        rec.ISOUTSOURCED = true;
                    PHASE_BLL.MyBLL.Save(rec);
                    rec = PHASE_BLL.MyBLL.DAL.SelectBy_PK(rec.ID);
                    DisplayPhase(rec);
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                    if(InMemoryIsUpdateMode)
                    {
                        this.Close();
                    }
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ",  "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                PHASE rec = GetCurrentPhase();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PHASE_BLL.MyBLL.DAL.DeletePhase(rec.PHASECODE,rec.PHASEREVISION);                   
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
                if (InMemoryId!=null)
                    DisplayPhase(PHASE_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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
        private void ldtSubContractor_EditValueChanged(object sender, EventArgs e)
        {
            ldtCurrency.EditValue = "AED";
            txtRate.Text = "1";
        }
        private void ldtPhaseTypeId_EditValueChanged(object sender, EventArgs e)
        {
            if(btnAdd.Caption == "Add New" && btnUpdate.Caption == "Update")
            {
                return;
            }
            if (ldtPhaseTypeId.EditValue != null )
            {
                txtPhaseNumber.ReadOnly = false;
                string NextPhaseNumber = PHASE_BLL.MyBLL.DAL.GetNextPhaseNumber(InMemoryBuildingCode, int.Parse(ldtPhaseTypeId.EditValue.ToString()));
                txtPhaseNumber.Text = NextPhaseNumber;
                txtPhaseCode.Text = ldtBuilding.Text + "-"+txtPhaseNumber.Text;
                var selectedPhaseType = ldtPhaseTypeId.GetSelectedDataRow() as PHASETYPE;
                if (selectedPhaseType != null)
                {
                   // if(string.IsNullOrEmpty(txtPhaseDesc.Text))
                     txtPhaseDesc.Text = selectedPhaseType.PHASEDESC;
                }
            }
        }      
        private void txtPhaseNumber_TextChanged(object sender, EventArgs e)
        {
            txtPhaseCode.Text = ldtBuilding.Text + "-" + txtPhaseNumber.Text;
        }

        private void txtPhaseNumber_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!(txtPhaseNumber.Properties.ReadOnly))
              InputsValidated();
        }

       
    }
}





