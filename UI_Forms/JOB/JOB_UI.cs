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
using System.Collections.Generic;
using System.Drawing;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using AJM.Utils;
using AJM.UI_Forms.CustomForms;
using AJM.Entities.Queries;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraEditors.DXErrorProvider;
using GenericUtils;
using GenericUtils.SearchControls;
using GenericUtils.CustomEventsAndDeligates;

namespace AJM.UI_Forms
{
    public partial class JOB_UI : XtraForm
    {
        private int? InMemoryId = null;
        private int? InMemoryJobNumber = null;
        //  private string InMemoryAreaPrefix = null;

        private bool InMemoryReserveFlag = false;
        private JOBNORESERVATION InMemoryReservedJob = null;

        bool AdditionInProgFlag = false;

        private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider dxErrorProvider1;

        public JOB_UI()
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
        }

        #region "UserInterface Interactions"

        private void InitControls()
        {
            dxErrorProvider1 = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider();
            CommonTasks.GetLookupEdit(ldtProjectEngineer, EMPLOOKUP_BLL.MyBLL.GetPMDEngineers(), "EMPNAME", "ID");
            CommonTasks.GetLookupEdit(ldtSalesEngineer, EMPLOOKUP_BLL.MyBLL.GetSalesEngineers(), "EMPNAME", "ID");

            CommonTasks.GetLookupEdit(ldtSalesOffice, OFFICELOOKUP_BLL.MyBLL.GetSalesOffices(), "OFFICENAME", "ID");
            CommonTasks.GetLookupEdit(ldtRegionalOffice, OFFICELOOKUP_BLL.MyBLL.GetRegionalOffices(), "OFFICENAME", "ID");


            CommonTasks.GetLookupEdit(ldtHOQCode, INQUIRY_BLL.MyBLL.DAL.Select_All(), "HOQCODE", "ID");
            CommonTasks.GetLookupEdit(ldtProjCurrency, CURRENCY_BLL.MyBLL.DAL.Select_All(), "CODE", "CODE");

            CommonTasks.GetLookupEdit(ldtFREIGHTMODE, FREIGHTMODE_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
            CommonTasks.GetLookupEdit(ldtCustomer, PARTY_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");

            //txtContApprDdlnWeeks.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            //txtContApprDdlnWeeks.Properties.Mask.EditMask = @"\d-\d";
            //txtContApprDdlnWeeks.Properties.Mask.UseMaskAsDisplayFormat = true;
            txtContApprDdlnWeeks.Validating += txtContApprDdlnWeeks_Validating;


            //txtDeliveryWeeks.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            //txtDeliveryWeeks.Properties.Mask.EditMask = @"\d-\d";
            //txtDeliveryWeeks.Properties.Mask.UseMaskAsDisplayFormat = true;
            txtDeliveryWeeks.Validating += txtDeliveryWeeks_Validating;



            gcPhaseStatus.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.Select_AllActivePhaseStatuses(), "STATUSCODE", "ID");

            dtpJobEnteredDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpJobEnteredDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpContractLapseDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpContractLapseDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpPOSignedDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpPOSignedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpContApprDdlnDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpContApprDdlnDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpFabricationDdlnDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpFabricationDdlnDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpEngDeadLineDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpEngDeadLineDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpFabCompDdlnDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpFabCompDdlnDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpLDSAsPerPC.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpLDSAsPerPC.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpSBOSheetETADt.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpSBOSheetETADt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpSBOSheetPRRaisedDt.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpSBOSheetPRRaisedDt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpTriggerDate.Properties.DisplayFormat.FormatString = Resources.LatestDateFormat;
            dtpTriggerDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpBRFDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
            dtpBRFDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            dtpBRFDate.EditValue = DateTime.Now;
            txtBRFRev.Text = "";
        }


        private void ClearControls()
        {
            InMemoryId = null;
            InMemoryJobNumber = null;
            InMemoryReserveFlag = false;
            InMemoryReservedJob = null;

            txtAreaCode.Text = "";
            ldtFREIGHTMODE.EditValue = null;
            ldtCustomer.EditValue = null;
            cmbJobOrderType.Text = "";
            ldtHOQCode.Text = "";
            txtHOQRev.Text = "";
            ldtProjCurrency.EditValue = null;
            cmbProjectType.Text = "";

            ldtSalesEngineer.EditValue = null;
            ldtSalesOffice.EditValue = null;
            ldtRegionalOffice.EditValue = null;

            txtHOQRev.Text = "";
            txtJobPrefix.Text = "";
            txtJobCode.Text = "";
            txtJobRevision.Text = "";
            dtpJobEnteredDate.EditValue = DateTime.Now;
            txtProjectName.Text = "";
            ldtProjectEngineer.EditValue = null;
            txtRemarks.Text = "";

            // ckbIsPayerDifferent.Checked = false;
            txtAlternatePayerName.Text = "";
            ckbIsDeclarationReceived.Checked = false;
            txtPayerNotes.Text = "";

            txtProjectValue.Text = "";
            txtProjectFunctionalValue.Text = "";
            ckbPanaltyApplicable.Checked = false;
            txtPanaltyNotes.Text = "";
            ckbInspectionRequired.Checked = false;
            txtInspectionNotes.Text = "";
            ckbSpecialPaintReqd.Checked = false;
            txtSpecialPaintNotes.Text = "";
            txtSteelColor.Text = "";
            txtSheetColor.Text = "";
            //dtpRevisionDate.EditValue = DateTime.Now;
            txtDeliveryWeeks.Text = "";
            dtpContractLapseDate.EditValue = null;
            //txtProcessingStatus.Text = "";
            //txtRevisionStatus.Text = "";
            txtCreatedBy.Text = "";
            txtUpdatedBy.Text = "";
            dtpCreatedDate.EditValue = DateTime.Now;
            dtpUpdatedDate.EditValue = null;
            dtpCycleStartDate.EditValue = null;
            dtpCycleEndDate.EditValue = null;
            ckbIsActive.Checked = false;
            txtSumOfPymntReceived.Text = "";
            rdgAutoManual.EditValue = "Auto";
            txtManualJobNumber.Text = "";
            dtpContApprDdlnDate.EditValue = null;
            dtpPOSignedDate.EditValue = null;
            txtContApprDdlnWeeks.Text = "";
            dtpFabricationDdlnDate.EditValue = null;
            txtInquiryType.Text = "";

            txtContSignToFIC.Text = "";
            txtContSignToOFA.Text = "";
            txtContSignToSIC.Text = "";
            txtDICtoFIC.Text = "";
            txtDIPtoDIC.Text = "";
            dtpEngDeadLineDate.EditValue = null;
            dtpFabCompDdlnDate.EditValue = null;
            dtpLDSAsPerPC.EditValue = null;
            txtPaymentRcvdPercntage.Text = "";
            dtpSBOSheetETADt.EditValue = null;
            dtpSBOSheetPRRaisedDt.EditValue = null;
            dtpTriggerDate.EditValue = null;
            dtpBRFDate.EditValue = DateTime.Now;
            txtBRFRev.Text = "";

            Populate_CustomerInfo(null);
            Display_InquiryInfo(null);
        }
        private void SetControlsReadOnly(bool state)
        {
            txtJobPrefix.Properties.ReadOnly = state;
            ckbIsDeclarationReceived.Properties.ReadOnly = state;
            txtProjectValue.Properties.ReadOnly = state;
            txtProjCurrencyRate.Properties.ReadOnly = state;
            txtSumOfPymntReceived.Properties.ReadOnly = state;
            txtAreaCode.Properties.ReadOnly = state;

            txtJobPrefix.Properties.ReadOnly = state;
            txtJobCode.Properties.ReadOnly = true;
            txtJobRevision.Properties.ReadOnly = true;
            dtpJobEnteredDate.Properties.ReadOnly = state;
            txtProjectName.Properties.ReadOnly = state;
            cmbProjectType.Properties.ReadOnly = state;
            ldtProjectEngineer.Properties.ReadOnly = state;
            txtRemarks.Properties.ReadOnly = state;
            ldtFREIGHTMODE.Properties.ReadOnly = state;
            cmbJobOrderType.Properties.ReadOnly = state;
            ldtHOQCode.Properties.ReadOnly = state;
            ldtCustomer.Properties.ReadOnly = state;
            ldtCustomer.Enabled = !state;

            txtCustTRNNo.Properties.ReadOnly = true;
            txtCustContactNo.Properties.ReadOnly = true;
            txtProjectFunctionalValue.ReadOnly = true;
            ldtSalesEngineer.Properties.ReadOnly = true;
            txtEstimationNotes.Properties.ReadOnly = true;
            ldtSalesOffice.Properties.ReadOnly = true;
            ldtRegionalOffice.Properties.ReadOnly = true;
            txtHOQRev.Properties.ReadOnly = true;

            txtAlternatePayerName.Properties.ReadOnly = state;
            ckbIsDeclarationReceived.Properties.ReadOnly = state;
            txtPayerNotes.Properties.ReadOnly = state;

            ldtProjCurrency.Properties.ReadOnly = state;
            txtProjCurrencyRate.Properties.ReadOnly = state;
            txtProjectValue.Properties.ReadOnly = state;
            txtProjectFunctionalValue.Properties.ReadOnly = state;
            ckbPanaltyApplicable.Properties.ReadOnly = state;
            txtPanaltyNotes.Properties.ReadOnly = state;
            ckbInspectionRequired.Properties.ReadOnly = state;
            txtInspectionNotes.Properties.ReadOnly = state;
            ckbSpecialPaintReqd.Properties.ReadOnly = state;
            txtSpecialPaintNotes.Properties.ReadOnly = state;
            txtSteelColor.Properties.ReadOnly = state;
            txtSheetColor.Properties.ReadOnly = state;
            //dtpRevisionDate.Properties.ReadOnly = state;

            dtpContractLapseDate.Properties.ReadOnly = state;
            //txtProcessingStatus.Properties.ReadOnly = state;
            //txtRevisionStatus.Properties.ReadOnly = state;
            txtCreatedBy.Properties.ReadOnly = true;
            txtUpdatedBy.Properties.ReadOnly = true;
            dtpCreatedDate.Properties.ReadOnly = true;
            dtpUpdatedDate.Properties.ReadOnly = true;
            ckbIsActive.Properties.ReadOnly = true;

            dtpCycleStartDate.Properties.ReadOnly = state;
            dtpCycleEndDate.Properties.ReadOnly = state;

            dtpPOSignedDate.Properties.ReadOnly = state;
            dtpContApprDdlnDate.ReadOnly = true;
            dtpFabricationDdlnDate.ReadOnly = true;

            txtContApprDdlnWeeks.ReadOnly = state;
            txtDeliveryWeeks.ReadOnly = state;

            dtpEngDeadLineDate.Properties.ReadOnly = state;

            rdgAutoManual.Properties.ReadOnly = state;
            txtManualJobNumber.Properties.ReadOnly = state;
            txtInquiryType.Properties.ReadOnly = true;

            txtContSignToFIC.Properties.ReadOnly = state;
            txtContSignToOFA.Properties.ReadOnly = state;
            txtContSignToSIC.Properties.ReadOnly = state;
            txtDICtoFIC.Properties.ReadOnly = state;
            txtDIPtoDIC.Properties.ReadOnly = state;

            dtpFabCompDdlnDate.Properties.ReadOnly = state;
            dtpLDSAsPerPC.Properties.ReadOnly = state;
            txtPaymentRcvdPercntage.Properties.ReadOnly = state;
            dtpSBOSheetETADt.Properties.ReadOnly = state;
            dtpSBOSheetPRRaisedDt.Properties.ReadOnly = state;
            dtpTriggerDate.Properties.ReadOnly = state;
            dtpBRFDate.Properties.ReadOnly = state;
            txtBRFRev.Properties.ReadOnly = state;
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

        private JOB GetCurrentJob()
        {
            JOB rec = new JOB();
            rec.ID = InMemoryId;
            rec.AREAPREFIX = txtAreaCode.Text;
            rec.JOBPREFIX = txtJobPrefix.Text;
            rec.JOBCODE = txtJobCode.Text;


            if (rdgAutoManual.EditValue.ToString() == "Manual")
            {
                rec.ISJOBCODEMANUAL = true;
                rec.JOBNUMBER = int.Parse(txtManualJobNumber.Text);
            }
            else
            {
                rec.ISJOBCODEMANUAL = false;
                rec.JOBNUMBER = int.Parse(rec.JOBCODE.Substring(4));
            }

            rec.JOBENTEREDDATE = dtpJobEnteredDate.DateTime;

            if (ldtProjectEngineer.EditValue != null)
                rec.PMDENGINEERID = int.Parse(ldtProjectEngineer.EditValue.ToString());
            else
                rec.PMDENGINEERID = null;
            rec.REMARKS = txtRemarks.Text;

            if (!(string.IsNullOrEmpty(txtJobRevision.Text)))
                rec.JOBREVISION = int.Parse(txtJobRevision.Text);

            rec.PROJECTNAME = txtProjectName.Text;
            rec.PROJECTTYPE = cmbProjectType.Text;
            if (ldtFREIGHTMODE.EditValue != null)
                rec.FREIGHTMODEID = int.Parse(ldtFREIGHTMODE.EditValue.ToString());
            else
                rec.FREIGHTMODEID = null;
            rec.JOBORDERTYPE = cmbJobOrderType.Text;

            if (ldtHOQCode.EditValue != null)
                rec.HOQID = int.Parse(ldtHOQCode.EditValue.ToString());
            else
                rec.HOQID = null;

            if (ldtCustomer.EditValue != null)
                rec.CUSTOMERID = int.Parse(ldtCustomer.EditValue.ToString());
            else
                rec.CUSTOMERID = null;

            rec.ALTERNATEPAYERNAME = txtAlternatePayerName.Text;
            rec.PAYMENTNOTES = txtPayerNotes.Text;
            rec.ISDECLARATIONRECEIVED = ckbIsDeclarationReceived.Checked;


            rec.PROJCURRENCYRATE = decimal.Parse(txtProjCurrencyRate.Text);
            if (!string.IsNullOrEmpty(txtProjectValue.Text))
                rec.PROJECTVALUE = decimal.Parse(txtProjectValue.Text);
            else
                rec.PROJECTVALUE = null;

            rec.PROJCURRENCYCODE = ldtProjCurrency.EditValue.ToString();
            rec.PROJECTFUNCTIONALVALUE = (rec.PROJECTVALUE * rec.PROJCURRENCYRATE);
            if (!string.IsNullOrEmpty(txtSumOfPymntReceived.Text))
                rec.SUMOFPAYMENTRECEIVED = decimal.Parse(txtSumOfPymntReceived.Text);
            else
                rec.SUMOFPAYMENTRECEIVED = 0;

            if (!string.IsNullOrEmpty(txtPanaltyNotes.Text) || ckbPanaltyApplicable.Checked)
            {
                rec.PANALTYNOTES = txtPanaltyNotes.Text;
                rec.PANALTYAPPLICABLE = true;
            }

            if (!string.IsNullOrEmpty(txtInspectionNotes.Text) || ckbInspectionRequired.Checked)
            {
                rec.INSPECTIONNOTES = txtInspectionNotes.Text;
                rec.INSPECTIONREQUIRED = true;
            }

            if (!string.IsNullOrEmpty(txtSpecialPaintNotes.Text) || ckbSpecialPaintReqd.Checked)
            {
                rec.SPECIALPAINTNOTES = txtSpecialPaintNotes.Text;
                rec.SPECIALPAINTREQD = true;
            }


            rec.STEELCOLOR = txtSteelColor.Text;
            rec.SHEETCOLOR = txtSheetColor.Text;

            rec.DELIVERYWEEKS = txtDeliveryWeeks.Text;
            if (dtpContractLapseDate.EditValue != null)
                rec.CONTRACTLAPSEDATE = dtpContractLapseDate.DateTime;
            else
                rec.CONTRACTLAPSEDATE = null;


            if (dtpCycleStartDate.EditValue != null)
                rec.CYCLESTARTDATE = dtpCycleStartDate.DateTime;
            else
                rec.CYCLESTARTDATE = null;

            if (dtpCycleEndDate.EditValue != null)
                rec.CYCLEENDDATE = dtpCycleEndDate.DateTime;
            else
                rec.CYCLEENDDATE = null;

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


            if (dtpContApprDdlnDate.EditValue != null)
                rec.CONTAPRDDLNDATE = dtpContApprDdlnDate.DateTime;
            else
                rec.CONTAPRDDLNDATE = null;
            if (dtpPOSignedDate.EditValue != null)
                rec.CONTPOSIGNEDDATE = dtpPOSignedDate.DateTime;
            else
                rec.CONTPOSIGNEDDATE = null;

            if (dtpFabricationDdlnDate.EditValue != null)
                rec.FABTRIGRDDLNDATE = dtpFabricationDdlnDate.DateTime;
            else
                rec.FABTRIGRDDLNDATE = null;

            rec.CONTAPRDDLNWEEKS = txtContApprDdlnWeeks.Text;

            rec.ISACTIVE = ckbIsActive.Checked;

            if (!(string.IsNullOrEmpty(txtContSignToFIC.Text)))
                rec.CONTSIGNTOFIC = int.Parse(txtContSignToFIC.Text);
            if (!(string.IsNullOrEmpty(txtContSignToOFA.Text)))
                rec.CONTSIGNTOOFA = int.Parse(txtContSignToOFA.Text);
            if (!(string.IsNullOrEmpty(txtContSignToSIC.Text)))
                rec.CONTSIGNTOSIC = int.Parse(txtContSignToSIC.Text);
            if (!(string.IsNullOrEmpty(txtDICtoFIC.Text)))
                rec.DICTOFIC = int.Parse(txtDICtoFIC.Text);
            if (!(string.IsNullOrEmpty(txtDIPtoDIC.Text)))
                rec.DIPTODIC = int.Parse(txtDIPtoDIC.Text);
            if (dtpEngDeadLineDate.EditValue != null)
                rec.ENGDEADLINEDATE = dtpEngDeadLineDate.DateTime;
            else
                rec.ENGDEADLINEDATE = null;
            if (dtpFabCompDdlnDate.EditValue != null)
                rec.FABCOMPDDLNDATE = dtpFabCompDdlnDate.DateTime;
            else
                rec.FABCOMPDDLNDATE = null;
            if (dtpLDSAsPerPC.EditValue != null)
                rec.LDSASPERPC = dtpLDSAsPerPC.DateTime;
            else
                rec.LDSASPERPC = null;
            if (!(string.IsNullOrEmpty(txtPaymentRcvdPercntage.Text)))
                rec.PAYMENTRCVDPERCNTAGE = decimal.Parse(txtPaymentRcvdPercntage.Text);
            if (dtpSBOSheetETADt.EditValue != null)
                rec.SBOSHEETETADT = dtpSBOSheetETADt.DateTime;
            else
                rec.SBOSHEETETADT = null;
            if (dtpSBOSheetPRRaisedDt.EditValue != null)
                rec.SBOSHEETPRRAISEDDT = dtpSBOSheetPRRaisedDt.DateTime;
            else
                rec.SBOSHEETPRRAISEDDT = null;
            if (dtpTriggerDate.EditValue != null)
                rec.TRIGGERDATE = dtpTriggerDate.DateTime;
            else
                rec.TRIGGERDATE = null;

            if (dtpBRFDate.EditValue != null)
                rec.BRF_DATE = dtpBRFDate.DateTime;
            else
                rec.BRF_DATE = null;
            if (!(string.IsNullOrEmpty(txtBRFRev.Text)))
                rec.BRF_REV = int.Parse(txtBRFRev.Text);
            return rec;
        }
        private void DisplayJob(JOB rec)
        {
            InMemoryId = rec.ID;
            InMemoryJobNumber = rec.JOBNUMBER;
            txtAreaCode.Text = rec.AREAPREFIX;
            txtJobPrefix.Text = rec.JOBPREFIX;
            if (rec.ISJOBCODEMANUAL == true)
            {
                rdgAutoManual.EditValue = "Manual";
                txtManualJobNumber.Text = rec.JOBNUMBER.ToString().PadLeft(4, '0');
                lciManualJobNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else
            {
                rdgAutoManual.EditValue = "Auto";
                lciManualJobNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }


            dtpJobEnteredDate.EditValue = rec.JOBENTEREDDATE;

            if (rec.PMDENGINEERID != null)
                ldtProjectEngineer.EditValue = rec.PMDENGINEERID;
            else
                ldtProjectEngineer.EditValue = null;

            txtRemarks.Text = rec.REMARKS;

            cmbProjectType.Text = rec.PROJECTTYPE;
            txtProjectName.Text = rec.PROJECTNAME;

            txtProjCurrencyRate.Text = rec.PROJCURRENCYRATE.ToString();
            txtProjectValue.Text = rec.PROJECTVALUE.ToString();
            ldtProjCurrency.EditValue = rec.PROJCURRENCYCODE;
            if (rec.SUMOFPAYMENTRECEIVED != null)
                txtSumOfPymntReceived.Text = rec.SUMOFPAYMENTRECEIVED.ToString();
            else
                txtSumOfPymntReceived.Text = "0";
            if (rec.JOBREVISION != null)
                txtJobRevision.Text = rec.JOBREVISION.ToString();

            if (rec.FREIGHTMODEID != null)
                ldtFREIGHTMODE.EditValue = rec.FREIGHTMODEID;
            else
                ldtFREIGHTMODE.EditValue = null;
            cmbJobOrderType.Text = rec.JOBORDERTYPE;

            if (rec.HOQID != null)
            {
                ldtHOQCode.EditValue = rec.HOQID;
                Display_InquiryInfo(INQUIRY_BLL.MyBLL.DAL.SelectBy_PK(rec.HOQID));
            }
            else
            {
                ldtHOQCode.EditValue = null;
                Display_InquiryInfo(null);
            }

            txtJobCode.Text = rec.JOBCODE;

            if (rec.CUSTOMERID != null)
                ldtCustomer.EditValue = rec.CUSTOMERID;
            else
                ldtCustomer.EditValue = null;

            txtAlternatePayerName.Text = rec.ALTERNATEPAYERNAME;
            txtPayerNotes.Text = rec.PAYMENTNOTES;
            ckbIsDeclarationReceived.Checked = rec.ISDECLARATIONRECEIVED == true ? true : false;
            ckbPanaltyApplicable.Checked = rec.PANALTYAPPLICABLE == true ? true : false;
            txtPanaltyNotes.Text = rec.PANALTYNOTES;
            ckbInspectionRequired.Checked = rec.INSPECTIONREQUIRED == true ? true : false;
            txtInspectionNotes.Text = rec.INSPECTIONNOTES;
            ckbSpecialPaintReqd.Checked = rec.SPECIALPAINTREQD == true ? true : false;
            txtSpecialPaintNotes.Text = rec.SPECIALPAINTNOTES;
            txtSteelColor.Text = rec.STEELCOLOR;
            txtSheetColor.Text = rec.SHEETCOLOR;
            //dtpRevisionDate.EditValue = rec.REVISIONDATE;
            txtDeliveryWeeks.Text = rec.DELIVERYWEEKS;
            dtpContractLapseDate.EditValue = rec.CONTRACTLAPSEDATE;
            txtCreatedBy.Text = rec.CREATEDBY;
            txtUpdatedBy.Text = rec.UPDATEDBY;

            dtpCycleStartDate.EditValue = rec.CYCLESTARTDATE;
            dtpCycleEndDate.EditValue = rec.CYCLEENDDATE;

            dtpContApprDdlnDate.EditValue = rec.CONTAPRDDLNDATE;
            dtpPOSignedDate.EditValue = rec.CONTPOSIGNEDDATE;
            txtContApprDdlnWeeks.Text = rec.CONTAPRDDLNWEEKS;
            dtpFabricationDdlnDate.EditValue = rec.FABTRIGRDDLNDATE;

            dtpCreatedDate.EditValue = rec.CREATEDDATE;
            dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
            ckbIsActive.Checked = rec.ISACTIVE == true ? true : false;

            if (rec.CONTSIGNTOFIC != null)
                txtContSignToFIC.Text = rec.CONTSIGNTOFIC.ToString();
            else
                txtContSignToFIC.Text = null;
            if (rec.CONTSIGNTOOFA != null)
                txtContSignToOFA.Text = rec.CONTSIGNTOOFA.ToString();
            else
                txtContSignToOFA.Text = null;
            if (rec.CONTSIGNTOSIC != null)
                txtContSignToSIC.Text = rec.CONTSIGNTOSIC.ToString();
            else
                txtContSignToSIC.Text = null;
            if (rec.DICTOFIC != null)
                txtDICtoFIC.Text = rec.DICTOFIC.ToString();
            else
                txtDICtoFIC.Text = null;
            if (rec.DIPTODIC != null)
                txtDIPtoDIC.Text = rec.DIPTODIC.ToString();
            else
                txtDIPtoDIC.Text = null;
            dtpEngDeadLineDate.EditValue = rec.ENGDEADLINEDATE;
            dtpFabCompDdlnDate.EditValue = rec.FABCOMPDDLNDATE;
            dtpLDSAsPerPC.EditValue = rec.LDSASPERPC;
            if (rec.PAYMENTRCVDPERCNTAGE != null)
                txtPaymentRcvdPercntage.Text = rec.PAYMENTRCVDPERCNTAGE.ToString();
            else
                txtPaymentRcvdPercntage.Text = "";
            dtpSBOSheetETADt.EditValue = rec.SBOSHEETETADT;
            dtpSBOSheetPRRaisedDt.EditValue = rec.SBOSHEETPRRAISEDDT;
            dtpTriggerDate.EditValue = rec.TRIGGERDATE;
            dtpBRFDate.EditValue = rec.BRF_DATE;
            if (rec.BRF_REV != null)
                txtBRFRev.Text = rec.BRF_REV.ToString();
            else
                txtBRFRev.Text = null;

            Populate_CustomerInfo(rec.CUSTOMERID);

            ReloadPaymentTerms();
            ReLoadSubcontractPayments();
            ReloadWeightsSummry();
        }

        #endregion

        #region  "Search Activities"

        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection += new SearchSelectionHandler(frm_SearchSelection);
            var records = DataAccessLogic.JOB_DAL.Singleton_Instance.Select_All();
            frm.SearchSource = records.OrderByDescending(x => x.ID).ToList();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            JOB rec = e.SelectedObject as JOB;
            CommonTasks.GetLookupEdit(ldtHOQCode, INQUIRY_BLL.MyBLL.DAL.Select_All(), "HOQCODE", "ID");
            DisplayJob(rec);
            xtcJobDetails.SelectedTabPage = xtpJobInfo;
            SetControlsReadOnly(true);
        }

        #endregion

        #region " Tool bar Buttons "

        private void btnAdd_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnAdd.Caption == "Add New")
            {
                AdditionInProgFlag = true;
                if (AdditionInProgFlag)
                    btniUseReservation.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                this.ClearControls();
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnAdd.Name, true);
                this.btnAdd.Caption = "Save Item";
                xtpBuildingsInfo.PageVisible = false;

                CommonTasks.GetLookupEdit(ldtHOQCode, INQUIRY_BLL.MyBLL.DAL.Get_UnConvertedInquiries(), "HOQCODE", "ID");
                ldtHOQCode.Properties.Columns.Add(new LookUpColumnInfo("QUOTEREVISION", "REV", 20));
                ldtHOQCode.Properties.Columns.Add(new LookUpColumnInfo("INQUIRYTYPE", "TYPE", 20));

                var newJob = JOB_BLL.Generate_NewJob();
                DisplayJob(newJob);
            }
            else
            {
                if (InputsValid())
                {
                    JOB rec = GetCurrentJob();
                    rec = JOB_BLL.MyBLL.Create_PMD_JOB(rec);
                    CommonTasks.GetLookupEdit(ldtHOQCode, INQUIRY_BLL.MyBLL.DAL.Select_All(), "HOQCODE", "ID");
                    xtpBuildingsInfo.PageVisible = true;
                    DisplayJob(rec);
                    this.SetControlsReadOnly(true);
                    this.SetButtonsActiviation(btnAdd.Name, false);
                    this.btnAdd.Caption = "Add New";
                    if (AdditionInProgFlag)
                        btniUseReservation.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    AdditionInProgFlag = false;
                }
                else
                {
                    CommonTasks.ShowPopup("Please Validate your Inputs and Try Again.");
                    return;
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
                ldtHOQCode.Properties.ReadOnly = true;
                txtJobPrefix.Properties.ReadOnly = true;
                txtManualJobNumber.Properties.ReadOnly = true;
                rdgAutoManual.Properties.ReadOnly = true;
                txtAreaCode.Properties.ReadOnly = true;

                //bool posignedDtAvailable = dtpPOSignedDate.EditValue != null;
                //if (posignedDtAvailable)
                //    txtContApprDdlnWeeks.ReadOnly = false;
                //else
                //    txtContApprDdlnWeeks.ReadOnly = true;

                //bool triggerDtAvailable = dtpTriggerDate.EditValue != null;
                //if (triggerDtAvailable)
                //    txtDeliveryWeeks.ReadOnly = false;
                //else
                //    txtDeliveryWeeks.ReadOnly = true;
            }
            else
            {
                JOB rec = GetCurrentJob();
                if (rec.ID != null)
                {
                    rec.CurrentState = RECORDSTATE.Record_Updated;
                    JOB_BLL.MyBLL.Save(rec);
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                JOB rec = GetCurrentJob();
                if (rec.ID != null)
                {
                    rec.CurrentState = RECORDSTATE.Record_Deleted;
                    JOB_BLL.MyBLL.Save(rec);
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
                if (InMemoryId != null)
                    DisplayJob(JOB_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));

            }
            else
                this.ClearControls();

            if (xtpBuildingsInfo.PageVisible == false)
                xtpBuildingsInfo.PageVisible = true;
            this.SetControlsReadOnly(true);
            this.SetButtonsActiviation(btnCancel.Name, false);
        }
        private void btnQuit_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        #endregion

        #region " Grid Events"

        private void gvBuildings_DoubleClick(object sender, EventArgs e)
        {
            var bdg = gvBuildings.GetFocusedRow() as BUILDING;
            if (bdg != null)
            {
                PHASE_UI frm = new PHASE_UI(bdg.BUILDINGCODE);
                frm.ShowDialog();
            }
        }
        private void gvBuildings_MasterRowGetLevelDefaultView(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowGetLevelDefaultViewEventArgs e)
        {
            //gvPhases.DataSource = gvBuildings.DataSource.INNER_PHASES;
            if (e.RowHandle != null & gvPhases != null)
            {
                if (e.RelationIndex == 0)
                    e.DefaultView = gvPhases;
            }
        }
        private void gvBuildings_MasterRowGetChildList(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowGetChildListEventArgs e)
        {
            if (e.RowHandle != null)
            {
                var bdg = gvBuildings.GetRow(e.RowHandle) as BUILDING;
                e.ChildList = PHASE_BLL.MyBLL.DAL.SelectBuildingActivePhases(bdg.BUILDINGCODE);
            }
            else
                e.ChildList = new List<PHASE>();
        }
        private void gvBuildings_MasterRowGetRelationName(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationNameEventArgs e)
        {
            e.RelationName = "Phases";
        }
        private void gvBuildings_MasterRowGetRelationCount(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationCountEventArgs e)
        {
            e.RelationCount = 1;
        }
        private void gvBuildings_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvBuildings.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmViewBuilding = new DXMenuItem("View Building", OnViewBuildingClicked, AJM.Properties.Resources.Search_16);
                var mitmAddPhase = new DXMenuItem("Add Phase", OnAddPhaseClicked, AJM.Properties.Resources.New_16);
                e.Menu.Items.Add(mitmViewBuilding);
                e.Menu.Items.Add(mitmAddPhase);
            }
        }
        private void OnAddPhaseClicked(object sender, EventArgs e)
        {
            var bdg = gvBuildings.GetFocusedRow() as BUILDING;
            if (bdg != null)
            {
                PHASE_UI frm = new PHASE_UI(bdg.BUILDINGCODE);
                frm.ShowDialog();
                ReLoadBuildings();
            }

        }
        private void btniAddBuilding_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (InMemoryId != null)
            {
                var frm = new BUILDING_UI(txtJobCode.Text, int.Parse(txtJobRevision.Text));
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowDialog();
                ReLoadBuildings();
            }
        }
        private void OnViewBuildingClicked(object sender, EventArgs e)
        {
            var bdg = gvBuildings.GetFocusedRow() as BUILDING;
            if (bdg != null)
            {
                BUILDING_UI frm = new BUILDING_UI(bdg);
                frm.ShowDialog();
                //ReLoadBuildings();
            }
        }

        private void gvPaymentTerms_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvPaymentTerms.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmAddPhase = new DXMenuItem("Delete PaymentTerm", OnDeletePaymentTermClicked, AJM.Properties.Resources.Trash_16);
                e.Menu.Items.Add(mitmAddPhase);
            }
        }
        private void OnDeletePaymentTermClicked(object sender, EventArgs e)
        {
            var pt = gvPaymentTerms.GetFocusedRow() as PAYMENTTERM;
            if (pt != null)
            {
                //pt.DOCSTATUS = DOC_Statuses.Deleted.ToString();
                pt.CurrentState = RECORDSTATE.Record_Updated;
                PAYMENTTERM_BLL.MyBLL.Save(pt);
                ReloadPaymentTerms();
            }

        }

        #endregion

        #region "Controls Events"

        private void ldtCustomer_EditValueChanged(object sender, EventArgs e)
        {
            if (ldtCustomer.EditValue != null)
            {
                int? custId = int.Parse(ldtCustomer.EditValue.ToString());
                Populate_CustomerInfo(custId);
            }
        }
        private void ldtCustomer_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Plus)
            {
                PARTY_UI frm = new PARTY_UI();
                frm.ShowDialog();
                CommonTasks.GetLookupEdit(ldtCustomer, PARTY_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");

            }
        }
        private void btniPaymentTerm_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (InMemoryId != null)
            {
                if (string.IsNullOrEmpty(txtProjectValue.Text))
                {
                    CommonTasks.ShowPopup("Please Enter Project Value First.");
                    return;
                }
                string JobCode = txtJobCode.Text;
                decimal? projValue = decimal.Parse(txtProjectValue.Text);
                int? revNo = int.Parse(txtJobRevision.Text);
                PAYMENTTERM_UI frm = new PAYMENTTERM_UI(JobCode, revNo, projValue);
                frm.ShowDialog();
                ReloadPaymentTerms();
            }
            else
                CommonTasks.ShowPopup("Please Select a Valid Job Before Proceeding.");
        }
        private void txtProjectValue_KeyUp(object sender, KeyEventArgs e)
        {
            Populate_ProjectValues();
        }
        private void txtProjCurrRate_KeyUp(object sender, KeyEventArgs e)
        {
            Populate_ProjectValues();
        }
        private void ldtProjCurrency_EditValueChanged(object sender, EventArgs e)
        {
            Populate_ProjectValues();
        }
        private void tabbedControlGroup1_SelectedPageChanging(object sender, DevExpress.XtraLayout.LayoutTabPageChangingEventArgs e)
        {
            if (e.Page.Text == "Financial Info")
                ReloadPaymentTerms();
            else
                if (e.Page.Text == "SubContract Info")
                    ReLoadSubcontractPayments();
                else
                    if (e.Page.Text == "Weights Summary")
                        ReloadWeightsSummry();
        }
        private void xtcJobDetails_SelectedPageChanged(object sender, DevExpress.XtraTab.TabPageChangedEventArgs e)
        {
            if (e.Page.Text == "Buildings Info")
            {
                ReLoadBuildings();
            }
        }
        private void rdgAutoManual_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdgAutoManual.EditValue != null)
            {
                if (rdgAutoManual.EditValue.ToString() == "Manual")
                {
                    lciManualJobNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    txtJobCode.Text = "";
                }
                else
                {
                    lciManualJobNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    txtManualJobNumber.Text = "";
                    txtJobCode.Text = "";
                }
                Populate_JobCode();
            }
        }
        private void txtManualJobNumber_EditValueChanged(object sender, EventArgs e)
        {
            Populate_JobCode();
        }
        private void txtJobPrefix_KeyUp(object sender, KeyEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJobPrefix.Text))
            {
                txtJobPrefix.Text = txtJobPrefix.Text.ToUpper();
                Populate_JobCode();
                txtJobPrefix.ErrorText = null;
            }
            else
                txtJobPrefix.ErrorText = "Invalid Value";
        }
        private void ldtHOQCode_EditValueChanged(object sender, EventArgs e)
        {
            var inquiry = ldtHOQCode.GetSelectedDataRow() as INQUIRY;
            if (inquiry != null)
            {
                if (btnAdd.Caption == "Save Item" || btnUpdate.Caption == "Apply Changes")
                    txtAreaCode.Text = inquiry.AREAPREFIX;
                Populate_JobCode();
                Display_InquiryInfo(inquiry);
            }
            else
            {
                Display_InquiryInfo(null);
            }

        }

        #endregion

        #region "Custom Private Methods"

        private bool InputsValid()
        {
            bool isValid = true;
            if (ldtHOQCode.EditValue == null)
            {
                isValid = false;
                ldtHOQCode.ErrorText = "Please select a valid HOQ!";
            }
            if (string.IsNullOrEmpty(txtAreaCode.Text))
            {
                isValid = false;
                txtAreaCode.ErrorText = "Please select Or Enter a valid Area Code!";
            }
            else
                txtAreaCode.ErrorText = "";

            if (string.IsNullOrEmpty(txtJobPrefix.Text))
            {
                txtJobPrefix.ErrorText = "Please select a valid JOBPREFIX!";
                isValid = false;
            }
            if (txtJobCode.Text == "PK-A0000")
            {
                txtJobCode.ErrorText = "Please select a valid JOB NUMBER";
                isValid = false;
            }
            if (rdgAutoManual.EditValue.ToString() == "Manual")
            {
                if (string.IsNullOrEmpty(txtManualJobNumber.Text) || txtManualJobNumber.Text.Contains("_"))
                {
                    txtJobPrefix.ErrorText = "Please select a valid JOBPREFIX!";
                    isValid = false;
                }
                else
                    txtJobPrefix.ErrorText = null;

                if (!string.IsNullOrEmpty(txtManualJobNumber.Text))
                {
                    int? manualjobNo = int.Parse(txtManualJobNumber.Text);

                    //int? lastUsedJobNo = JOB_BLL.MyBLL.DAL.GetLastUsedJobNumber(txtJobPrefix.Text);
                    //if (manualjobNo > lastUsedJobNo)
                    //{
                    //    txtManualJobNumber.ErrorText = "Job Number Should not be Ahead of Auto Generated No";
                    //    isValid = false;
                    //}
                    //else
                    //{
                    bool jobAlreadyExists = (JOB_BLL.MyBLL.DAL.IsJobExists(manualjobNo));
                    if (jobAlreadyExists)
                    {
                        txtManualJobNumber.ErrorText = "Job Already Exists";
                        isValid = false;
                    }
                    else
                        txtManualJobNumber.ErrorText = null;
                }
                //}
            }
            return isValid;
        }
        private void Populate_JobCode()
        {
            if (rdgAutoManual.EditValue.ToString() == "Auto")
            {
                if (!string.IsNullOrEmpty(txtAreaCode.Text) && !string.IsNullOrEmpty(txtJobPrefix.Text) && !txtJobPrefix.Text.Contains("_"))
                {
                    //txtJobCode.Text = JOB_BLL.MyBLL.GetNextJobCode(InMemoryAreaPrefix, txtJobPrefix.Text);
                    if (InMemoryReserveFlag)
                    {
                        txtJobCode.Text = txtAreaCode.Text + "-" + InMemoryReservedJob.PREFIXCHAR + string.Format("{0:D4}", InMemoryReservedJob.JOBNUMBER);
                        txtJobPrefix.Text = InMemoryReservedJob.PREFIXCHAR;
                    }
                    else
                        txtJobCode.Text = JOB_BLL.MyBLL.GetNextJobCode(txtAreaCode.Text, txtJobPrefix.Text);

                }
                // else
                // CommonTasks.ShowPopup("Invalid Inputs, Please Check AreaPrefix, JobPrefix etc");
            }
            else
            {
                if (!(string.IsNullOrEmpty(txtAreaCode.Text)) && !string.IsNullOrEmpty(txtJobPrefix.Text) && !string.IsNullOrEmpty(txtManualJobNumber.Text))
                {
                    if (InMemoryReserveFlag)
                    {
                        txtJobCode.Text = txtAreaCode.Text + "-" + txtJobPrefix.Text + txtManualJobNumber.Text;
                    }
                    else
                    {
                        if (txtManualJobNumber.Text.Length == 4)
                        {
                            bool rst = JOBNORESERVATION_BLL.MyBLL.DAL.IsJobNumberReserved(txtJobPrefix.Text, int.Parse(txtManualJobNumber.Text));
                            if (rst && (btnUpdate.Caption != "Update" && btnAdd.Caption != "Add New"))
                            {
                                CommonTasks.ShowPopup("This Job No is Reserved !.");
                                return;
                            }
                            else
                                txtJobCode.Text = txtAreaCode.Text + "-" + txtJobPrefix.Text + txtManualJobNumber.Text;
                        }
                    }
                }
            }
        }
        private void Populate_ProjectValues()
        {
            if (!string.IsNullOrEmpty(txtProjectValue.Text))
            {
                decimal? projValue = decimal.Parse(txtProjectValue.Text);
                txtProjectFunctionalValue.Text = (projValue * decimal.Parse(txtProjCurrencyRate.Text)).ToString();
            }
        }
        private void Populate_CustomerInfo(int? custId)
        {
            if (custId != null)
            {
                var Customer = PARTY_BLL.MyBLL.DAL.SelectBy_PK(custId);
                txtCustContactNo.Text = Customer.CONTACTNO;
                txtCustTRNNo.Text = Customer.TRN_NUMBER;

                List<ADDRESS> add = ADDRESS_BLL.MyBLL.DAL.SelectByFK_PartyId(custId);
                if (add.Count > 0)
                {
                    txtCustOfficeTitle.Text = add[0].OFFICETITLE;
                    txtCustFlatNo.Text = add[0].FLATNUMBER;
                    txtCustStreetAddress.Text = add[0].STREET;
                    txtCustEmirate.Text = add[0].EMIRATE;
                    txtCustCountry.Text = add[0].COUNTRY;
                }
            }
            else
            {
                txtCustContactNo.Text = "";
                txtCustTRNNo.Text = "";
                txtCustOfficeTitle.Text = "";
                txtCustFlatNo.Text = "";
                txtCustStreetAddress.Text = "";
                txtCustEmirate.Text = "";
                txtCustCountry.Text = "";
            }
        }
        private void ReloadPaymentTerms()
        {
            if (InMemoryId != null)
            {
                gcPaymentTerms.DataSource = null;
                gcPaymentTerms.DataSource = PAYMENTTERM_BLL.MyBLL.DAL.SelectByFK_JobCode(txtJobCode.Text);
                gcPymntMode.ColumnEdit = CommonTasks.GetRepItemLookup(PAYMENTMODE_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
            }
        }
        private void ReLoadBuildings()
        {
            if (!string.IsNullOrEmpty(txtJobCode.Text))
            {
                List<BUILDING> buildings = BUILDING_BLL.MyBLL.DAL.SelectByFK_JobCode(txtJobCode.Text);
                if (buildings.Count > 0)
                {
                    gcBuildingStatus.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.DAL.Select_All(), "STATUSCODE", "ID");
                    gcBuildings.DataSource = buildings;
                    gvBuildings.BestFitColumns();
                    gvBuildings.OptionsView.ColumnAutoWidth = true;
                }
                else
                    gcBuildings.DataSource = new List<BUILDING>();
            }
        }
        private void ReLoadSubcontractPayments()
        {
            if (!string.IsNullOrEmpty(txtJobCode.Text))
                gcSubContractPaymnts.DataSource = Query_BLL.SUBCONTPYMNTSUMRY.GetSUBCONTPAYMENTSUMMARY(txtJobCode.Text);
        }
        private void ReloadWeightsSummry()
        {
            if (!string.IsNullOrEmpty(txtJobCode.Text))
            {
                gcWeightsSummary.DataSource = Query_BLL.JOBWEIGHTSUMMARY.GetJOBWEIGHTSUMMARY(txtJobCode.Text);
                gvWeightsSummary.BestFitColumns();
            }
        }
        private void Display_InquiryInfo(INQUIRY inquiry)
        {
            if (inquiry != null)
            {
                ldtSalesEngineer.EditValue = inquiry.SALEENGINEERID;
                ldtRegionalOffice.EditValue = inquiry.REGIONALOFFICEID;
                ldtSalesOffice.EditValue = inquiry.SALESOFFICEID;
                txtEstimationNotes.Text = inquiry.ESTIMATIONNOTES;
                txtHOQRev.Text = inquiry.QUOTEREVISION.ToString();
                txtInquiryType.Text = inquiry.INQUIRYTYPE;
            }
            else
            {
                ldtSalesEngineer.EditValue = null;
                ldtRegionalOffice.EditValue = null;
                ldtSalesOffice.EditValue = null;
                txtEstimationNotes.Text = "";
                txtHOQRev.Text = "";
                ldtHOQCode.EditValue = null;
                txtInquiryType.Text = "";
            }
        }

        #endregion

        private void txtManualJobNumber_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            InputsValid();
        }

        private void btniReserveJob_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            JOBNORESERVATION_UI frm = new JOBNORESERVATION_UI();
            frm.ShowDialog();
        }

        private void btniUseReservation_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (ldtHOQCode.EditValue != null)
            {
                SEARCHFORM_UI frm = new SEARCHFORM_UI();
                frm.SearchSelection += new SearchSelectionHandler(OnReservationSelcetion);
                frm.SearchSource = DataAccessLogic.JOBNORESERVATION_DAL.Singleton_Instance.Select_All();
                frm.Visible = true;
            }
            else
            {
                CommonTasks.ShowPopup("please select a valid HOQ Code Bofore Proceeding to use Reservation");
            }
        }

        public void OnReservationSelcetion(object sender, SearchSelectionEventArg e)
        {
            JOBNORESERVATION rec = e.SelectedObject as JOBNORESERVATION;
            InMemoryReservedJob = rec;
            InMemoryReserveFlag = true;
            Populate_JobCode();
        }

        private void gvWeightsSummary_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvWeightsSummary.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmViewRequest = new DXMenuItem("View Request", OnViewRequestClicked, AJM.Properties.Resources.Search_16);
                e.Menu.Items.Add(mitmViewRequest);

                var mitmViewApprovals = new DXMenuItem("View Approvals", OnViewApprovalsClicked, AJM.Properties.Resources.Search_16);
                e.Menu.Items.Add(mitmViewApprovals);

                var mitmViewPhase = new DXMenuItem("Edit Phase", OnEditPhaseClicked, AJM.Properties.Resources.Update_16);
                e.Menu.Items.Add(mitmViewPhase);
            }
        }

        private void OnEditPhaseClicked(object sender, EventArgs e)
        {
            var selectedObj = gvWeightsSummary.GetFocusedRow() as JOBWEIGHTSUMMARY;
            if (selectedObj != null)
            {
                var ph = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(selectedObj.PHASECODE);
                PHASE_UI frm = new PHASE_UI(ph,true);
                frm.ShowDialog();
                ReloadWeightsSummry();

            }
        }
        private void OnViewApprovalsClicked(object sender, EventArgs e)
        {
            var selectedObj = gvWeightsSummary.GetFocusedRow() as JOBWEIGHTSUMMARY;
            if (selectedObj != null)
            {
                if (selectedObj.REQUESTID != null)
                {
                    APPROVALHISTORY_UI frm = new APPROVALHISTORY_UI(selectedObj.PHASECODE, selectedObj.REQUESTID);
                    frm.ShowDialog();
                }
            }
        }

        private void OnViewRequestClicked(object sender, EventArgs e)
        {
            var selectedObj = gvWeightsSummary.GetFocusedRow() as JOBWEIGHTSUMMARY;
            if (selectedObj != null)
            {
                if (selectedObj.REQUESTID != null)
                {
                    REQUEST_UI frm = new REQUEST_UI(selectedObj.REQUESTID);
                    frm.ShowDialog();
                }
            }
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            MessageBox.Show(EMPLOOKUP_BLL.MyBLL.GetPMEngEmail(txtJobCode.Text));
        }

        private void txtAreaCode_EditValueChanged(object sender, EventArgs e)
        {
            if (btnAdd.Caption == "Save Item" && txtAreaCode.Text.Length == 2)
            {
                var inquiry = ldtHOQCode.GetSelectedDataRow() as INQUIRY;
                if (inquiry != null)
                {
                    ldtHOQCode.ErrorText = "";
                    //  txtAreaCode.Text = inquiry.AREAPREFIX;
                    Populate_JobCode();
                    //  Display_InquiryInfo(inquiry);
                }
                else
                {
                    ldtHOQCode.ErrorText = "Please Select a Valid HOQ Code Before Proceeding";
                }
            }
        }

        // =========================
        // EVENTS
        // =========================

        private void dtpPOSignedDate_EditValueChanged(object sender, EventArgs e)
        {
            // Weeks textbox stays editable always

            if (dtpPOSignedDate.EditValue == null)
            {
                // Base date removed => clear calculated dates
                dtpEngDeadLineDate.EditValue = null;
                dtpContApprDdlnDate.EditValue = null;

                // Keep weeks value; show warning only if weeks has something
                ApplyContractWeeksFromUI(true);
                return;
            }

            // Base date entered => if weeks already exists, recalc now
            ApplyContractWeeksFromUI(true);
        }

        private void dtpTriggerDate_EditValueChanged(object sender, EventArgs e)
        {
            // Weeks textbox stays editable always

            if (dtpTriggerDate.EditValue == null)
            {
                dtpFabricationDdlnDate.EditValue = null;

                // Keep weeks value; show warning only if weeks has something
                ApplyDeliveryWeeksFromUI(true);
                return;
            }

            // Base date entered => if weeks already exists, recalc now
            ApplyDeliveryWeeksFromUI(true);
        }

        // AUTO-RECALCULATE when weeks change AND date is set
        // DevExpress TextEdit: use EditValueChanged
        private void txtContApprDdlnWeeks_EditValueChanged(object sender, EventArgs e)
        {
            // If PO date is present, compute immediately (non-blocking)
            ApplyContractWeeksFromUI(false);
        }

        private void txtDeliveryWeeks_EditValueChanged(object sender, EventArgs e)
        {
            // If Trigger date is present, compute immediately (non-blocking)
            ApplyDeliveryWeeksFromUI(false);
        }

        // VALIDATION (hard errors only for invalid format/range)
        private void txtContApprDdlnWeeks_Validating(object sender, CancelEventArgs e)
        {
            string value = SafeText(txtContApprDdlnWeeks.Text);

            if (string.IsNullOrWhiteSpace(value))
            {
                dxErrorProvider1.SetError(txtContApprDdlnWeeks, "");
                return;
            }

            // Hard validation: format
            string parseError;
            if (!IsWeeksInputValid(value, out parseError))
            {
                dxErrorProvider1.SetError(txtContApprDdlnWeeks, parseError, ErrorType.Critical);
                e.Cancel = true;
                return;
            }

            // If PO date not set => allow (Warning), don't cancel
            if (dtpPOSignedDate.EditValue == null)
            {
                dxErrorProvider1.SetError(
                    txtContApprDdlnWeeks,
                    "PO Signed Date not set yet. Deadlines will calculate once it is set.",
                    ErrorType.Warning
                );
                return;
            }

            // Date exists => apply, and if range invalid etc. block
            DateTime poDate = (DateTime)dtpPOSignedDate.EditValue;

            bool ok = TryApplyContractWeeks(value, poDate, true, out parseError);
            if (!ok)
            {
                dxErrorProvider1.SetError(txtContApprDdlnWeeks, parseError, ErrorType.Critical);
                e.Cancel = true;
                return;
            }

            dxErrorProvider1.SetError(txtContApprDdlnWeeks, "");
        }

        private void txtDeliveryWeeks_Validating(object sender, CancelEventArgs e)
        {
            string value = SafeText(txtDeliveryWeeks.Text);

            if (string.IsNullOrWhiteSpace(value))
            {
                dxErrorProvider1.SetError(txtDeliveryWeeks, "");
                return;
            }

            // Hard validation: format
            string parseError;
            if (!IsWeeksInputValid(value, out parseError))
            {
                dxErrorProvider1.SetError(txtDeliveryWeeks, parseError, ErrorType.Critical);
                e.Cancel = true;
                return;
            }

            // If Trigger date not set => allow (Warning), don't cancel
            if (dtpTriggerDate.EditValue == null)
            {
                dxErrorProvider1.SetError(
                    txtDeliveryWeeks,
                    "Trigger Date not set yet. Deadline will calculate once it is set.",
                    ErrorType.Warning
                );
                return;
            }

            // Date exists => apply, and if range invalid etc. block
            DateTime triggerDate = (DateTime)dtpTriggerDate.EditValue;

            bool ok = TryApplyDeliveryWeeks(value, triggerDate, out parseError);
            if (!ok)
            {
                dxErrorProvider1.SetError(txtDeliveryWeeks, parseError, ErrorType.Critical);
                e.Cancel = true;
                return;
            }

            dxErrorProvider1.SetError(txtDeliveryWeeks, "");
        }

        // =========================
        // APPLY FROM UI (non-blocking auto recalc)
        // =========================

        // showWarningIfNoDate:
        // - true: used for date changed events (so warnings appear if weeks exists and date is missing)
        // - false: used for auto-recalc on weeks change (silent if no date)
        private void ApplyContractWeeksFromUI(bool showWarningIfNoDate)
        {
            string value = SafeText(txtContApprDdlnWeeks.Text);

            if (string.IsNullOrWhiteSpace(value))
            {
                dxErrorProvider1.SetError(txtContApprDdlnWeeks, "");
                return;
            }

            string error;
            if (!IsWeeksInputValid(value, out error))
            {
                // Non-blocking during typing: show critical error, but DO NOT cancel here
                dxErrorProvider1.SetError(txtContApprDdlnWeeks, error, ErrorType.Critical);
                return;
            }

            if (dtpPOSignedDate.EditValue == null)
            {
                // Can't calculate yet
                if (showWarningIfNoDate)
                {
                    dxErrorProvider1.SetError(
                        txtContApprDdlnWeeks,
                        "PO Signed Date not set yet. Deadlines will calculate once it is set.",
                        ErrorType.Warning
                    );
                }
                else
                {
                    // While typing, don't nag (optional). If you want warning even while typing, remove this else.
                    dxErrorProvider1.SetError(txtContApprDdlnWeeks, "");
                }
                return;
            }

            DateTime poDate = (DateTime)dtpPOSignedDate.EditValue;

            bool ok = TryApplyContractWeeks(value, poDate, true, out error);
            if (!ok)
            {
                dxErrorProvider1.SetError(txtContApprDdlnWeeks, error, ErrorType.Critical);
                return;
            }

            dxErrorProvider1.SetError(txtContApprDdlnWeeks, "");
        }

        private void ApplyDeliveryWeeksFromUI(bool showWarningIfNoDate)
        {
            string value = SafeText(txtDeliveryWeeks.Text);

            if (string.IsNullOrWhiteSpace(value))
            {
                dxErrorProvider1.SetError(txtDeliveryWeeks, "");
                return;
            }

            string error;
            if (!IsWeeksInputValid(value, out error))
            {
                dxErrorProvider1.SetError(txtDeliveryWeeks, error, ErrorType.Critical);
                return;
            }

            if (dtpTriggerDate.EditValue == null)
            {
                if (showWarningIfNoDate)
                {
                    dxErrorProvider1.SetError(
                        txtDeliveryWeeks,
                        "Trigger Date not set yet. Deadline will calculate once it is set.",
                        ErrorType.Warning
                    );
                }
                else
                {
                    dxErrorProvider1.SetError(txtDeliveryWeeks, "");
                }
                return;
            }

            DateTime triggerDate = (DateTime)dtpTriggerDate.EditValue;

            bool ok = TryApplyDeliveryWeeks(value, triggerDate, out error);
            if (!ok)
            {
                dxErrorProvider1.SetError(txtDeliveryWeeks, error, ErrorType.Critical);
                return;
            }

            dxErrorProvider1.SetError(txtDeliveryWeeks, "");
        }

        // =========================
        // PARSING / VALIDATION HELPERS
        // =========================

        // Valid formats: "3" or "3-6"
        private bool IsWeeksInputValid(string value, out string error)
        {
            error = "";

            if (!Regex.IsMatch(value, @"^\d+(-\d+)?$"))
            {
                error = "Only digits and optional single '-' allowed.";
                return false;
            }

            string[] parts = value.Split('-');
            if (parts.Length == 2)
            {
                int a, b;
                if (!int.TryParse(parts[0], out a) || !int.TryParse(parts[1], out b))
                {
                    error = "Invalid numbers in range.";
                    return false;
                }

                if (a > b)
                {
                    error = "Start week must be less than or equal to end week.";
                    return false;
                }
            }

            return true;
        }

        private bool TryApplyContractWeeks(string value, DateTime poDate, bool setEngOnlyIfNull, out string error)
        {
            error = "";

            string[] parts = value.Split('-');

            if (parts.Length == 1)
            {
                int weeks;
                if (!int.TryParse(parts[0], out weeks))
                {
                    error = "Invalid number.";
                    return false;
                }

                // Single number -> sets Contract Approval Deadline only
                dtpContApprDdlnDate.EditValue = poDate.AddDays(weeks * 7);
                return true;
            }

            // Range
            int startWeeks;
            int endWeeks;

            if (!int.TryParse(parts[0], out startWeeks) || !int.TryParse(parts[1], out endWeeks))
            {
                error = "Invalid numbers in range.";
                return false;
            }

            if (startWeeks > endWeeks)
            {
                error = "Start week must be less than or equal to end week.";
                return false;
            }

            // First number sets Engineering Deadline ONLY if null (rule)
            if (!setEngOnlyIfNull || dtpEngDeadLineDate.EditValue == null)
                dtpEngDeadLineDate.EditValue = poDate.AddDays(startWeeks * 7);

            // Second number always sets Contract Approval Deadline
            dtpContApprDdlnDate.EditValue = poDate.AddDays(endWeeks * 7);
            return true;
        }

        private bool TryApplyDeliveryWeeks(string value, DateTime triggerDate, out string error)
        {
            error = "";

            string[] parts = value.Split('-');

            if (parts.Length == 1)
            {
                int weeks;
                if (!int.TryParse(parts[0], out weeks))
                {
                    error = "Invalid number.";
                    return false;
                }

                dtpFabricationDdlnDate.EditValue = triggerDate.AddDays(weeks * 7);
                return true;
            }

            // Range -> last number decides
            int startWeeks;
            int endWeeks;

            if (!int.TryParse(parts[0], out startWeeks) || !int.TryParse(parts[1], out endWeeks))
            {
                error = "Invalid numbers in range.";
                return false;
            }

            if (startWeeks > endWeeks)
            {
                error = "Start week must be less than or equal to end week.";
                return false;
            }

            dtpFabricationDdlnDate.EditValue = triggerDate.AddDays(endWeeks * 7);
            return true;
        }

        private string SafeText(string text)
        {
            return (text ?? "").Trim();
        }
    }

}





