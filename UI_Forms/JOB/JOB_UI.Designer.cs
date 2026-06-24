/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class JOB_UI
    {
    
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }    
    
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode1 = new DevExpress.XtraGrid.GridLevelNode();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JOB_UI));
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            this.gvPhases = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcPhaseCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcPhaseNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcPhaseStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcPhaseRemarks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcPhaseEstimatedWeight = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcBuildings = new DevExpress.XtraGrid.GridControl();
            this.gvBuildings = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcBuildingCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcBuildingNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcBuildingStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcIdenticalBdgTo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcRemarks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcEstimatedWeight = new DevExpress.XtraGrid.Columns.GridColumn();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.btnAdd = new DevExpress.XtraBars.BarButtonItem();
            this.btnUpdate = new DevExpress.XtraBars.BarButtonItem();
            this.btnDelete = new DevExpress.XtraBars.BarButtonItem();
            this.btnSearch = new DevExpress.XtraBars.BarButtonItem();
            this.btnCancel = new DevExpress.XtraBars.BarButtonItem();
            this.btnQuit = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem2 = new DevExpress.XtraBars.BarButtonItem();
            this.barBuilding = new DevExpress.XtraBars.Bar();
            this.btniAddBuilding = new DevExpress.XtraBars.BarButtonItem();
            this.sabdcBuildings = new DevExpress.XtraBars.StandaloneBarDockControl();
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.btniPaymentTerm = new DevExpress.XtraBars.BarButtonItem();
            this.standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.bar4 = new DevExpress.XtraBars.Bar();
            this.btniReserveJob = new DevExpress.XtraBars.BarButtonItem();
            this.btniUseReservation = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.mnuViewPhases = new DevExpress.XtraBars.BarButtonItem();
            this.btniAddDwgRev = new DevExpress.XtraBars.BarButtonItem();
            this.lytBasePanel = new DevExpress.XtraLayout.LayoutControl();
            this.rdgAutoManual = new DevExpress.XtraEditors.RadioGroup();
            this.xtcJobDetails = new DevExpress.XtraTab.XtraTabControl();
            this.xtpJobInfo = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControl2 = new DevExpress.XtraLayout.LayoutControl();
            this.txtBRFRev = new DevExpress.XtraEditors.TextEdit();
            this.dtpBRFDate = new DevExpress.XtraEditors.DateEdit();
            this.txtPaymentRcvdPercntage = new DevExpress.XtraEditors.TextEdit();
            this.dtpEngDeadLineDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpFabCompDdlnDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpLDSAsPerPC = new DevExpress.XtraEditors.DateEdit();
            this.dtpSBOSheetETADt = new DevExpress.XtraEditors.DateEdit();
            this.dtpSBOSheetPRRaisedDt = new DevExpress.XtraEditors.DateEdit();
            this.dtpTriggerDate = new DevExpress.XtraEditors.DateEdit();
            this.txtContSignToOFA = new DevExpress.XtraEditors.TextEdit();
            this.txtContSignToSIC = new DevExpress.XtraEditors.TextEdit();
            this.txtDICtoFIC = new DevExpress.XtraEditors.TextEdit();
            this.txtDIPtoDIC = new DevExpress.XtraEditors.TextEdit();
            this.txtContSignToFIC = new DevExpress.XtraEditors.TextEdit();
            this.txtInquiryType = new DevExpress.XtraEditors.TextEdit();
            this.txtContApprDdlnWeeks = new DevExpress.XtraEditors.TextEdit();
            this.dtpContApprDdlnDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpPOSignedDate = new DevExpress.XtraEditors.DateEdit();
            this.txtManualJobNumber = new DevExpress.XtraEditors.TextEdit();
            this.txtSumOfPymntReceived = new DevExpress.XtraEditors.TextEdit();
            this.dtpCycleEndDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpCycleStartDate = new DevExpress.XtraEditors.DateEdit();
            this.gcWeightsSummary = new DevExpress.XtraGrid.GridControl();
            this.gvWeightsSummary = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gclmnBuildingCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnWS_Phase = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhaseDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnFinanceStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnPhaseStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnReqSts = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnRequestNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnEstWt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnBomWt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnShippedWt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gdmnMfgUnitCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtDeliveryWeeks = new DevExpress.XtraEditors.TextEdit();
            this.ckbInspectionRequired = new DevExpress.XtraEditors.CheckEdit();
            this.ckbPanaltyApplicable = new DevExpress.XtraEditors.CheckEdit();
            this.ckbSpecialPaintReqd = new DevExpress.XtraEditors.CheckEdit();
            this.txtPanaltyNotes = new DevExpress.XtraEditors.MemoEdit();
            this.txtSheetColor = new DevExpress.XtraEditors.MemoEdit();
            this.txtInspectionNotes = new DevExpress.XtraEditors.MemoEdit();
            this.txtSteelColor = new DevExpress.XtraEditors.MemoEdit();
            this.txtSpecialPaintNotes = new DevExpress.XtraEditors.MemoEdit();
            this.txtHOQRev = new DevExpress.XtraEditors.TextEdit();
            this.gcPaymentTerms = new DevExpress.XtraGrid.GridControl();
            this.gvPaymentTerms = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcMilestone = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcDesc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcPymntMode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcPymntPercentage = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtProjCurrencyRate = new DevExpress.XtraEditors.TextEdit();
            this.txtProjectFunctionalValue = new DevExpress.XtraEditors.TextEdit();
            this.txtProjectValue = new DevExpress.XtraEditors.TextEdit();
            this.gcSubContractPaymnts = new DevExpress.XtraGrid.GridControl();
            this.gvSubContractPaymnts = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcSubcontName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcsubcPhaseCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcSubcValue = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcSubcCurrency = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcSubcPaidValue = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtPayerNotes = new DevExpress.XtraEditors.MemoEdit();
            this.ckbIsDeclarationReceived = new DevExpress.XtraEditors.CheckEdit();
            this.txtAlternatePayerName = new DevExpress.XtraEditors.TextEdit();
            this.txtCustTRNNo = new DevExpress.XtraEditors.TextEdit();
            this.txtCustContactNo = new DevExpress.XtraEditors.TextEdit();
            this.txtCustCountry = new DevExpress.XtraEditors.TextEdit();
            this.txtCustEmirate = new DevExpress.XtraEditors.TextEdit();
            this.txtCustFlatNo = new DevExpress.XtraEditors.TextEdit();
            this.txtCustOfficeTitle = new DevExpress.XtraEditors.TextEdit();
            this.txtCustStreetAddress = new DevExpress.XtraEditors.MemoEdit();
            this.ldtCustomer = new DevExpress.XtraEditors.LookUpEdit();
            this.dtpJobEnteredDate = new DevExpress.XtraEditors.DateEdit();
            this.txtJobPrefix = new DevExpress.XtraEditors.TextEdit();
            this.txtRemarks = new DevExpress.XtraEditors.MemoEdit();
            this.cmbJobOrderType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.ldtFREIGHTMODE = new DevExpress.XtraEditors.LookUpEdit();
            this.dtpUpdatedDate = new DevExpress.XtraEditors.DateEdit();
            this.txtCreatedBy = new DevExpress.XtraEditors.TextEdit();
            this.dtpCreatedDate = new DevExpress.XtraEditors.DateEdit();
            this.txtUpdatedBy = new DevExpress.XtraEditors.TextEdit();
            this.cmbProjectType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.ldtProjCurrency = new DevExpress.XtraEditors.LookUpEdit();
            this.ldtHOQCode = new DevExpress.XtraEditors.LookUpEdit();
            this.txtEstimationNotes = new DevExpress.XtraEditors.MemoEdit();
            this.dtpContractLapseDate = new DevExpress.XtraEditors.DateEdit();
            this.txtProjectName = new DevExpress.XtraEditors.MemoEdit();
            this.ldtProjectEngineer = new DevExpress.XtraEditors.LookUpEdit();
            this.ldtSalesEngineer = new DevExpress.XtraEditors.LookUpEdit();
            this.ldtSalesOffice = new DevExpress.XtraEditors.LookUpEdit();
            this.ldtRegionalOffice = new DevExpress.XtraEditors.LookUpEdit();
            this.dtpFabricationDdlnDate = new DevExpress.XtraEditors.DateEdit();
            this.layoutControlGroup11 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup14 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem10 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlGroup18 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup10 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem12 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem10 = new DevExpress.XtraLayout.LayoutControlItem();
            this.tabbedControlGroup2 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup4 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem9 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup9 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem21 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem37 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem38 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem54 = new DevExpress.XtraLayout.LayoutControlItem();
            this.splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
            this.layoutControlItem20 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.tabbedControlGroup1 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup5 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem57 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem11 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup12 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem15 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem25 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem14 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem24 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem23 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem13 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem26 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup15 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem34 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem35 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem36 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup16 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup17 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem41 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem40 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem43 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem42 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciPaymentRcvdPercntage = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup19 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem33 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem44 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup20 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem51 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem47 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem48 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem49 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem45 = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.layoutControlItem46 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem27 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem58 = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator4 = new DevExpress.XtraLayout.SimpleSeparator();
            this.layoutControlItem50 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciContSignToOFA = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciContSignToSIC = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciContSignToFIC = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciDIPtoDIC = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem53 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciDICtoFIC = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem68 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciSBOSheetPRRaisedDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBRFDATE = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem61 = new DevExpress.XtraLayout.LayoutControlItem();
            this.dsssssssssfsd = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem60 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEngDeadLineDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem55 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTriggerDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem59 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem52 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem30 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLDSAsPerPC = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem5 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlGroup3 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem39 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup13 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem16 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem8 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem17 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem18 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem19 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem32 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem31 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lciManualJobNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciFabCompDdlnDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.xtpBuildingsInfo = new DevExpress.XtraTab.XtraTabPage();
            this.layoutControl5 = new DevExpress.XtraLayout.LayoutControl();
            this.layoutControlGroup8 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem22 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtAreaCode = new DevExpress.XtraEditors.TextEdit();
            this.txtJobCode = new DevExpress.XtraEditors.TextEdit();
            this.txtJobRevision = new DevExpress.XtraEditors.TextEdit();
            this.ckbIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlGroup6 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup7 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciJobNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciJobRevision = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciIsActive = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem6 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.simpleSeparator3 = new DevExpress.XtraLayout.SimpleSeparator();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem28 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem29 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.gvPhases)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcBuildings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBuildings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdgAutoManual.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtcJobDetails)).BeginInit();
            this.xtcJobDetails.SuspendLayout();
            this.xtpJobInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl2)).BeginInit();
            this.layoutControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtBRFRev.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpBRFDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpBRFDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPaymentRcvdPercntage.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEngDeadLineDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEngDeadLineDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabCompDdlnDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabCompDdlnDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLDSAsPerPC.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLDSAsPerPC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetETADt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetETADt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetPRRaisedDt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetPRRaisedDt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTriggerDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTriggerDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContSignToOFA.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContSignToSIC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDICtoFIC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDIPtoDIC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContSignToFIC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInquiryType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContApprDdlnWeeks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContApprDdlnDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContApprDdlnDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPOSignedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPOSignedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtManualJobNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSumOfPymntReceived.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleEndDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleEndDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleStartDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleStartDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcWeightsSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvWeightsSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeliveryWeeks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbInspectionRequired.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbPanaltyApplicable.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbSpecialPaintReqd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPanaltyNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSheetColor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInspectionNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSteelColor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpecialPaintNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHOQRev.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPaymentTerms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPaymentTerms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjCurrencyRate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectFunctionalValue.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectValue.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSubContractPaymnts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSubContractPaymnts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPayerNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsDeclarationReceived.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAlternatePayerName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustTRNNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustContactNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustCountry.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustEmirate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustFlatNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustOfficeTitle.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustStreetAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtCustomer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpJobEnteredDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpJobEnteredDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobPrefix.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbJobOrderType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtFREIGHTMODE.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbProjectType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtProjCurrency.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtHOQCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEstimationNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContractLapseDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContractLapseDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtProjectEngineer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtSalesEngineer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtSalesOffice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtRegionalOffice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabricationDdlnDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabricationDdlnDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup18)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem21)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem37)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem38)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem54)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem20)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem57)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem25)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem24)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem23)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem26)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem34)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem35)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem36)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup17)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem41)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem40)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem43)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem42)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPaymentRcvdPercntage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup19)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem33)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem44)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup20)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem51)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem47)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem48)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem49)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem45)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem46)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem27)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem58)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem50)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContSignToOFA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContSignToSIC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContSignToFIC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDIPtoDIC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem53)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDICtoFIC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem68)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSBOSheetPRRaisedDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBRFDATE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem61)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsssssssssfsd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem60)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEngDeadLineDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem55)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTriggerDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem59)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem52)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem30)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLDSAsPerPC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem39)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem17)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem18)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem19)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem32)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem31)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciManualJobNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFabCompDdlnDate)).BeginInit();
            this.xtpBuildingsInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl5)).BeginInit();
            this.layoutControl5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem22)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAreaCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobRevision.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobRevision)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem28)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem29)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // gvPhases
            // 
            this.gvPhases.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcPhaseCode,
            this.gcPhaseNumber,
            this.gcPhaseStatus,
            this.gcPhaseRemarks,
            this.gcPhaseEstimatedWeight});
            this.gvPhases.GridControl = this.gcBuildings;
            this.gvPhases.Name = "gvPhases";
            this.gvPhases.OptionsBehavior.Editable = false;
            this.gvPhases.OptionsBehavior.ReadOnly = true;
            this.gvPhases.OptionsView.ShowFooter = true;
            // 
            // gcPhaseCode
            // 
            this.gcPhaseCode.Caption = "Phase Code";
            this.gcPhaseCode.FieldName = "PHASECODE";
            this.gcPhaseCode.Name = "gcPhaseCode";
            this.gcPhaseCode.Visible = true;
            this.gcPhaseCode.VisibleIndex = 0;
            this.gcPhaseCode.Width = 270;
            // 
            // gcPhaseNumber
            // 
            this.gcPhaseNumber.AppearanceCell.Options.UseTextOptions = true;
            this.gcPhaseNumber.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcPhaseNumber.AppearanceHeader.Options.UseTextOptions = true;
            this.gcPhaseNumber.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcPhaseNumber.Caption = "Phase Number";
            this.gcPhaseNumber.FieldName = "PHASENUMBER";
            this.gcPhaseNumber.Name = "gcPhaseNumber";
            this.gcPhaseNumber.Visible = true;
            this.gcPhaseNumber.VisibleIndex = 1;
            this.gcPhaseNumber.Width = 136;
            // 
            // gcPhaseStatus
            // 
            this.gcPhaseStatus.AppearanceCell.Options.UseTextOptions = true;
            this.gcPhaseStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcPhaseStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gcPhaseStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcPhaseStatus.Caption = "Status";
            this.gcPhaseStatus.FieldName = "PHASESTATUS";
            this.gcPhaseStatus.Name = "gcPhaseStatus";
            this.gcPhaseStatus.Visible = true;
            this.gcPhaseStatus.VisibleIndex = 2;
            this.gcPhaseStatus.Width = 134;
            // 
            // gcPhaseRemarks
            // 
            this.gcPhaseRemarks.Caption = "Remarks";
            this.gcPhaseRemarks.FieldName = "PHASEDETAILS";
            this.gcPhaseRemarks.Name = "gcPhaseRemarks";
            this.gcPhaseRemarks.Visible = true;
            this.gcPhaseRemarks.VisibleIndex = 3;
            this.gcPhaseRemarks.Width = 497;
            // 
            // gcPhaseEstimatedWeight
            // 
            this.gcPhaseEstimatedWeight.AppearanceCell.Options.UseTextOptions = true;
            this.gcPhaseEstimatedWeight.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcPhaseEstimatedWeight.AppearanceHeader.Options.UseTextOptions = true;
            this.gcPhaseEstimatedWeight.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcPhaseEstimatedWeight.Caption = "Estimated Weight";
            this.gcPhaseEstimatedWeight.FieldName = "ESTIMATEDWEIGHT";
            this.gcPhaseEstimatedWeight.Name = "gcPhaseEstimatedWeight";
            this.gcPhaseEstimatedWeight.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ESTIMATEDWEIGHT", "Total Building Weight ={0:0.##}")});
            this.gcPhaseEstimatedWeight.Visible = true;
            this.gcPhaseEstimatedWeight.VisibleIndex = 4;
            this.gcPhaseEstimatedWeight.Width = 305;
            // 
            // gcBuildings
            // 
            gridLevelNode1.LevelTemplate = this.gvPhases;
            gridLevelNode1.RelationName = "Phases";
            this.gcBuildings.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1});
            this.gcBuildings.Location = new System.Drawing.Point(4, 49);
            this.gcBuildings.MainView = this.gvBuildings;
            this.gcBuildings.MenuManager = this.barManager1;
            this.gcBuildings.Name = "gcBuildings";
            this.gcBuildings.Size = new System.Drawing.Size(1547, 598);
            this.gcBuildings.TabIndex = 26;
            this.gcBuildings.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBuildings,
            this.gvPhases});
            // 
            // gvBuildings
            // 
            this.gvBuildings.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcBuildingCode,
            this.gcBuildingNumber,
            this.gcBuildingStatus,
            this.gcIdenticalBdgTo,
            this.gcRemarks,
            this.gcEstimatedWeight});
            this.gvBuildings.GridControl = this.gcBuildings;
            this.gvBuildings.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ESTIMATEDWEIGHT", null, "")});
            this.gvBuildings.Name = "gvBuildings";
            this.gvBuildings.OptionsBehavior.ReadOnly = true;
            this.gvBuildings.OptionsDetail.AllowExpandEmptyDetails = true;
            this.gvBuildings.OptionsDetail.AllowOnlyOneMasterRowExpanded = true;
            this.gvBuildings.OptionsView.ShowAutoFilterRow = true;
            this.gvBuildings.OptionsView.ShowFooter = true;
            this.gvBuildings.OptionsView.ShowGroupPanel = false;
            this.gvBuildings.MasterRowGetLevelDefaultView += new DevExpress.XtraGrid.Views.Grid.MasterRowGetLevelDefaultViewEventHandler(this.gvBuildings_MasterRowGetLevelDefaultView);
            this.gvBuildings.MasterRowGetChildList += new DevExpress.XtraGrid.Views.Grid.MasterRowGetChildListEventHandler(this.gvBuildings_MasterRowGetChildList);
            this.gvBuildings.MasterRowGetRelationName += new DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationNameEventHandler(this.gvBuildings_MasterRowGetRelationName);
            this.gvBuildings.MasterRowGetRelationCount += new DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationCountEventHandler(this.gvBuildings_MasterRowGetRelationCount);
            this.gvBuildings.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gvBuildings_PopupMenuShowing);
            this.gvBuildings.DoubleClick += new System.EventHandler(this.gvBuildings_DoubleClick);
            // 
            // gcBuildingCode
            // 
            this.gcBuildingCode.Caption = "Building Code";
            this.gcBuildingCode.FieldName = "BUILDINGCODE";
            this.gcBuildingCode.Name = "gcBuildingCode";
            this.gcBuildingCode.Visible = true;
            this.gcBuildingCode.VisibleIndex = 0;
            this.gcBuildingCode.Width = 296;
            // 
            // gcBuildingNumber
            // 
            this.gcBuildingNumber.AppearanceCell.Options.UseTextOptions = true;
            this.gcBuildingNumber.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcBuildingNumber.AppearanceHeader.Options.UseTextOptions = true;
            this.gcBuildingNumber.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcBuildingNumber.Caption = "Building Number";
            this.gcBuildingNumber.FieldName = "BUILDINGNUMBER";
            this.gcBuildingNumber.Name = "gcBuildingNumber";
            this.gcBuildingNumber.Visible = true;
            this.gcBuildingNumber.VisibleIndex = 1;
            this.gcBuildingNumber.Width = 191;
            // 
            // gcBuildingStatus
            // 
            this.gcBuildingStatus.AppearanceCell.Options.UseTextOptions = true;
            this.gcBuildingStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcBuildingStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gcBuildingStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcBuildingStatus.Caption = "Building Status";
            this.gcBuildingStatus.FieldName = "BUILDINGSTATUS";
            this.gcBuildingStatus.Name = "gcBuildingStatus";
            this.gcBuildingStatus.Width = 130;
            // 
            // gcIdenticalBdgTo
            // 
            this.gcIdenticalBdgTo.AppearanceCell.Options.UseTextOptions = true;
            this.gcIdenticalBdgTo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcIdenticalBdgTo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcIdenticalBdgTo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcIdenticalBdgTo.Caption = "Identical To Building";
            this.gcIdenticalBdgTo.FieldName = "IDENTICALTOBDGID";
            this.gcIdenticalBdgTo.Name = "gcIdenticalBdgTo";
            this.gcIdenticalBdgTo.Visible = true;
            this.gcIdenticalBdgTo.VisibleIndex = 2;
            this.gcIdenticalBdgTo.Width = 174;
            // 
            // gcRemarks
            // 
            this.gcRemarks.Caption = "Remarks";
            this.gcRemarks.FieldName = "BUILDINGDETAILS";
            this.gcRemarks.FieldNameSortGroup = "REMARKS";
            this.gcRemarks.MinWidth = 650;
            this.gcRemarks.Name = "gcRemarks";
            this.gcRemarks.Visible = true;
            this.gcRemarks.VisibleIndex = 3;
            this.gcRemarks.Width = 896;
            // 
            // gcEstimatedWeight
            // 
            this.gcEstimatedWeight.AppearanceCell.BackColor = System.Drawing.Color.Beige;
            this.gcEstimatedWeight.AppearanceCell.Options.UseBackColor = true;
            this.gcEstimatedWeight.AppearanceCell.Options.UseTextOptions = true;
            this.gcEstimatedWeight.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcEstimatedWeight.AppearanceHeader.Options.UseTextOptions = true;
            this.gcEstimatedWeight.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcEstimatedWeight.Caption = "Estimated Weight";
            this.gcEstimatedWeight.FieldName = "ESTIMATEDWEIGHT";
            this.gcEstimatedWeight.MinWidth = 280;
            this.gcEstimatedWeight.Name = "gcEstimatedWeight";
            this.gcEstimatedWeight.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ESTIMATEDWEIGHT", "Job Estimated Weight (MT) ={0:0.##}")});
            this.gcEstimatedWeight.Width = 280;
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar2,
            this.barBuilding,
            this.bar1,
            this.bar3,
            this.bar4});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.DockControls.Add(this.sabdcBuildings);
            this.barManager1.DockControls.Add(this.standaloneBarDockControl1);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.btnAdd,
            this.btnUpdate,
            this.btnSearch,
            this.btnCancel,
            this.btnDelete,
            this.btnQuit,
            this.btniAddBuilding,
            this.barButtonItem1,
            this.mnuViewPhases,
            this.btniPaymentTerm,
            this.btniAddDwgRev,
            this.btniReserveJob,
            this.btniUseReservation,
            this.barButtonItem2});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 26;
            this.barManager1.StatusBar = this.bar3;
            // 
            // bar2
            // 
            this.bar2.BarName = "Main menu";
            this.bar2.DockCol = 0;
            this.bar2.DockRow = 0;
            this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar2.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.btnAdd),
            new DevExpress.XtraBars.LinkPersistInfo(this.btnUpdate),
            new DevExpress.XtraBars.LinkPersistInfo(this.btnDelete),
            new DevExpress.XtraBars.LinkPersistInfo(this.btnSearch),
            new DevExpress.XtraBars.LinkPersistInfo(this.btnCancel),
            new DevExpress.XtraBars.LinkPersistInfo(this.btnQuit),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.barButtonItem2, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar2.OptionsBar.MultiLine = true;
            this.bar2.OptionsBar.UseWholeRow = true;
            this.bar2.Text = "Main menu";
            // 
            // btnAdd
            // 
            this.btnAdd.Caption = "Add New";
            this.btnAdd.Id = 0;
            this.btnAdd.ImageOptions.Image = global::AJM.Properties.Resources.New_16;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnAdd.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Caption = "Update";
            this.btnUpdate.Id = 1;
            this.btnUpdate.ImageOptions.Image = global::AJM.Properties.Resources.Update_16;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnUpdate.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Caption = "Delete";
            this.btnDelete.Id = 4;
            this.btnDelete.ImageOptions.Image = global::AJM.Properties.Resources.Trash_16;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnDelete.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.btnDelete.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnDelete_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Caption = "Search";
            this.btnSearch.Id = 2;
            this.btnSearch.ImageOptions.Image = global::AJM.Properties.Resources.Search_16;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnSearch.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnSearch_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Caption = "Cancel";
            this.btnCancel.Id = 3;
            this.btnCancel.ImageOptions.Image = global::AJM.Properties.Resources.Cancel_16;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnCancel.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnCancel_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Caption = "Quit";
            this.btnQuit.Id = 5;
            this.btnQuit.ImageOptions.Image = global::AJM.Properties.Resources.Quit_16;
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnQuit.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnQuit_Click);
            // 
            // barButtonItem2
            // 
            this.barButtonItem2.Caption = "View PM Eng Email";
            this.barButtonItem2.Id = 25;
            this.barButtonItem2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem2.ImageOptions.Image")));
            this.barButtonItem2.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonItem2.ImageOptions.LargeImage")));
            this.barButtonItem2.Name = "barButtonItem2";
            this.barButtonItem2.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem2_ItemClick);
            // 
            // barBuilding
            // 
            this.barBuilding.BarName = "tbBuilding";
            this.barBuilding.DockCol = 0;
            this.barBuilding.DockRow = 0;
            this.barBuilding.DockStyle = DevExpress.XtraBars.BarDockStyle.Standalone;
            this.barBuilding.FloatLocation = new System.Drawing.Point(420, 347);
            this.barBuilding.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btniAddBuilding, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.barBuilding.OptionsBar.UseWholeRow = true;
            this.barBuilding.StandaloneBarDockControl = this.sabdcBuildings;
            this.barBuilding.Text = "Building Toolbar";
            // 
            // btniAddBuilding
            // 
            this.btniAddBuilding.Caption = "Add Building";
            this.btniAddBuilding.Id = 17;
            this.btniAddBuilding.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btniAddBuilding.ImageOptions.Image")));
            this.btniAddBuilding.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btniAddBuilding.ImageOptions.LargeImage")));
            this.btniAddBuilding.Name = "btniAddBuilding";
            this.btniAddBuilding.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniAddBuilding_ItemClick);
            // 
            // sabdcBuildings
            // 
            this.sabdcBuildings.CausesValidation = false;
            this.sabdcBuildings.Location = new System.Drawing.Point(4, 4);
            this.sabdcBuildings.Manager = this.barManager1;
            this.sabdcBuildings.Name = "sabdcBuildings";
            this.sabdcBuildings.Size = new System.Drawing.Size(1547, 39);
            this.sabdcBuildings.Text = "standaloneBarDockControl2";
            // 
            // bar1
            // 
            this.bar1.BarName = "Custom 4";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Standalone;
            this.bar1.FloatLocation = new System.Drawing.Point(910, 485);
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btniPaymentTerm, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.StandaloneBarDockControl = this.standaloneBarDockControl1;
            this.bar1.Text = "Custom 4";
            // 
            // btniPaymentTerm
            // 
            this.btniPaymentTerm.Caption = "Add PaymentTerm";
            this.btniPaymentTerm.Id = 21;
            this.btniPaymentTerm.ImageOptions.Image = global::AJM.Properties.Resources.New_16;
            this.btniPaymentTerm.Name = "btniPaymentTerm";
            this.btniPaymentTerm.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniPaymentTerm_ItemClick);
            // 
            // standaloneBarDockControl1
            // 
            this.standaloneBarDockControl1.CausesValidation = false;
            this.standaloneBarDockControl1.Location = new System.Drawing.Point(447, 256);
            this.standaloneBarDockControl1.Manager = this.barManager1;
            this.standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            this.standaloneBarDockControl1.Size = new System.Drawing.Size(1083, 39);
            this.standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // bar3
            // 
            this.bar3.BarName = "Custom 5";
            this.bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.bar3.DockCol = 0;
            this.bar3.DockRow = 0;
            this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.bar3.OptionsBar.AllowQuickCustomization = false;
            this.bar3.OptionsBar.DrawDragBorder = false;
            this.bar3.OptionsBar.UseWholeRow = true;
            this.bar3.Text = "Custom 5";
            // 
            // bar4
            // 
            this.bar4.BarName = "Custom 6";
            this.bar4.DockCol = 0;
            this.bar4.DockRow = 0;
            this.bar4.DockStyle = DevExpress.XtraBars.BarDockStyle.Left;
            this.bar4.FloatLocation = new System.Drawing.Point(270, 252);
            this.bar4.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btniReserveJob, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btniUseReservation, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar4.OptionsBar.UseWholeRow = true;
            this.bar4.Text = "Custom 6";
            // 
            // btniReserveJob
            // 
            this.btniReserveJob.Caption = "Reserve JobNumber";
            this.btniReserveJob.Id = 23;
            this.btniReserveJob.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btniReserveJob.ImageOptions.Image")));
            this.btniReserveJob.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btniReserveJob.ImageOptions.LargeImage")));
            this.btniReserveJob.Name = "btniReserveJob";
            this.btniReserveJob.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniReserveJob_ItemClick);
            // 
            // btniUseReservation
            // 
            this.btniUseReservation.Caption = "Use Reservation";
            this.btniUseReservation.Id = 24;
            this.btniUseReservation.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btniUseReservation.ImageOptions.Image")));
            this.btniUseReservation.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btniUseReservation.ImageOptions.LargeImage")));
            this.btniUseReservation.Name = "btniUseReservation";
            this.btniUseReservation.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.btniUseReservation.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniUseReservation_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(1600, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 744);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(1600, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(43, 714);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1600, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 714);
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "Add Phase";
            this.barButtonItem1.Id = 18;
            this.barButtonItem1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem1.ImageOptions.Image")));
            this.barButtonItem1.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonItem1.ImageOptions.LargeImage")));
            this.barButtonItem1.Name = "barButtonItem1";
            // 
            // mnuViewPhases
            // 
            this.mnuViewPhases.Caption = "View Phases";
            this.mnuViewPhases.Id = 19;
            this.mnuViewPhases.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("mnuViewPhases.ImageOptions.Image")));
            this.mnuViewPhases.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("mnuViewPhases.ImageOptions.LargeImage")));
            this.mnuViewPhases.Name = "mnuViewPhases";
            // 
            // btniAddDwgRev
            // 
            this.btniAddDwgRev.Caption = "Add DwgRev";
            this.btniAddDwgRev.Id = 22;
            this.btniAddDwgRev.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btniAddDwgRev.ImageOptions.Image")));
            this.btniAddDwgRev.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btniAddDwgRev.ImageOptions.LargeImage")));
            this.btniAddDwgRev.Name = "btniAddDwgRev";
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.BackColor = System.Drawing.SystemColors.Window;
            this.lytBasePanel.Controls.Add(this.rdgAutoManual);
            this.lytBasePanel.Controls.Add(this.xtcJobDetails);
            this.lytBasePanel.Controls.Add(this.txtAreaCode);
            this.lytBasePanel.Controls.Add(this.txtJobCode);
            this.lytBasePanel.Controls.Add(this.txtJobRevision);
            this.lytBasePanel.Controls.Add(this.ckbIsActive);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup6,
            this.layoutControlGroup7});
            this.lytBasePanel.Location = new System.Drawing.Point(43, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1055, 314, 812, 500);
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(1557, 714);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // rdgAutoManual
            // 
            this.rdgAutoManual.Location = new System.Drawing.Point(392, 7);
            this.rdgAutoManual.MenuManager = this.barManager1;
            this.rdgAutoManual.Name = "rdgAutoManual";
            this.rdgAutoManual.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Manual", "Manual"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Auto", "Auto")});
            this.rdgAutoManual.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            this.rdgAutoManual.Size = new System.Drawing.Size(198, 26);
            this.rdgAutoManual.StyleController = this.lytBasePanel;
            this.rdgAutoManual.TabIndex = 28;
            this.rdgAutoManual.SelectedIndexChanged += new System.EventHandler(this.rdgAutoManual_SelectedIndexChanged);
            // 
            // xtcJobDetails
            // 
            this.xtcJobDetails.Appearance.Options.UseBackColor = true;
            this.xtcJobDetails.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.xtcJobDetails.BorderStylePage = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.xtcJobDetails.HeaderAutoFill = DevExpress.Utils.DefaultBoolean.False;
            this.xtcJobDetails.Location = new System.Drawing.Point(1, 39);
            this.xtcJobDetails.LookAndFeel.UseDefaultLookAndFeel = false;
            this.xtcJobDetails.Name = "xtcJobDetails";
            this.xtcJobDetails.PaintStyleName = "PropertyView";
            this.xtcJobDetails.SelectedTabPage = this.xtpJobInfo;
            this.xtcJobDetails.ShowTabHeader = DevExpress.Utils.DefaultBoolean.True;
            this.xtcJobDetails.Size = new System.Drawing.Size(1555, 674);
            this.xtcJobDetails.TabIndex = 27;
            this.xtcJobDetails.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtpJobInfo,
            this.xtpBuildingsInfo});
            this.xtcJobDetails.TabPageWidth = 120;
            this.xtcJobDetails.SelectedPageChanged += new DevExpress.XtraTab.TabPageChangedEventHandler(this.xtcJobDetails_SelectedPageChanged);
            // 
            // xtpJobInfo
            // 
            this.xtpJobInfo.Appearance.Header.BackColor = System.Drawing.SystemColors.Window;
            this.xtpJobInfo.Appearance.Header.Options.UseBackColor = true;
            this.xtpJobInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.xtpJobInfo.Controls.Add(this.layoutControl2);
            this.xtpJobInfo.Name = "xtpJobInfo";
            this.xtpJobInfo.Size = new System.Drawing.Size(1555, 651);
            this.xtpJobInfo.Text = "Job Info";
            // 
            // layoutControl2
            // 
            this.layoutControl2.Controls.Add(this.txtBRFRev);
            this.layoutControl2.Controls.Add(this.dtpBRFDate);
            this.layoutControl2.Controls.Add(this.txtPaymentRcvdPercntage);
            this.layoutControl2.Controls.Add(this.dtpEngDeadLineDate);
            this.layoutControl2.Controls.Add(this.dtpFabCompDdlnDate);
            this.layoutControl2.Controls.Add(this.dtpLDSAsPerPC);
            this.layoutControl2.Controls.Add(this.dtpSBOSheetETADt);
            this.layoutControl2.Controls.Add(this.dtpSBOSheetPRRaisedDt);
            this.layoutControl2.Controls.Add(this.dtpTriggerDate);
            this.layoutControl2.Controls.Add(this.txtContSignToOFA);
            this.layoutControl2.Controls.Add(this.txtContSignToSIC);
            this.layoutControl2.Controls.Add(this.txtDICtoFIC);
            this.layoutControl2.Controls.Add(this.txtDIPtoDIC);
            this.layoutControl2.Controls.Add(this.txtContSignToFIC);
            this.layoutControl2.Controls.Add(this.txtInquiryType);
            this.layoutControl2.Controls.Add(this.txtContApprDdlnWeeks);
            this.layoutControl2.Controls.Add(this.dtpContApprDdlnDate);
            this.layoutControl2.Controls.Add(this.dtpPOSignedDate);
            this.layoutControl2.Controls.Add(this.txtManualJobNumber);
            this.layoutControl2.Controls.Add(this.txtSumOfPymntReceived);
            this.layoutControl2.Controls.Add(this.dtpCycleEndDate);
            this.layoutControl2.Controls.Add(this.dtpCycleStartDate);
            this.layoutControl2.Controls.Add(this.gcWeightsSummary);
            this.layoutControl2.Controls.Add(this.txtDeliveryWeeks);
            this.layoutControl2.Controls.Add(this.ckbInspectionRequired);
            this.layoutControl2.Controls.Add(this.ckbPanaltyApplicable);
            this.layoutControl2.Controls.Add(this.ckbSpecialPaintReqd);
            this.layoutControl2.Controls.Add(this.txtPanaltyNotes);
            this.layoutControl2.Controls.Add(this.txtSheetColor);
            this.layoutControl2.Controls.Add(this.txtInspectionNotes);
            this.layoutControl2.Controls.Add(this.txtSteelColor);
            this.layoutControl2.Controls.Add(this.txtSpecialPaintNotes);
            this.layoutControl2.Controls.Add(this.txtHOQRev);
            this.layoutControl2.Controls.Add(this.gcPaymentTerms);
            this.layoutControl2.Controls.Add(this.txtProjCurrencyRate);
            this.layoutControl2.Controls.Add(this.txtProjectFunctionalValue);
            this.layoutControl2.Controls.Add(this.txtProjectValue);
            this.layoutControl2.Controls.Add(this.gcSubContractPaymnts);
            this.layoutControl2.Controls.Add(this.txtPayerNotes);
            this.layoutControl2.Controls.Add(this.ckbIsDeclarationReceived);
            this.layoutControl2.Controls.Add(this.txtAlternatePayerName);
            this.layoutControl2.Controls.Add(this.txtCustTRNNo);
            this.layoutControl2.Controls.Add(this.txtCustContactNo);
            this.layoutControl2.Controls.Add(this.txtCustCountry);
            this.layoutControl2.Controls.Add(this.txtCustEmirate);
            this.layoutControl2.Controls.Add(this.txtCustFlatNo);
            this.layoutControl2.Controls.Add(this.txtCustOfficeTitle);
            this.layoutControl2.Controls.Add(this.txtCustStreetAddress);
            this.layoutControl2.Controls.Add(this.ldtCustomer);
            this.layoutControl2.Controls.Add(this.standaloneBarDockControl1);
            this.layoutControl2.Controls.Add(this.dtpJobEnteredDate);
            this.layoutControl2.Controls.Add(this.txtJobPrefix);
            this.layoutControl2.Controls.Add(this.txtRemarks);
            this.layoutControl2.Controls.Add(this.cmbJobOrderType);
            this.layoutControl2.Controls.Add(this.ldtFREIGHTMODE);
            this.layoutControl2.Controls.Add(this.dtpUpdatedDate);
            this.layoutControl2.Controls.Add(this.txtCreatedBy);
            this.layoutControl2.Controls.Add(this.dtpCreatedDate);
            this.layoutControl2.Controls.Add(this.txtUpdatedBy);
            this.layoutControl2.Controls.Add(this.cmbProjectType);
            this.layoutControl2.Controls.Add(this.ldtProjCurrency);
            this.layoutControl2.Controls.Add(this.ldtHOQCode);
            this.layoutControl2.Controls.Add(this.txtEstimationNotes);
            this.layoutControl2.Controls.Add(this.dtpContractLapseDate);
            this.layoutControl2.Controls.Add(this.txtProjectName);
            this.layoutControl2.Controls.Add(this.ldtProjectEngineer);
            this.layoutControl2.Controls.Add(this.ldtSalesEngineer);
            this.layoutControl2.Controls.Add(this.ldtSalesOffice);
            this.layoutControl2.Controls.Add(this.ldtRegionalOffice);
            this.layoutControl2.Controls.Add(this.dtpFabricationDdlnDate);
            this.layoutControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl2.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup11,
            this.layoutControlGroup14,
            this.layoutControlGroup18});
            this.layoutControl2.Location = new System.Drawing.Point(0, 0);
            this.layoutControl2.Name = "layoutControl2";
            this.layoutControl2.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(493, 653, 812, 500);
            this.layoutControl2.Root = this.layoutControlGroup2;
            this.layoutControl2.Size = new System.Drawing.Size(1555, 651);
            this.layoutControl2.TabIndex = 1;
            this.layoutControl2.Text = "layoutControl2";
            // 
            // txtBRFRev
            // 
            this.txtBRFRev.Location = new System.Drawing.Point(1007, 111);
            this.txtBRFRev.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBRFRev.Name = "txtBRFRev";
            this.txtBRFRev.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtBRFRev.Properties.Appearance.Options.UseFont = true;
            this.txtBRFRev.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtBRFRev.Size = new System.Drawing.Size(196, 24);
            this.txtBRFRev.StyleController = this.layoutControl2;
            this.txtBRFRev.TabIndex = 105;
            // 
            // dtpBRFDate
            // 
            this.dtpBRFDate.EditValue = null;
            this.dtpBRFDate.Location = new System.Drawing.Point(1335, 111);
            this.dtpBRFDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpBRFDate.Name = "dtpBRFDate";
            this.dtpBRFDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpBRFDate.Properties.Appearance.Options.UseFont = true;
            this.dtpBRFDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpBRFDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpBRFDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpBRFDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpBRFDate.Size = new System.Drawing.Size(199, 24);
            this.dtpBRFDate.StyleController = this.layoutControl2;
            this.dtpBRFDate.TabIndex = 104;
            // 
            // txtPaymentRcvdPercntage
            // 
            this.txtPaymentRcvdPercntage.Location = new System.Drawing.Point(977, 195);
            this.txtPaymentRcvdPercntage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPaymentRcvdPercntage.Name = "txtPaymentRcvdPercntage";
            this.txtPaymentRcvdPercntage.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtPaymentRcvdPercntage.Properties.Appearance.Options.UseFont = true;
            this.txtPaymentRcvdPercntage.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtPaymentRcvdPercntage.Size = new System.Drawing.Size(553, 24);
            this.txtPaymentRcvdPercntage.StyleController = this.layoutControl2;
            this.txtPaymentRcvdPercntage.TabIndex = 102;
            // 
            // dtpEngDeadLineDate
            // 
            this.dtpEngDeadLineDate.EditValue = null;
            this.dtpEngDeadLineDate.Location = new System.Drawing.Point(1007, 201);
            this.dtpEngDeadLineDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpEngDeadLineDate.Name = "dtpEngDeadLineDate";
            this.dtpEngDeadLineDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpEngDeadLineDate.Properties.Appearance.Options.UseFont = true;
            this.dtpEngDeadLineDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpEngDeadLineDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpEngDeadLineDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpEngDeadLineDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpEngDeadLineDate.Size = new System.Drawing.Size(198, 24);
            this.dtpEngDeadLineDate.StyleController = this.layoutControl2;
            this.dtpEngDeadLineDate.TabIndex = 96;
            // 
            // dtpFabCompDdlnDate
            // 
            this.dtpFabCompDdlnDate.EditValue = null;
            this.dtpFabCompDdlnDate.Location = new System.Drawing.Point(554, 615);
            this.dtpFabCompDdlnDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpFabCompDdlnDate.Name = "dtpFabCompDdlnDate";
            this.dtpFabCompDdlnDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpFabCompDdlnDate.Properties.Appearance.Options.UseFont = true;
            this.dtpFabCompDdlnDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpFabCompDdlnDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpFabCompDdlnDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpFabCompDdlnDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpFabCompDdlnDate.Size = new System.Drawing.Size(995, 24);
            this.dtpFabCompDdlnDate.StyleController = this.layoutControl2;
            this.dtpFabCompDdlnDate.TabIndex = 97;
            // 
            // dtpLDSAsPerPC
            // 
            this.dtpLDSAsPerPC.EditValue = null;
            this.dtpLDSAsPerPC.Location = new System.Drawing.Point(1337, 291);
            this.dtpLDSAsPerPC.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpLDSAsPerPC.Name = "dtpLDSAsPerPC";
            this.dtpLDSAsPerPC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpLDSAsPerPC.Properties.Appearance.Options.UseFont = true;
            this.dtpLDSAsPerPC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpLDSAsPerPC.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpLDSAsPerPC.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpLDSAsPerPC.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpLDSAsPerPC.Size = new System.Drawing.Size(197, 24);
            this.dtpLDSAsPerPC.StyleController = this.layoutControl2;
            this.dtpLDSAsPerPC.TabIndex = 98;
            // 
            // dtpSBOSheetETADt
            // 
            this.dtpSBOSheetETADt.EditValue = null;
            this.dtpSBOSheetETADt.Location = new System.Drawing.Point(1007, 141);
            this.dtpSBOSheetETADt.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpSBOSheetETADt.Name = "dtpSBOSheetETADt";
            this.dtpSBOSheetETADt.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpSBOSheetETADt.Properties.Appearance.Options.UseFont = true;
            this.dtpSBOSheetETADt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpSBOSheetETADt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpSBOSheetETADt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpSBOSheetETADt.Size = new System.Drawing.Size(196, 24);
            this.dtpSBOSheetETADt.StyleController = this.layoutControl2;
            this.dtpSBOSheetETADt.TabIndex = 99;
            // 
            // dtpSBOSheetPRRaisedDt
            // 
            this.dtpSBOSheetPRRaisedDt.EditValue = null;
            this.dtpSBOSheetPRRaisedDt.Location = new System.Drawing.Point(1335, 141);
            this.dtpSBOSheetPRRaisedDt.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpSBOSheetPRRaisedDt.Name = "dtpSBOSheetPRRaisedDt";
            this.dtpSBOSheetPRRaisedDt.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpSBOSheetPRRaisedDt.Properties.Appearance.Options.UseFont = true;
            this.dtpSBOSheetPRRaisedDt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpSBOSheetPRRaisedDt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpSBOSheetPRRaisedDt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpSBOSheetPRRaisedDt.Size = new System.Drawing.Size(199, 24);
            this.dtpSBOSheetPRRaisedDt.StyleController = this.layoutControl2;
            this.dtpSBOSheetPRRaisedDt.TabIndex = 100;
            // 
            // dtpTriggerDate
            // 
            this.dtpTriggerDate.EditValue = null;
            this.dtpTriggerDate.Location = new System.Drawing.Point(1007, 231);
            this.dtpTriggerDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpTriggerDate.Name = "dtpTriggerDate";
            this.dtpTriggerDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpTriggerDate.Properties.Appearance.Options.UseFont = true;
            this.dtpTriggerDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpTriggerDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpTriggerDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpTriggerDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpTriggerDate.Size = new System.Drawing.Size(198, 24);
            this.dtpTriggerDate.StyleController = this.layoutControl2;
            this.dtpTriggerDate.TabIndex = 101;
            this.dtpTriggerDate.EditValueChanged += new System.EventHandler(this.dtpTriggerDate_EditValueChanged);
            // 
            // txtContSignToOFA
            // 
            this.txtContSignToOFA.Location = new System.Drawing.Point(598, 351);
            this.txtContSignToOFA.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtContSignToOFA.Name = "txtContSignToOFA";
            this.txtContSignToOFA.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtContSignToOFA.Properties.Appearance.Options.UseFont = true;
            this.txtContSignToOFA.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtContSignToOFA.Size = new System.Drawing.Size(84, 24);
            this.txtContSignToOFA.StyleController = this.layoutControl2;
            this.txtContSignToOFA.TabIndex = 92;
            // 
            // txtContSignToSIC
            // 
            this.txtContSignToSIC.Location = new System.Drawing.Point(1007, 351);
            this.txtContSignToSIC.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtContSignToSIC.Name = "txtContSignToSIC";
            this.txtContSignToSIC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtContSignToSIC.Properties.Appearance.Options.UseFont = true;
            this.txtContSignToSIC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtContSignToSIC.Size = new System.Drawing.Size(84, 24);
            this.txtContSignToSIC.StyleController = this.layoutControl2;
            this.txtContSignToSIC.TabIndex = 93;
            // 
            // txtDICtoFIC
            // 
            this.txtDICtoFIC.Location = new System.Drawing.Point(1461, 351);
            this.txtDICtoFIC.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDICtoFIC.Name = "txtDICtoFIC";
            this.txtDICtoFIC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtDICtoFIC.Properties.Appearance.Options.UseFont = true;
            this.txtDICtoFIC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtDICtoFIC.Size = new System.Drawing.Size(73, 24);
            this.txtDICtoFIC.StyleController = this.layoutControl2;
            this.txtDICtoFIC.TabIndex = 94;
            // 
            // txtDIPtoDIC
            // 
            this.txtDIPtoDIC.Location = new System.Drawing.Point(1223, 351);
            this.txtDIPtoDIC.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDIPtoDIC.Name = "txtDIPtoDIC";
            this.txtDIPtoDIC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtDIPtoDIC.Properties.Appearance.Options.UseFont = true;
            this.txtDIPtoDIC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtDIPtoDIC.Size = new System.Drawing.Size(106, 24);
            this.txtDIPtoDIC.StyleController = this.layoutControl2;
            this.txtDIPtoDIC.TabIndex = 95;
            // 
            // txtContSignToFIC
            // 
            this.txtContSignToFIC.Location = new System.Drawing.Point(778, 351);
            this.txtContSignToFIC.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtContSignToFIC.Name = "txtContSignToFIC";
            this.txtContSignToFIC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtContSignToFIC.Properties.Appearance.Options.UseFont = true;
            this.txtContSignToFIC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtContSignToFIC.Size = new System.Drawing.Size(97, 24);
            this.txtContSignToFIC.StyleController = this.layoutControl2;
            this.txtContSignToFIC.TabIndex = 91;
            // 
            // txtInquiryType
            // 
            this.txtInquiryType.Location = new System.Drawing.Point(366, 125);
            this.txtInquiryType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtInquiryType.MaximumSize = new System.Drawing.Size(80, 0);
            this.txtInquiryType.MinimumSize = new System.Drawing.Size(40, 0);
            this.txtInquiryType.Name = "txtInquiryType";
            this.txtInquiryType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtInquiryType.Properties.Appearance.Options.UseFont = true;
            this.txtInquiryType.Properties.Appearance.Options.UseTextOptions = true;
            this.txtInquiryType.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtInquiryType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtInquiryType.Size = new System.Drawing.Size(50, 24);
            this.txtInquiryType.StyleController = this.layoutControl2;
            this.txtInquiryType.TabIndex = 84;
            // 
            // txtContApprDdlnWeeks
            // 
            this.txtContApprDdlnWeeks.Location = new System.Drawing.Point(1337, 171);
            this.txtContApprDdlnWeeks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtContApprDdlnWeeks.Name = "txtContApprDdlnWeeks";
            this.txtContApprDdlnWeeks.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtContApprDdlnWeeks.Properties.Appearance.Options.UseFont = true;
            this.txtContApprDdlnWeeks.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtContApprDdlnWeeks.Size = new System.Drawing.Size(197, 24);
            this.txtContApprDdlnWeeks.StyleController = this.layoutControl2;
            this.txtContApprDdlnWeeks.TabIndex = 82;
            // 
            // dtpContApprDdlnDate
            // 
            this.dtpContApprDdlnDate.EditValue = null;
            this.dtpContApprDdlnDate.Location = new System.Drawing.Point(1337, 201);
            this.dtpContApprDdlnDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpContApprDdlnDate.Name = "dtpContApprDdlnDate";
            this.dtpContApprDdlnDate.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.dtpContApprDdlnDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpContApprDdlnDate.Properties.Appearance.Options.UseFont = true;
            this.dtpContApprDdlnDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpContApprDdlnDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpContApprDdlnDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpContApprDdlnDate.Properties.DisplayFormat.FormatString = "";
            this.dtpContApprDdlnDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpContApprDdlnDate.Properties.EditFormat.FormatString = "";
            this.dtpContApprDdlnDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpContApprDdlnDate.Properties.Mask.EditMask = "";
            this.dtpContApprDdlnDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dtpContApprDdlnDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpContApprDdlnDate.Size = new System.Drawing.Size(197, 24);
            this.dtpContApprDdlnDate.StyleController = this.layoutControl2;
            this.dtpContApprDdlnDate.TabIndex = 79;
            // 
            // dtpPOSignedDate
            // 
            this.dtpPOSignedDate.EditValue = null;
            this.dtpPOSignedDate.Location = new System.Drawing.Point(1007, 171);
            this.dtpPOSignedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpPOSignedDate.Name = "dtpPOSignedDate";
            this.dtpPOSignedDate.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.dtpPOSignedDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpPOSignedDate.Properties.Appearance.Options.UseFont = true;
            this.dtpPOSignedDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpPOSignedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpPOSignedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpPOSignedDate.Properties.DisplayFormat.FormatString = "";
            this.dtpPOSignedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpPOSignedDate.Properties.EditFormat.FormatString = "";
            this.dtpPOSignedDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpPOSignedDate.Properties.Mask.EditMask = "";
            this.dtpPOSignedDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dtpPOSignedDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpPOSignedDate.Size = new System.Drawing.Size(198, 24);
            this.dtpPOSignedDate.StyleController = this.layoutControl2;
            this.dtpPOSignedDate.TabIndex = 78;
            this.dtpPOSignedDate.EditValueChanged += new System.EventHandler(this.dtpPOSignedDate_EditValueChanged);
            // 
            // txtManualJobNumber
            // 
            this.txtManualJobNumber.EditValue = "";
            this.txtManualJobNumber.Location = new System.Drawing.Point(372, 6);
            this.txtManualJobNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtManualJobNumber.MaximumSize = new System.Drawing.Size(50, 0);
            this.txtManualJobNumber.MinimumSize = new System.Drawing.Size(20, 0);
            this.txtManualJobNumber.Name = "txtManualJobNumber";
            this.txtManualJobNumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtManualJobNumber.Properties.Appearance.Options.UseFont = true;
            this.txtManualJobNumber.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtManualJobNumber.Properties.Mask.EditMask = "[0-9]{4}";
            this.txtManualJobNumber.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.txtManualJobNumber.Properties.MaxLength = 4;
            this.txtManualJobNumber.Size = new System.Drawing.Size(50, 24);
            this.txtManualJobNumber.StyleController = this.layoutControl2;
            this.txtManualJobNumber.TabIndex = 76;
            this.txtManualJobNumber.EditValueChanged += new System.EventHandler(this.txtManualJobNumber_EditValueChanged);
            this.txtManualJobNumber.Validating += new System.ComponentModel.CancelEventHandler(this.txtManualJobNumber_Validating);
            // 
            // txtSumOfPymntReceived
            // 
            this.txtSumOfPymntReceived.EditValue = "";
            this.txtSumOfPymntReceived.Location = new System.Drawing.Point(573, 195);
            this.txtSumOfPymntReceived.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSumOfPymntReceived.Name = "txtSumOfPymntReceived";
            this.txtSumOfPymntReceived.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtSumOfPymntReceived.Properties.Appearance.Options.UseFont = true;
            this.txtSumOfPymntReceived.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtSumOfPymntReceived.Size = new System.Drawing.Size(272, 24);
            this.txtSumOfPymntReceived.StyleController = this.layoutControl2;
            this.txtSumOfPymntReceived.TabIndex = 74;
            // 
            // dtpCycleEndDate
            // 
            this.dtpCycleEndDate.EditValue = null;
            this.dtpCycleEndDate.Location = new System.Drawing.Point(1337, 321);
            this.dtpCycleEndDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCycleEndDate.Name = "dtpCycleEndDate";
            this.dtpCycleEndDate.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.dtpCycleEndDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpCycleEndDate.Properties.Appearance.Options.UseFont = true;
            this.dtpCycleEndDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpCycleEndDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCycleEndDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCycleEndDate.Properties.DisplayFormat.FormatString = "";
            this.dtpCycleEndDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpCycleEndDate.Properties.EditFormat.FormatString = "";
            this.dtpCycleEndDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpCycleEndDate.Properties.Mask.EditMask = "";
            this.dtpCycleEndDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dtpCycleEndDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpCycleEndDate.Size = new System.Drawing.Size(197, 24);
            this.dtpCycleEndDate.StyleController = this.layoutControl2;
            this.dtpCycleEndDate.TabIndex = 72;
            // 
            // dtpCycleStartDate
            // 
            this.dtpCycleStartDate.EditValue = null;
            this.dtpCycleStartDate.Location = new System.Drawing.Point(1007, 321);
            this.dtpCycleStartDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCycleStartDate.Name = "dtpCycleStartDate";
            this.dtpCycleStartDate.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.dtpCycleStartDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpCycleStartDate.Properties.Appearance.Options.UseFont = true;
            this.dtpCycleStartDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpCycleStartDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCycleStartDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCycleStartDate.Properties.DisplayFormat.FormatString = "";
            this.dtpCycleStartDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpCycleStartDate.Properties.EditFormat.FormatString = "";
            this.dtpCycleStartDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpCycleStartDate.Properties.Mask.EditMask = "";
            this.dtpCycleStartDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dtpCycleStartDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpCycleStartDate.Size = new System.Drawing.Size(198, 24);
            this.dtpCycleStartDate.StyleController = this.layoutControl2;
            this.dtpCycleStartDate.TabIndex = 71;
            // 
            // gcWeightsSummary
            // 
            this.gcWeightsSummary.Location = new System.Drawing.Point(443, 108);
            this.gcWeightsSummary.MainView = this.gvWeightsSummary;
            this.gcWeightsSummary.MenuManager = this.barManager1;
            this.gcWeightsSummary.Name = "gcWeightsSummary";
            this.gcWeightsSummary.Size = new System.Drawing.Size(1091, 486);
            this.gcWeightsSummary.TabIndex = 67;
            this.gcWeightsSummary.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvWeightsSummary});
            // 
            // gvWeightsSummary
            // 
            this.gvWeightsSummary.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gclmnBuildingCode,
            this.gclmnWS_Phase,
            this.colPhaseDescription,
            this.gclmnFinanceStatus,
            this.gclmnPhaseStatus,
            this.gclmnReqSts,
            this.gclmnRequestNo,
            this.gclmnEstWt,
            this.gclmnBomWt,
            this.gclmnShippedWt,
            this.gdmnMfgUnitCode});
            this.gvWeightsSummary.GridControl = this.gcWeightsSummary;
            this.gvWeightsSummary.GroupCount = 1;
            this.gvWeightsSummary.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BOMWEIGHT", this.gclmnBomWt, "(BOM Wt={0:0.##})"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ESTIMATEDWEIGHT", this.gclmnEstWt, "(Est Wt={0:0.##})"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SHIPPEDWEIGHT", this.gclmnShippedWt, "(Shp Wt={0:0.##})")});
            this.gvWeightsSummary.Name = "gvWeightsSummary";
            this.gvWeightsSummary.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvWeightsSummary.OptionsBehavior.Editable = false;
            this.gvWeightsSummary.OptionsBehavior.ReadOnly = true;
            this.gvWeightsSummary.OptionsView.ShowFooter = true;
            this.gvWeightsSummary.OptionsView.ShowGroupPanel = false;
            this.gvWeightsSummary.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.gclmnBuildingCode, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gvWeightsSummary.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gvWeightsSummary_PopupMenuShowing);
            // 
            // gclmnBuildingCode
            // 
            this.gclmnBuildingCode.Caption = "Building Code";
            this.gclmnBuildingCode.FieldName = "BUILDINGCODE";
            this.gclmnBuildingCode.Name = "gclmnBuildingCode";
            this.gclmnBuildingCode.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BUILDINGCODE", "SUM={0:0.##}")});
            this.gclmnBuildingCode.Visible = true;
            this.gclmnBuildingCode.VisibleIndex = 0;
            this.gclmnBuildingCode.Width = 105;
            // 
            // gclmnWS_Phase
            // 
            this.gclmnWS_Phase.Caption = "Phase Code";
            this.gclmnWS_Phase.FieldName = "PHASECODE";
            this.gclmnWS_Phase.Name = "gclmnWS_Phase";
            this.gclmnWS_Phase.OptionsColumn.FixedWidth = true;
            this.gclmnWS_Phase.Visible = true;
            this.gclmnWS_Phase.VisibleIndex = 0;
            this.gclmnWS_Phase.Width = 155;
            // 
            // colPhaseDescription
            // 
            this.colPhaseDescription.Caption = "Phase Description";
            this.colPhaseDescription.FieldName = "PHASEDESCRIPTION";
            this.colPhaseDescription.Name = "colPhaseDescription";
            this.colPhaseDescription.Visible = true;
            this.colPhaseDescription.VisibleIndex = 1;
            this.colPhaseDescription.Width = 318;
            // 
            // gclmnFinanceStatus
            // 
            this.gclmnFinanceStatus.Caption = "Finance Status";
            this.gclmnFinanceStatus.FieldName = "FINANCESTATUS";
            this.gclmnFinanceStatus.Name = "gclmnFinanceStatus";
            this.gclmnFinanceStatus.Visible = true;
            this.gclmnFinanceStatus.VisibleIndex = 3;
            this.gclmnFinanceStatus.Width = 115;
            // 
            // gclmnPhaseStatus
            // 
            this.gclmnPhaseStatus.Caption = "PhaseStatus";
            this.gclmnPhaseStatus.FieldName = "PHASESTATUS";
            this.gclmnPhaseStatus.Name = "gclmnPhaseStatus";
            this.gclmnPhaseStatus.Visible = true;
            this.gclmnPhaseStatus.VisibleIndex = 2;
            this.gclmnPhaseStatus.Width = 88;
            // 
            // gclmnReqSts
            // 
            this.gclmnReqSts.Caption = "Request Status";
            this.gclmnReqSts.FieldName = "CURRENTAPPROVALSTATUS";
            this.gclmnReqSts.Name = "gclmnReqSts";
            this.gclmnReqSts.Visible = true;
            this.gclmnReqSts.VisibleIndex = 4;
            this.gclmnReqSts.Width = 114;
            // 
            // gclmnRequestNo
            // 
            this.gclmnRequestNo.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnRequestNo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnRequestNo.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnRequestNo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnRequestNo.Caption = "Req Number";
            this.gclmnRequestNo.FieldName = "REQUESTID";
            this.gclmnRequestNo.Name = "gclmnRequestNo";
            this.gclmnRequestNo.Visible = true;
            this.gclmnRequestNo.VisibleIndex = 5;
            this.gclmnRequestNo.Width = 167;
            // 
            // gclmnEstWt
            // 
            this.gclmnEstWt.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnEstWt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnEstWt.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnEstWt.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnEstWt.Caption = "Est Weight";
            this.gclmnEstWt.FieldName = "ESTIMATEDWEIGHT";
            this.gclmnEstWt.Name = "gclmnEstWt";
            this.gclmnEstWt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ESTIMATEDWEIGHT", "SUM={0:0.##}")});
            this.gclmnEstWt.Visible = true;
            this.gclmnEstWt.VisibleIndex = 7;
            this.gclmnEstWt.Width = 144;
            // 
            // gclmnBomWt
            // 
            this.gclmnBomWt.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnBomWt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnBomWt.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnBomWt.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnBomWt.Caption = "BOM Weight";
            this.gclmnBomWt.FieldName = "BOMWEIGHT";
            this.gclmnBomWt.Name = "gclmnBomWt";
            this.gclmnBomWt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BOMWEIGHT", "SUM={0:0.##}")});
            this.gclmnBomWt.Visible = true;
            this.gclmnBomWt.VisibleIndex = 8;
            this.gclmnBomWt.Width = 178;
            // 
            // gclmnShippedWt
            // 
            this.gclmnShippedWt.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnShippedWt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnShippedWt.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnShippedWt.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnShippedWt.Caption = "Shipped Weight";
            this.gclmnShippedWt.FieldName = "SHIPPEDWEIGHT";
            this.gclmnShippedWt.Name = "gclmnShippedWt";
            this.gclmnShippedWt.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SHIPPEDWEIGHT", "SUM={0:0.##}")});
            this.gclmnShippedWt.Visible = true;
            this.gclmnShippedWt.VisibleIndex = 9;
            this.gclmnShippedWt.Width = 156;
            // 
            // gdmnMfgUnitCode
            // 
            this.gdmnMfgUnitCode.AppearanceCell.Options.UseTextOptions = true;
            this.gdmnMfgUnitCode.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdmnMfgUnitCode.AppearanceHeader.Options.UseTextOptions = true;
            this.gdmnMfgUnitCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdmnMfgUnitCode.Caption = "Manufactured In";
            this.gdmnMfgUnitCode.FieldName = "MFGUNITCODE";
            this.gdmnMfgUnitCode.Name = "gdmnMfgUnitCode";
            this.gdmnMfgUnitCode.Visible = true;
            this.gdmnMfgUnitCode.VisibleIndex = 6;
            this.gdmnMfgUnitCode.Width = 122;
            // 
            // txtDeliveryWeeks
            // 
            this.txtDeliveryWeeks.Location = new System.Drawing.Point(1337, 231);
            this.txtDeliveryWeeks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDeliveryWeeks.Name = "txtDeliveryWeeks";
            this.txtDeliveryWeeks.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtDeliveryWeeks.Properties.Appearance.Options.UseFont = true;
            this.txtDeliveryWeeks.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtDeliveryWeeks.Size = new System.Drawing.Size(197, 24);
            this.txtDeliveryWeeks.StyleController = this.layoutControl2;
            this.txtDeliveryWeeks.TabIndex = 61;
            // 
            // ckbInspectionRequired
            // 
            this.ckbInspectionRequired.Location = new System.Drawing.Point(443, 111);
            this.ckbInspectionRequired.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbInspectionRequired.Name = "ckbInspectionRequired";
            this.ckbInspectionRequired.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ckbInspectionRequired.Properties.Appearance.Options.UseFont = true;
            this.ckbInspectionRequired.Properties.Caption = "";
            this.ckbInspectionRequired.Size = new System.Drawing.Size(23, 19);
            this.ckbInspectionRequired.StyleController = this.layoutControl2;
            this.ckbInspectionRequired.TabIndex = 60;
            // 
            // ckbPanaltyApplicable
            // 
            this.ckbPanaltyApplicable.AutoSizeInLayoutControl = true;
            this.ckbPanaltyApplicable.Location = new System.Drawing.Point(443, 291);
            this.ckbPanaltyApplicable.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbPanaltyApplicable.Name = "ckbPanaltyApplicable";
            this.ckbPanaltyApplicable.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ckbPanaltyApplicable.Properties.Appearance.Options.UseFont = true;
            this.ckbPanaltyApplicable.Properties.Caption = "";
            this.ckbPanaltyApplicable.Size = new System.Drawing.Size(23, 19);
            this.ckbPanaltyApplicable.StyleController = this.layoutControl2;
            this.ckbPanaltyApplicable.TabIndex = 59;
            // 
            // ckbSpecialPaintReqd
            // 
            this.ckbSpecialPaintReqd.Location = new System.Drawing.Point(443, 171);
            this.ckbSpecialPaintReqd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbSpecialPaintReqd.Name = "ckbSpecialPaintReqd";
            this.ckbSpecialPaintReqd.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ckbSpecialPaintReqd.Properties.Appearance.Options.UseFont = true;
            this.ckbSpecialPaintReqd.Properties.Caption = "";
            this.ckbSpecialPaintReqd.Size = new System.Drawing.Size(23, 19);
            this.ckbSpecialPaintReqd.StyleController = this.layoutControl2;
            this.ckbSpecialPaintReqd.TabIndex = 29;
            // 
            // txtPanaltyNotes
            // 
            this.txtPanaltyNotes.Location = new System.Drawing.Point(598, 291);
            this.txtPanaltyNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPanaltyNotes.Name = "txtPanaltyNotes";
            this.txtPanaltyNotes.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtPanaltyNotes.Properties.Appearance.Options.UseFont = true;
            this.txtPanaltyNotes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtPanaltyNotes.Size = new System.Drawing.Size(277, 54);
            this.txtPanaltyNotes.StyleController = this.layoutControl2;
            this.txtPanaltyNotes.TabIndex = 58;
            // 
            // txtSheetColor
            // 
            this.txtSheetColor.Location = new System.Drawing.Point(961, 404);
            this.txtSheetColor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSheetColor.Name = "txtSheetColor";
            this.txtSheetColor.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtSheetColor.Properties.Appearance.Options.UseFont = true;
            this.txtSheetColor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtSheetColor.Size = new System.Drawing.Size(573, 190);
            this.txtSheetColor.StyleController = this.layoutControl2;
            this.txtSheetColor.TabIndex = 57;
            // 
            // txtInspectionNotes
            // 
            this.txtInspectionNotes.Location = new System.Drawing.Point(598, 111);
            this.txtInspectionNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtInspectionNotes.Name = "txtInspectionNotes";
            this.txtInspectionNotes.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtInspectionNotes.Properties.Appearance.Options.UseFont = true;
            this.txtInspectionNotes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtInspectionNotes.Size = new System.Drawing.Size(277, 54);
            this.txtInspectionNotes.StyleController = this.layoutControl2;
            this.txtInspectionNotes.TabIndex = 56;
            // 
            // txtSteelColor
            // 
            this.txtSteelColor.Location = new System.Drawing.Point(443, 404);
            this.txtSteelColor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSteelColor.Name = "txtSteelColor";
            this.txtSteelColor.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtSteelColor.Properties.Appearance.Options.UseFont = true;
            this.txtSteelColor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtSteelColor.Size = new System.Drawing.Size(512, 190);
            this.txtSteelColor.StyleController = this.layoutControl2;
            this.txtSteelColor.TabIndex = 55;
            // 
            // txtSpecialPaintNotes
            // 
            this.txtSpecialPaintNotes.Location = new System.Drawing.Point(598, 171);
            this.txtSpecialPaintNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSpecialPaintNotes.Name = "txtSpecialPaintNotes";
            this.txtSpecialPaintNotes.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtSpecialPaintNotes.Properties.Appearance.Options.UseFont = true;
            this.txtSpecialPaintNotes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtSpecialPaintNotes.Size = new System.Drawing.Size(277, 114);
            this.txtSpecialPaintNotes.StyleController = this.layoutControl2;
            this.txtSpecialPaintNotes.TabIndex = 54;
            // 
            // txtHOQRev
            // 
            this.txtHOQRev.Location = new System.Drawing.Point(366, 95);
            this.txtHOQRev.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtHOQRev.MaximumSize = new System.Drawing.Size(60, 0);
            this.txtHOQRev.MinimumSize = new System.Drawing.Size(40, 0);
            this.txtHOQRev.Name = "txtHOQRev";
            this.txtHOQRev.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtHOQRev.Properties.Appearance.Options.UseFont = true;
            this.txtHOQRev.Properties.Appearance.Options.UseTextOptions = true;
            this.txtHOQRev.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtHOQRev.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtHOQRev.Size = new System.Drawing.Size(50, 24);
            this.txtHOQRev.StyleController = this.layoutControl2;
            this.txtHOQRev.TabIndex = 52;
            // 
            // gcPaymentTerms
            // 
            this.gcPaymentTerms.Location = new System.Drawing.Point(447, 301);
            this.gcPaymentTerms.MainView = this.gvPaymentTerms;
            this.gcPaymentTerms.MenuManager = this.barManager1;
            this.gcPaymentTerms.Name = "gcPaymentTerms";
            this.gcPaymentTerms.Size = new System.Drawing.Size(1083, 289);
            this.gcPaymentTerms.TabIndex = 49;
            this.gcPaymentTerms.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPaymentTerms});
            // 
            // gvPaymentTerms
            // 
            this.gvPaymentTerms.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcMilestone,
            this.gcDesc,
            this.gcPymntMode,
            this.gcPymntPercentage});
            this.gvPaymentTerms.GridControl = this.gcPaymentTerms;
            this.gvPaymentTerms.Name = "gvPaymentTerms";
            this.gvPaymentTerms.OptionsBehavior.Editable = false;
            this.gvPaymentTerms.OptionsBehavior.ReadOnly = true;
            this.gvPaymentTerms.OptionsView.ShowFooter = true;
            this.gvPaymentTerms.OptionsView.ShowGroupPanel = false;
            this.gvPaymentTerms.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gvPaymentTerms_PopupMenuShowing);
            // 
            // gcMilestone
            // 
            this.gcMilestone.Caption = "Milestone";
            this.gcMilestone.FieldName = "MILESTONE";
            this.gcMilestone.Name = "gcMilestone";
            this.gcMilestone.Visible = true;
            this.gcMilestone.VisibleIndex = 0;
            this.gcMilestone.Width = 258;
            // 
            // gcDesc
            // 
            this.gcDesc.Caption = "Description";
            this.gcDesc.FieldName = "DESCRIPTION";
            this.gcDesc.Name = "gcDesc";
            this.gcDesc.Visible = true;
            this.gcDesc.VisibleIndex = 2;
            this.gcDesc.Width = 291;
            // 
            // gcPymntMode
            // 
            this.gcPymntMode.Caption = "Payment Mode";
            this.gcPymntMode.FieldName = "PAYMENTMODEID";
            this.gcPymntMode.Name = "gcPymntMode";
            this.gcPymntMode.Visible = true;
            this.gcPymntMode.VisibleIndex = 1;
            this.gcPymntMode.Width = 118;
            // 
            // gcPymntPercentage
            // 
            this.gcPymntPercentage.Caption = "Payment Percentage";
            this.gcPymntPercentage.FieldName = "PAYMENTPERCENTAGE";
            this.gcPymntPercentage.Name = "gcPymntPercentage";
            this.gcPymntPercentage.Visible = true;
            this.gcPymntPercentage.VisibleIndex = 3;
            this.gcPymntPercentage.Width = 145;
            // 
            // txtProjCurrencyRate
            // 
            this.txtProjCurrencyRate.EditValue = "";
            this.txtProjCurrencyRate.Location = new System.Drawing.Point(977, 135);
            this.txtProjCurrencyRate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtProjCurrencyRate.Name = "txtProjCurrencyRate";
            this.txtProjCurrencyRate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtProjCurrencyRate.Properties.Appearance.Options.UseFont = true;
            this.txtProjCurrencyRate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtProjCurrencyRate.Size = new System.Drawing.Size(553, 24);
            this.txtProjCurrencyRate.StyleController = this.layoutControl2;
            this.txtProjCurrencyRate.TabIndex = 47;
            this.txtProjCurrencyRate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtProjCurrRate_KeyUp);
            // 
            // txtProjectFunctionalValue
            // 
            this.txtProjectFunctionalValue.EditValue = "";
            this.txtProjectFunctionalValue.Location = new System.Drawing.Point(977, 165);
            this.txtProjectFunctionalValue.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtProjectFunctionalValue.Name = "txtProjectFunctionalValue";
            this.txtProjectFunctionalValue.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtProjectFunctionalValue.Properties.Appearance.Options.UseFont = true;
            this.txtProjectFunctionalValue.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtProjectFunctionalValue.Size = new System.Drawing.Size(553, 24);
            this.txtProjectFunctionalValue.StyleController = this.layoutControl2;
            this.txtProjectFunctionalValue.TabIndex = 46;
            // 
            // txtProjectValue
            // 
            this.txtProjectValue.EditValue = "";
            this.txtProjectValue.Location = new System.Drawing.Point(573, 165);
            this.txtProjectValue.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtProjectValue.Name = "txtProjectValue";
            this.txtProjectValue.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtProjectValue.Properties.Appearance.Options.UseFont = true;
            this.txtProjectValue.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtProjectValue.Size = new System.Drawing.Size(272, 24);
            this.txtProjectValue.StyleController = this.layoutControl2;
            this.txtProjectValue.TabIndex = 44;
            this.txtProjectValue.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtProjectValue_KeyUp);
            // 
            // gcSubContractPaymnts
            // 
            this.gcSubContractPaymnts.Location = new System.Drawing.Point(443, 108);
            this.gcSubContractPaymnts.MainView = this.gvSubContractPaymnts;
            this.gcSubContractPaymnts.MenuManager = this.barManager1;
            this.gcSubContractPaymnts.Name = "gcSubContractPaymnts";
            this.gcSubContractPaymnts.Size = new System.Drawing.Size(1091, 486);
            this.gcSubContractPaymnts.TabIndex = 42;
            this.gcSubContractPaymnts.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSubContractPaymnts});
            // 
            // gvSubContractPaymnts
            // 
            this.gvSubContractPaymnts.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcSubcontName,
            this.gcsubcPhaseCode,
            this.gcSubcValue,
            this.gcSubcCurrency,
            this.gcSubcPaidValue});
            this.gvSubContractPaymnts.GridControl = this.gcSubContractPaymnts;
            this.gvSubContractPaymnts.Name = "gvSubContractPaymnts";
            this.gvSubContractPaymnts.OptionsView.ShowFooter = true;
            this.gvSubContractPaymnts.OptionsView.ShowGroupPanel = false;
            // 
            // gcSubcontName
            // 
            this.gcSubcontName.Caption = "Subcontractor Name";
            this.gcSubcontName.FieldName = "SUBCONTRACTORNAME";
            this.gcSubcontName.Name = "gcSubcontName";
            this.gcSubcontName.Visible = true;
            this.gcSubcontName.VisibleIndex = 0;
            // 
            // gcsubcPhaseCode
            // 
            this.gcsubcPhaseCode.Caption = "Phase Code";
            this.gcsubcPhaseCode.FieldName = "PHASECODE";
            this.gcsubcPhaseCode.Name = "gcsubcPhaseCode";
            this.gcsubcPhaseCode.Visible = true;
            this.gcsubcPhaseCode.VisibleIndex = 1;
            // 
            // gcSubcValue
            // 
            this.gcSubcValue.AppearanceCell.Options.UseTextOptions = true;
            this.gcSubcValue.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcSubcValue.AppearanceHeader.Options.UseTextOptions = true;
            this.gcSubcValue.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcSubcValue.Caption = "SubContract Value";
            this.gcSubcValue.FieldName = "SUBCONTRACTVALUE";
            this.gcSubcValue.Name = "gcSubcValue";
            this.gcSubcValue.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SUBCONTRACTVALUE", "SUM={0:0.##}")});
            this.gcSubcValue.Visible = true;
            this.gcSubcValue.VisibleIndex = 3;
            // 
            // gcSubcCurrency
            // 
            this.gcSubcCurrency.AppearanceCell.Options.UseTextOptions = true;
            this.gcSubcCurrency.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcSubcCurrency.AppearanceHeader.Options.UseTextOptions = true;
            this.gcSubcCurrency.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcSubcCurrency.Caption = "SubContract Currency";
            this.gcSubcCurrency.FieldName = "SUBCONTCURRENCY";
            this.gcSubcCurrency.Name = "gcSubcCurrency";
            this.gcSubcCurrency.Visible = true;
            this.gcSubcCurrency.VisibleIndex = 2;
            // 
            // gcSubcPaidValue
            // 
            this.gcSubcPaidValue.AppearanceCell.Options.UseTextOptions = true;
            this.gcSubcPaidValue.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcSubcPaidValue.AppearanceHeader.Options.UseTextOptions = true;
            this.gcSubcPaidValue.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcSubcPaidValue.Caption = "Paid Amount";
            this.gcSubcPaidValue.FieldName = "PAIDAMOUNT";
            this.gcSubcPaidValue.Name = "gcSubcPaidValue";
            this.gcSubcPaidValue.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PAIDAMOUNT", "SUM={0:0.##}")});
            this.gcSubcPaidValue.Visible = true;
            this.gcSubcPaidValue.VisibleIndex = 4;
            // 
            // txtPayerNotes
            // 
            this.txtPayerNotes.Location = new System.Drawing.Point(575, 383);
            this.txtPayerNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPayerNotes.Name = "txtPayerNotes";
            this.txtPayerNotes.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtPayerNotes.Properties.Appearance.Options.UseFont = true;
            this.txtPayerNotes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtPayerNotes.Size = new System.Drawing.Size(953, 205);
            this.txtPayerNotes.StyleController = this.layoutControl2;
            this.txtPayerNotes.TabIndex = 38;
            // 
            // ckbIsDeclarationReceived
            // 
            this.ckbIsDeclarationReceived.Location = new System.Drawing.Point(841, 353);
            this.ckbIsDeclarationReceived.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsDeclarationReceived.Name = "ckbIsDeclarationReceived";
            this.ckbIsDeclarationReceived.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ckbIsDeclarationReceived.Properties.Appearance.Options.UseFont = true;
            this.ckbIsDeclarationReceived.Properties.Caption = "Is Declaration Received";
            this.ckbIsDeclarationReceived.Size = new System.Drawing.Size(687, 22);
            this.ckbIsDeclarationReceived.StyleController = this.layoutControl2;
            this.ckbIsDeclarationReceived.TabIndex = 37;
            // 
            // txtAlternatePayerName
            // 
            this.txtAlternatePayerName.Location = new System.Drawing.Point(575, 353);
            this.txtAlternatePayerName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAlternatePayerName.Name = "txtAlternatePayerName";
            this.txtAlternatePayerName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtAlternatePayerName.Properties.Appearance.Options.UseFont = true;
            this.txtAlternatePayerName.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtAlternatePayerName.Size = new System.Drawing.Size(260, 24);
            this.txtAlternatePayerName.StyleController = this.layoutControl2;
            this.txtAlternatePayerName.TabIndex = 36;
            // 
            // txtCustTRNNo
            // 
            this.txtCustTRNNo.Location = new System.Drawing.Point(572, 138);
            this.txtCustTRNNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCustTRNNo.Name = "txtCustTRNNo";
            this.txtCustTRNNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCustTRNNo.Properties.Appearance.Options.UseFont = true;
            this.txtCustTRNNo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCustTRNNo.Size = new System.Drawing.Size(263, 24);
            this.txtCustTRNNo.StyleController = this.layoutControl2;
            this.txtCustTRNNo.TabIndex = 30;
            // 
            // txtCustContactNo
            // 
            this.txtCustContactNo.Location = new System.Drawing.Point(967, 138);
            this.txtCustContactNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCustContactNo.Name = "txtCustContactNo";
            this.txtCustContactNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCustContactNo.Properties.Appearance.Options.UseFont = true;
            this.txtCustContactNo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCustContactNo.Size = new System.Drawing.Size(567, 24);
            this.txtCustContactNo.StyleController = this.layoutControl2;
            this.txtCustContactNo.TabIndex = 28;
            // 
            // txtCustCountry
            // 
            this.txtCustCountry.Location = new System.Drawing.Point(967, 290);
            this.txtCustCountry.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCustCountry.Name = "txtCustCountry";
            this.txtCustCountry.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCustCountry.Properties.Appearance.Options.UseFont = true;
            this.txtCustCountry.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCustCountry.Size = new System.Drawing.Size(563, 24);
            this.txtCustCountry.StyleController = this.layoutControl2;
            this.txtCustCountry.TabIndex = 27;
            // 
            // txtCustEmirate
            // 
            this.txtCustEmirate.Location = new System.Drawing.Point(573, 290);
            this.txtCustEmirate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCustEmirate.Name = "txtCustEmirate";
            this.txtCustEmirate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCustEmirate.Properties.Appearance.Options.UseFont = true;
            this.txtCustEmirate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCustEmirate.Size = new System.Drawing.Size(262, 24);
            this.txtCustEmirate.StyleController = this.layoutControl2;
            this.txtCustEmirate.TabIndex = 26;
            // 
            // txtCustFlatNo
            // 
            this.txtCustFlatNo.Location = new System.Drawing.Point(967, 195);
            this.txtCustFlatNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCustFlatNo.Name = "txtCustFlatNo";
            this.txtCustFlatNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCustFlatNo.Properties.Appearance.Options.UseFont = true;
            this.txtCustFlatNo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCustFlatNo.Size = new System.Drawing.Size(563, 24);
            this.txtCustFlatNo.StyleController = this.layoutControl2;
            this.txtCustFlatNo.TabIndex = 25;
            // 
            // txtCustOfficeTitle
            // 
            this.txtCustOfficeTitle.Location = new System.Drawing.Point(573, 195);
            this.txtCustOfficeTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCustOfficeTitle.Name = "txtCustOfficeTitle";
            this.txtCustOfficeTitle.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCustOfficeTitle.Properties.Appearance.Options.UseFont = true;
            this.txtCustOfficeTitle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCustOfficeTitle.Size = new System.Drawing.Size(262, 24);
            this.txtCustOfficeTitle.StyleController = this.layoutControl2;
            this.txtCustOfficeTitle.TabIndex = 24;
            // 
            // txtCustStreetAddress
            // 
            this.txtCustStreetAddress.Location = new System.Drawing.Point(573, 225);
            this.txtCustStreetAddress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCustStreetAddress.Name = "txtCustStreetAddress";
            this.txtCustStreetAddress.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCustStreetAddress.Properties.Appearance.Options.UseFont = true;
            this.txtCustStreetAddress.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCustStreetAddress.Size = new System.Drawing.Size(957, 59);
            this.txtCustStreetAddress.StyleController = this.layoutControl2;
            this.txtCustStreetAddress.TabIndex = 23;
            // 
            // ldtCustomer
            // 
            this.ldtCustomer.Location = new System.Drawing.Point(572, 108);
            this.ldtCustomer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtCustomer.Name = "ldtCustomer";
            this.ldtCustomer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtCustomer.Properties.Appearance.Options.UseFont = true;
            this.ldtCustomer.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtCustomer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Plus, "", -1, true, true, true, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "", null, null, DevExpress.Utils.ToolTipAnchor.Default)});
            this.ldtCustomer.Properties.NullText = "";
            this.ldtCustomer.Properties.PopupSizeable = false;
            this.ldtCustomer.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.ldtCustomer.Size = new System.Drawing.Size(962, 24);
            this.ldtCustomer.StyleController = this.layoutControl2;
            this.ldtCustomer.TabIndex = 21;
            this.ldtCustomer.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.ldtCustomer_ButtonClick);
            this.ldtCustomer.EditValueChanged += new System.EventHandler(this.ldtCustomer_EditValueChanged);
            // 
            // dtpJobEnteredDate
            // 
            this.dtpJobEnteredDate.EditValue = new System.DateTime(2022, 11, 12, 0, 0, 0, 0);
            this.dtpJobEnteredDate.Location = new System.Drawing.Point(1395, 6);
            this.dtpJobEnteredDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpJobEnteredDate.Name = "dtpJobEnteredDate";
            this.dtpJobEnteredDate.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.dtpJobEnteredDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpJobEnteredDate.Properties.Appearance.Options.UseFont = true;
            this.dtpJobEnteredDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpJobEnteredDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpJobEnteredDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpJobEnteredDate.Size = new System.Drawing.Size(154, 24);
            this.dtpJobEnteredDate.StyleController = this.layoutControl2;
            this.dtpJobEnteredDate.TabIndex = 6;
            // 
            // txtJobPrefix
            // 
            this.txtJobPrefix.EditValue = "";
            this.txtJobPrefix.Location = new System.Drawing.Point(254, 6);
            this.txtJobPrefix.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtJobPrefix.MaximumSize = new System.Drawing.Size(25, 0);
            this.txtJobPrefix.MinimumSize = new System.Drawing.Size(15, 0);
            this.txtJobPrefix.Name = "txtJobPrefix";
            this.txtJobPrefix.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtJobPrefix.Properties.Appearance.Options.UseFont = true;
            this.txtJobPrefix.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtJobPrefix.Properties.MaxLength = 1;
            this.txtJobPrefix.Size = new System.Drawing.Size(25, 24);
            this.txtJobPrefix.StyleController = this.layoutControl2;
            this.txtJobPrefix.TabIndex = 20;
            this.txtJobPrefix.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtJobPrefix_KeyUp);
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(27, 370);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtRemarks.Properties.Appearance.Options.UseFont = true;
            this.txtRemarks.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtRemarks.Size = new System.Drawing.Size(374, 254);
            this.txtRemarks.StyleController = this.layoutControl2;
            this.txtRemarks.TabIndex = 7;
            // 
            // cmbJobOrderType
            // 
            this.cmbJobOrderType.Location = new System.Drawing.Point(138, 298);
            this.cmbJobOrderType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbJobOrderType.Name = "cmbJobOrderType";
            this.cmbJobOrderType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmbJobOrderType.Properties.Appearance.Options.UseFont = true;
            this.cmbJobOrderType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.cmbJobOrderType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbJobOrderType.Properties.Items.AddRange(new object[] {
            "ABS contract",
            "Client PO",
            "LOI",
            "LOA",
            "None"});
            this.cmbJobOrderType.Properties.PopupSizeable = true;
            this.cmbJobOrderType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbJobOrderType.Size = new System.Drawing.Size(278, 24);
            this.cmbJobOrderType.StyleController = this.layoutControl2;
            this.cmbJobOrderType.TabIndex = 13;
            // 
            // ldtFREIGHTMODE
            // 
            this.ldtFREIGHTMODE.Location = new System.Drawing.Point(138, 268);
            this.ldtFREIGHTMODE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtFREIGHTMODE.Name = "ldtFREIGHTMODE";
            this.ldtFREIGHTMODE.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtFREIGHTMODE.Properties.Appearance.Options.UseFont = true;
            this.ldtFREIGHTMODE.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtFREIGHTMODE.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtFREIGHTMODE.Properties.NullText = "";
            this.ldtFREIGHTMODE.Properties.PopupSizeable = false;
            this.ldtFREIGHTMODE.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.ldtFREIGHTMODE.Size = new System.Drawing.Size(278, 24);
            this.ldtFREIGHTMODE.StyleController = this.layoutControl2;
            this.ldtFREIGHTMODE.TabIndex = 18;
            // 
            // dtpUpdatedDate
            // 
            this.dtpUpdatedDate.EditValue = new System.DateTime(2022, 11, 12, 0, 0, 0, 0);
            this.dtpUpdatedDate.Location = new System.Drawing.Point(967, 138);
            this.dtpUpdatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpUpdatedDate.Name = "dtpUpdatedDate";
            this.dtpUpdatedDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpUpdatedDate.Properties.Appearance.Options.UseFont = true;
            this.dtpUpdatedDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpUpdatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpUpdatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpUpdatedDate.Size = new System.Drawing.Size(567, 24);
            this.dtpUpdatedDate.StyleController = this.layoutControl2;
            this.dtpUpdatedDate.TabIndex = 18;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(569, 108);
            this.txtCreatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCreatedBy.Properties.Appearance.Options.UseFont = true;
            this.txtCreatedBy.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtCreatedBy.Size = new System.Drawing.Size(266, 24);
            this.txtCreatedBy.StyleController = this.layoutControl2;
            this.txtCreatedBy.TabIndex = 15;
            // 
            // dtpCreatedDate
            // 
            this.dtpCreatedDate.EditValue = new System.DateTime(2022, 11, 12, 0, 0, 0, 0);
            this.dtpCreatedDate.Location = new System.Drawing.Point(967, 108);
            this.dtpCreatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCreatedDate.Name = "dtpCreatedDate";
            this.dtpCreatedDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpCreatedDate.Properties.Appearance.Options.UseFont = true;
            this.dtpCreatedDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpCreatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCreatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpCreatedDate.Size = new System.Drawing.Size(567, 24);
            this.dtpCreatedDate.StyleController = this.layoutControl2;
            this.dtpCreatedDate.TabIndex = 17;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Location = new System.Drawing.Point(569, 138);
            this.txtUpdatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtUpdatedBy.Properties.Appearance.Options.UseFont = true;
            this.txtUpdatedBy.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtUpdatedBy.Size = new System.Drawing.Size(266, 24);
            this.txtUpdatedBy.StyleController = this.layoutControl2;
            this.txtUpdatedBy.TabIndex = 16;
            // 
            // cmbProjectType
            // 
            this.cmbProjectType.EditValue = "";
            this.cmbProjectType.Location = new System.Drawing.Point(87, 36);
            this.cmbProjectType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbProjectType.Name = "cmbProjectType";
            this.cmbProjectType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmbProjectType.Properties.Appearance.Options.UseFont = true;
            this.cmbProjectType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.cmbProjectType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbProjectType.Properties.Items.AddRange(new object[] {
            "Warehouse",
            "Shed",
            "Building",
            "Other"});
            this.cmbProjectType.Size = new System.Drawing.Size(335, 24);
            this.cmbProjectType.StyleController = this.layoutControl2;
            this.cmbProjectType.TabIndex = 35;
            // 
            // ldtProjCurrency
            // 
            this.ldtProjCurrency.EditValue = "";
            this.ldtProjCurrency.Location = new System.Drawing.Point(573, 135);
            this.ldtProjCurrency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtProjCurrency.Name = "ldtProjCurrency";
            this.ldtProjCurrency.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtProjCurrency.Properties.Appearance.Options.UseFont = true;
            this.ldtProjCurrency.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtProjCurrency.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtProjCurrency.Properties.NullText = "";
            this.ldtProjCurrency.Size = new System.Drawing.Size(272, 24);
            this.ldtProjCurrency.StyleController = this.layoutControl2;
            this.ldtProjCurrency.TabIndex = 45;
            this.ldtProjCurrency.EditValueChanged += new System.EventHandler(this.ldtProjCurrency_EditValueChanged);
            // 
            // ldtHOQCode
            // 
            this.ldtHOQCode.Location = new System.Drawing.Point(87, 6);
            this.ldtHOQCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtHOQCode.Name = "ldtHOQCode";
            this.ldtHOQCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtHOQCode.Properties.Appearance.Options.UseFont = true;
            this.ldtHOQCode.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtHOQCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtHOQCode.Properties.NullText = "";
            this.ldtHOQCode.Size = new System.Drawing.Size(100, 24);
            this.ldtHOQCode.StyleController = this.layoutControl2;
            this.ldtHOQCode.TabIndex = 15;
            this.ldtHOQCode.EditValueChanged += new System.EventHandler(this.ldtHOQCode_EditValueChanged);
            // 
            // txtEstimationNotes
            // 
            this.txtEstimationNotes.Location = new System.Drawing.Point(138, 185);
            this.txtEstimationNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEstimationNotes.Name = "txtEstimationNotes";
            this.txtEstimationNotes.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtEstimationNotes.Properties.Appearance.Options.UseFont = true;
            this.txtEstimationNotes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtEstimationNotes.Size = new System.Drawing.Size(278, 42);
            this.txtEstimationNotes.StyleController = this.layoutControl2;
            this.txtEstimationNotes.TabIndex = 51;
            // 
            // dtpContractLapseDate
            // 
            this.dtpContractLapseDate.EditValue = null;
            this.dtpContractLapseDate.Location = new System.Drawing.Point(1007, 291);
            this.dtpContractLapseDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpContractLapseDate.Name = "dtpContractLapseDate";
            this.dtpContractLapseDate.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.dtpContractLapseDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpContractLapseDate.Properties.Appearance.Options.UseFont = true;
            this.dtpContractLapseDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpContractLapseDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpContractLapseDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpContractLapseDate.Properties.DisplayFormat.FormatString = "";
            this.dtpContractLapseDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpContractLapseDate.Properties.EditFormat.FormatString = "";
            this.dtpContractLapseDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpContractLapseDate.Properties.Mask.EditMask = "";
            this.dtpContractLapseDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dtpContractLapseDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpContractLapseDate.Size = new System.Drawing.Size(198, 24);
            this.dtpContractLapseDate.StyleController = this.layoutControl2;
            this.dtpContractLapseDate.TabIndex = 62;
            // 
            // txtProjectName
            // 
            this.txtProjectName.EditValue = "";
            this.txtProjectName.Location = new System.Drawing.Point(571, 36);
            this.txtProjectName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtProjectName.Properties.Appearance.Options.UseFont = true;
            this.txtProjectName.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtProjectName.Size = new System.Drawing.Size(978, 24);
            this.txtProjectName.StyleController = this.layoutControl2;
            this.txtProjectName.TabIndex = 34;
            // 
            // ldtProjectEngineer
            // 
            this.ldtProjectEngineer.Location = new System.Drawing.Point(571, 6);
            this.ldtProjectEngineer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtProjectEngineer.Name = "ldtProjectEngineer";
            this.ldtProjectEngineer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtProjectEngineer.Properties.Appearance.Options.UseFont = true;
            this.ldtProjectEngineer.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtProjectEngineer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtProjectEngineer.Properties.NullText = "";
            this.ldtProjectEngineer.Size = new System.Drawing.Size(224, 24);
            this.ldtProjectEngineer.StyleController = this.layoutControl2;
            this.ldtProjectEngineer.TabIndex = 14;
            // 
            // ldtSalesEngineer
            // 
            this.ldtSalesEngineer.Location = new System.Drawing.Point(138, 95);
            this.ldtSalesEngineer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtSalesEngineer.Name = "ldtSalesEngineer";
            this.ldtSalesEngineer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtSalesEngineer.Properties.Appearance.Options.UseFont = true;
            this.ldtSalesEngineer.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtSalesEngineer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtSalesEngineer.Properties.NullText = "";
            this.ldtSalesEngineer.Size = new System.Drawing.Size(165, 24);
            this.ldtSalesEngineer.StyleController = this.layoutControl2;
            this.ldtSalesEngineer.TabIndex = 16;
            // 
            // ldtSalesOffice
            // 
            this.ldtSalesOffice.Location = new System.Drawing.Point(138, 125);
            this.ldtSalesOffice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtSalesOffice.Name = "ldtSalesOffice";
            this.ldtSalesOffice.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtSalesOffice.Properties.Appearance.Options.UseFont = true;
            this.ldtSalesOffice.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtSalesOffice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtSalesOffice.Properties.NullText = "";
            this.ldtSalesOffice.Size = new System.Drawing.Size(150, 24);
            this.ldtSalesOffice.StyleController = this.layoutControl2;
            this.ldtSalesOffice.TabIndex = 40;
            // 
            // ldtRegionalOffice
            // 
            this.ldtRegionalOffice.Location = new System.Drawing.Point(138, 155);
            this.ldtRegionalOffice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtRegionalOffice.Name = "ldtRegionalOffice";
            this.ldtRegionalOffice.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ldtRegionalOffice.Properties.Appearance.Options.UseFont = true;
            this.ldtRegionalOffice.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtRegionalOffice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtRegionalOffice.Properties.NullText = "";
            this.ldtRegionalOffice.Size = new System.Drawing.Size(278, 24);
            this.ldtRegionalOffice.StyleController = this.layoutControl2;
            this.ldtRegionalOffice.TabIndex = 41;
            // 
            // dtpFabricationDdlnDate
            // 
            this.dtpFabricationDdlnDate.EditValue = null;
            this.dtpFabricationDdlnDate.Location = new System.Drawing.Point(1007, 261);
            this.dtpFabricationDdlnDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpFabricationDdlnDate.Name = "dtpFabricationDdlnDate";
            this.dtpFabricationDdlnDate.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.dtpFabricationDdlnDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpFabricationDdlnDate.Properties.Appearance.Options.UseFont = true;
            this.dtpFabricationDdlnDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpFabricationDdlnDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpFabricationDdlnDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpFabricationDdlnDate.Properties.DisplayFormat.FormatString = "";
            this.dtpFabricationDdlnDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpFabricationDdlnDate.Properties.EditFormat.FormatString = "";
            this.dtpFabricationDdlnDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpFabricationDdlnDate.Properties.Mask.EditMask = "";
            this.dtpFabricationDdlnDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.dtpFabricationDdlnDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.dtpFabricationDdlnDate.Size = new System.Drawing.Size(527, 24);
            this.dtpFabricationDdlnDate.StyleController = this.layoutControl2;
            this.dtpFabricationDdlnDate.TabIndex = 81;
            // 
            // layoutControlGroup11
            // 
            this.layoutControlGroup11.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup11.Name = "layoutControlGroup11";
            this.layoutControlGroup11.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup11.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup11.Size = new System.Drawing.Size(943, 471);
            this.layoutControlGroup11.Text = "Remarks";
            // 
            // layoutControlGroup14
            // 
            this.layoutControlGroup14.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem10});
            this.layoutControlGroup14.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup14.Name = "layoutControlGroup14";
            this.layoutControlGroup14.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup14.Size = new System.Drawing.Size(943, 471);
            this.layoutControlGroup14.Text = "Different Payer Info";
            // 
            // emptySpaceItem10
            // 
            this.emptySpaceItem10.AllowHotTrack = false;
            this.emptySpaceItem10.Location = new System.Drawing.Point(0, 0);
            this.emptySpaceItem10.Name = "emptySpaceItem10";
            this.emptySpaceItem10.Size = new System.Drawing.Size(943, 471);
            this.emptySpaceItem10.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlGroup18
            // 
            this.layoutControlGroup18.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup18.Name = "layoutControlGroup18";
            this.layoutControlGroup18.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup18.Size = new System.Drawing.Size(979, 471);
            this.layoutControlGroup18.Text = "Payment Terms";
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.AppearanceItemCaption.BackColor = System.Drawing.Color.Transparent;
            this.layoutControlGroup2.AppearanceItemCaption.Options.UseBackColor = true;
            this.layoutControlGroup2.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.False;
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup10,
            this.layoutControlGroup9,
            this.splitterItem1,
            this.layoutControlItem20,
            this.layoutControlItem8,
            this.tabbedControlGroup1,
            this.layoutControlItem32,
            this.layoutControlItem5,
            this.layoutControlItem31,
            this.layoutControlItem3,
            this.emptySpaceItem3,
            this.lciManualJobNo,
            this.lciFabCompDdlnDate});
            this.layoutControlGroup2.Name = "Root";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.layoutControlGroup2.Size = new System.Drawing.Size(1555, 651);
            this.layoutControlGroup2.TextVisible = false;
            // 
            // layoutControlGroup10
            // 
            this.layoutControlGroup10.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem12,
            this.layoutControlItem10,
            this.tabbedControlGroup2});
            this.layoutControlGroup10.Location = new System.Drawing.Point(0, 233);
            this.layoutControlGroup10.Name = "layoutControlGroup10";
            this.layoutControlGroup10.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup10.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.layoutControlGroup10.Size = new System.Drawing.Size(422, 412);
            this.layoutControlGroup10.Text = "Modes";
            // 
            // layoutControlItem12
            // 
            this.layoutControlItem12.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem12.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem12.Control = this.ldtFREIGHTMODE;
            this.layoutControlItem12.CustomizationFormText = "Freight Mode";
            this.layoutControlItem12.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem12.Name = "layoutControlItem12";
            this.layoutControlItem12.Size = new System.Drawing.Size(410, 30);
            this.layoutControlItem12.Text = "Freight Mode";
            this.layoutControlItem12.TextLocation = DevExpress.Utils.Locations.Left;
            this.layoutControlItem12.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem10
            // 
            this.layoutControlItem10.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem10.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem10.Control = this.cmbJobOrderType;
            this.layoutControlItem10.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem10.Name = "layoutControlItem10";
            this.layoutControlItem10.Size = new System.Drawing.Size(410, 30);
            this.layoutControlItem10.Text = "Job Order Type";
            this.layoutControlItem10.TextSize = new System.Drawing.Size(122, 16);
            // 
            // tabbedControlGroup2
            // 
            this.tabbedControlGroup2.Location = new System.Drawing.Point(0, 60);
            this.tabbedControlGroup2.Name = "tabbedControlGroup2";
            this.tabbedControlGroup2.SelectedTabPage = this.layoutControlGroup4;
            this.tabbedControlGroup2.SelectedTabPageIndex = 0;
            this.tabbedControlGroup2.Size = new System.Drawing.Size(410, 317);
            this.tabbedControlGroup2.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup4});
            // 
            // layoutControlGroup4
            // 
            this.layoutControlGroup4.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem9});
            this.layoutControlGroup4.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup4.Name = "layoutControlGroup4";
            this.layoutControlGroup4.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup4.Size = new System.Drawing.Size(380, 260);
            this.layoutControlGroup4.Text = "Remarks";
            // 
            // layoutControlItem9
            // 
            this.layoutControlItem9.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem9.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.layoutControlItem9.Control = this.txtRemarks;
            this.layoutControlItem9.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem9.Name = "layoutControlItem9";
            this.layoutControlItem9.Size = new System.Drawing.Size(380, 260);
            this.layoutControlItem9.Text = "Remarks";
            this.layoutControlItem9.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem9.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem9.TextVisible = false;
            // 
            // layoutControlGroup9
            // 
            this.layoutControlGroup9.CustomizationFormText = "HOQ Information";
            this.layoutControlGroup9.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem21,
            this.layoutControlItem37,
            this.layoutControlItem38,
            this.layoutControlItem4,
            this.layoutControlItem7,
            this.layoutControlItem54});
            this.layoutControlGroup9.Location = new System.Drawing.Point(0, 60);
            this.layoutControlGroup9.Name = "layoutControlGroup9";
            this.layoutControlGroup9.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup9.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.layoutControlGroup9.Size = new System.Drawing.Size(422, 173);
            this.layoutControlGroup9.Text = "HOQ Information";
            // 
            // layoutControlItem21
            // 
            this.layoutControlItem21.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem21.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem21.Control = this.ldtSalesEngineer;
            this.layoutControlItem21.CustomizationFormText = "Sales Engineer";
            this.layoutControlItem21.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem21.Name = "layoutControlItem21";
            this.layoutControlItem21.Size = new System.Drawing.Size(297, 30);
            this.layoutControlItem21.Text = "Sales Engineer";
            this.layoutControlItem21.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem37
            // 
            this.layoutControlItem37.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem37.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem37.Control = this.ldtSalesOffice;
            this.layoutControlItem37.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem37.Name = "layoutControlItem37";
            this.layoutControlItem37.Size = new System.Drawing.Size(282, 30);
            this.layoutControlItem37.Text = "Sales Office";
            this.layoutControlItem37.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem38
            // 
            this.layoutControlItem38.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem38.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem38.Control = this.ldtRegionalOffice;
            this.layoutControlItem38.Location = new System.Drawing.Point(0, 60);
            this.layoutControlItem38.Name = "layoutControlItem38";
            this.layoutControlItem38.Size = new System.Drawing.Size(410, 30);
            this.layoutControlItem38.Text = "Regional Office";
            this.layoutControlItem38.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem4.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem4.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.layoutControlItem4.Control = this.txtEstimationNotes;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 90);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(410, 48);
            this.layoutControlItem4.Text = "Estimation Note";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem7.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem7.Control = this.txtHOQRev;
            this.layoutControlItem7.ControlAlignment = System.Drawing.ContentAlignment.TopRight;
            this.layoutControlItem7.Location = new System.Drawing.Point(297, 0);
            this.layoutControlItem7.MaxSize = new System.Drawing.Size(113, 30);
            this.layoutControlItem7.MinSize = new System.Drawing.Size(113, 30);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.Size = new System.Drawing.Size(113, 30);
            this.layoutControlItem7.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem7.Text = "HOQ Rev";
            this.layoutControlItem7.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem7.TextSize = new System.Drawing.Size(52, 16);
            this.layoutControlItem7.TextToControlDistance = 5;
            // 
            // layoutControlItem54
            // 
            this.layoutControlItem54.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem54.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem54.Control = this.txtInquiryType;
            this.layoutControlItem54.ControlAlignment = System.Drawing.ContentAlignment.TopRight;
            this.layoutControlItem54.Location = new System.Drawing.Point(282, 30);
            this.layoutControlItem54.Name = "layoutControlItem54";
            this.layoutControlItem54.Size = new System.Drawing.Size(128, 30);
            this.layoutControlItem54.Text = "InquiryType";
            this.layoutControlItem54.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem54.TextSize = new System.Drawing.Size(67, 16);
            this.layoutControlItem54.TextToControlDistance = 5;
            // 
            // splitterItem1
            // 
            this.splitterItem1.AllowHotTrack = true;
            this.splitterItem1.Location = new System.Drawing.Point(422, 639);
            this.splitterItem1.Name = "splitterItem1";
            this.splitterItem1.Size = new System.Drawing.Size(1127, 6);
            // 
            // layoutControlItem20
            // 
            this.layoutControlItem20.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem20.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem20.Control = this.ldtHOQCode;
            this.layoutControlItem20.CustomizationFormText = "HOQ Number";
            this.layoutControlItem20.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem20.MinSize = new System.Drawing.Size(137, 30);
            this.layoutControlItem20.Name = "layoutControlItem20";
            this.layoutControlItem20.Padding = new DevExpress.XtraLayout.Utils.Padding(20, 3, 3, 3);
            this.layoutControlItem20.Size = new System.Drawing.Size(187, 30);
            this.layoutControlItem20.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem20.Text = "HOQ Code";
            this.layoutControlItem20.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem20.TextSize = new System.Drawing.Size(59, 16);
            this.layoutControlItem20.TextToControlDistance = 5;
            // 
            // layoutControlItem8
            // 
            this.layoutControlItem8.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem8.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem8.Control = this.txtJobPrefix;
            this.layoutControlItem8.ControlAlignment = System.Drawing.ContentAlignment.TopRight;
            this.layoutControlItem8.Location = new System.Drawing.Point(187, 0);
            this.layoutControlItem8.Name = "layoutControlItem8";
            this.layoutControlItem8.Size = new System.Drawing.Size(117, 30);
            this.layoutControlItem8.Text = "Job Prefix";
            this.layoutControlItem8.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem8.TextSize = new System.Drawing.Size(56, 16);
            this.layoutControlItem8.TextToControlDistance = 5;
            // 
            // tabbedControlGroup1
            // 
            this.tabbedControlGroup1.Location = new System.Drawing.Point(422, 60);
            this.tabbedControlGroup1.Name = "tabbedControlGroup1";
            this.tabbedControlGroup1.SelectedTabPage = this.layoutControlGroup5;
            this.tabbedControlGroup1.SelectedTabPageIndex = 4;
            this.tabbedControlGroup1.Size = new System.Drawing.Size(1127, 549);
            this.tabbedControlGroup1.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup1,
            this.layoutControlGroup16,
            this.layoutControlGroup20,
            this.layoutControlGroup3,
            this.layoutControlGroup5,
            this.layoutControlGroup13});
            this.tabbedControlGroup1.SelectedPageChanging += new DevExpress.XtraLayout.LayoutTabPageChangingEventHandler(this.tabbedControlGroup1_SelectedPageChanging);
            // 
            // layoutControlGroup5
            // 
            this.layoutControlGroup5.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem57});
            this.layoutControlGroup5.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup5.Name = "layoutControlGroup5";
            this.layoutControlGroup5.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup5.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlGroup5.Text = "Weights Summary";
            // 
            // layoutControlItem57
            // 
            this.layoutControlItem57.Control = this.gcWeightsSummary;
            this.layoutControlItem57.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem57.Name = "layoutControlItem57";
            this.layoutControlItem57.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlItem57.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem57.TextVisible = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem11,
            this.layoutControlGroup12,
            this.layoutControlItem13,
            this.layoutControlItem26,
            this.layoutControlGroup15});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlGroup1.Text = "Customer Info";
            // 
            // layoutControlItem11
            // 
            this.layoutControlItem11.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem11.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem11.Control = this.ldtCustomer;
            this.layoutControlItem11.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem11.Name = "layoutControlItem11";
            this.layoutControlItem11.Padding = new DevExpress.XtraLayout.Utils.Padding(6, 3, 3, 3);
            this.layoutControlItem11.Size = new System.Drawing.Size(1097, 30);
            this.layoutControlItem11.Text = "Customer Name";
            this.layoutControlItem11.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlGroup12
            // 
            this.layoutControlGroup12.Enabled = false;
            this.layoutControlGroup12.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem15,
            this.layoutControlItem25,
            this.layoutControlItem14,
            this.layoutControlItem24,
            this.layoutControlItem23});
            this.layoutControlGroup12.Location = new System.Drawing.Point(0, 60);
            this.layoutControlGroup12.Name = "layoutControlGroup12";
            this.layoutControlGroup12.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup12.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup12.Size = new System.Drawing.Size(1097, 156);
            this.layoutControlGroup12.Text = "Customer Address";
            // 
            // layoutControlItem15
            // 
            this.layoutControlItem15.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem15.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem15.Control = this.txtCustOfficeTitle;
            this.layoutControlItem15.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem15.Name = "layoutControlItem15";
            this.layoutControlItem15.Size = new System.Drawing.Size(394, 30);
            this.layoutControlItem15.Text = "OfficeTitle";
            this.layoutControlItem15.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem25
            // 
            this.layoutControlItem25.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem25.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem25.Control = this.txtCustCountry;
            this.layoutControlItem25.Location = new System.Drawing.Point(394, 95);
            this.layoutControlItem25.Name = "layoutControlItem25";
            this.layoutControlItem25.Size = new System.Drawing.Size(695, 30);
            this.layoutControlItem25.Text = "Country";
            this.layoutControlItem25.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem14
            // 
            this.layoutControlItem14.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem14.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem14.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.layoutControlItem14.Control = this.txtCustStreetAddress;
            this.layoutControlItem14.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem14.Name = "layoutControlItem14";
            this.layoutControlItem14.Size = new System.Drawing.Size(1089, 65);
            this.layoutControlItem14.Text = "Street";
            this.layoutControlItem14.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem24
            // 
            this.layoutControlItem24.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem24.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem24.Control = this.txtCustEmirate;
            this.layoutControlItem24.Location = new System.Drawing.Point(0, 95);
            this.layoutControlItem24.Name = "layoutControlItem24";
            this.layoutControlItem24.Size = new System.Drawing.Size(394, 30);
            this.layoutControlItem24.Text = "Emirate";
            this.layoutControlItem24.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem23
            // 
            this.layoutControlItem23.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem23.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem23.Control = this.txtCustFlatNo;
            this.layoutControlItem23.Location = new System.Drawing.Point(394, 0);
            this.layoutControlItem23.Name = "layoutControlItem23";
            this.layoutControlItem23.Size = new System.Drawing.Size(695, 30);
            this.layoutControlItem23.Text = "FlatNumber";
            this.layoutControlItem23.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem13
            // 
            this.layoutControlItem13.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem13.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem13.Control = this.txtCustTRNNo;
            this.layoutControlItem13.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem13.Name = "layoutControlItem13";
            this.layoutControlItem13.Padding = new DevExpress.XtraLayout.Utils.Padding(6, 3, 3, 3);
            this.layoutControlItem13.Size = new System.Drawing.Size(398, 30);
            this.layoutControlItem13.Text = "TRN No";
            this.layoutControlItem13.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem26
            // 
            this.layoutControlItem26.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem26.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem26.Control = this.txtCustContactNo;
            this.layoutControlItem26.Location = new System.Drawing.Point(398, 30);
            this.layoutControlItem26.Name = "layoutControlItem26";
            this.layoutControlItem26.Size = new System.Drawing.Size(699, 30);
            this.layoutControlItem26.Text = "Contact No";
            this.layoutControlItem26.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlGroup15
            // 
            this.layoutControlGroup15.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem34,
            this.layoutControlItem35,
            this.layoutControlItem36});
            this.layoutControlGroup15.Location = new System.Drawing.Point(0, 216);
            this.layoutControlGroup15.Name = "layoutControlGroup15";
            this.layoutControlGroup15.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup15.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.layoutControlGroup15.Size = new System.Drawing.Size(1097, 276);
            this.layoutControlGroup15.Text = "Different Payer Info";
            // 
            // layoutControlItem34
            // 
            this.layoutControlItem34.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem34.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem34.Control = this.txtAlternatePayerName;
            this.layoutControlItem34.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem34.Name = "layoutControlItem34";
            this.layoutControlItem34.Size = new System.Drawing.Size(392, 30);
            this.layoutControlItem34.Text = "Alternate Payer";
            this.layoutControlItem34.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem35
            // 
            this.layoutControlItem35.Control = this.ckbIsDeclarationReceived;
            this.layoutControlItem35.Location = new System.Drawing.Point(392, 0);
            this.layoutControlItem35.Name = "layoutControlItem35";
            this.layoutControlItem35.Size = new System.Drawing.Size(693, 30);
            this.layoutControlItem35.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem35.TextVisible = false;
            // 
            // layoutControlItem36
            // 
            this.layoutControlItem36.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem36.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem36.Control = this.txtPayerNotes;
            this.layoutControlItem36.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem36.Name = "layoutControlItem36";
            this.layoutControlItem36.Size = new System.Drawing.Size(1085, 211);
            this.layoutControlItem36.Text = "Payer Notes";
            this.layoutControlItem36.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlGroup16
            // 
            this.layoutControlGroup16.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup17,
            this.layoutControlGroup19});
            this.layoutControlGroup16.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup16.Name = "layoutControlGroup16";
            this.layoutControlGroup16.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup16.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlGroup16.Text = "Financial Info";
            // 
            // layoutControlGroup17
            // 
            this.layoutControlGroup17.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem41,
            this.layoutControlItem40,
            this.layoutControlItem43,
            this.layoutControlItem42,
            this.layoutControlItem6,
            this.lciPaymentRcvdPercntage});
            this.layoutControlGroup17.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup17.Name = "layoutControlGroup17";
            this.layoutControlGroup17.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup17.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup17.Size = new System.Drawing.Size(1097, 121);
            this.layoutControlGroup17.Text = "Project Info";
            // 
            // layoutControlItem41
            // 
            this.layoutControlItem41.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem41.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem41.Control = this.ldtProjCurrency;
            this.layoutControlItem41.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem41.Name = "layoutControlItem41";
            this.layoutControlItem41.Size = new System.Drawing.Size(404, 30);
            this.layoutControlItem41.Text = "Currency";
            this.layoutControlItem41.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem40
            // 
            this.layoutControlItem40.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem40.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem40.Control = this.txtProjectValue;
            this.layoutControlItem40.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem40.Name = "layoutControlItem40";
            this.layoutControlItem40.Size = new System.Drawing.Size(404, 30);
            this.layoutControlItem40.Text = "Project Value";
            this.layoutControlItem40.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem43
            // 
            this.layoutControlItem43.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem43.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem43.Control = this.txtProjCurrencyRate;
            this.layoutControlItem43.Location = new System.Drawing.Point(404, 0);
            this.layoutControlItem43.Name = "layoutControlItem43";
            this.layoutControlItem43.Size = new System.Drawing.Size(685, 30);
            this.layoutControlItem43.Text = "Rate";
            this.layoutControlItem43.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem42
            // 
            this.layoutControlItem42.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem42.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem42.Control = this.txtProjectFunctionalValue;
            this.layoutControlItem42.Location = new System.Drawing.Point(404, 30);
            this.layoutControlItem42.Name = "layoutControlItem42";
            this.layoutControlItem42.Size = new System.Drawing.Size(685, 30);
            this.layoutControlItem42.Text = "Functional Value";
            this.layoutControlItem42.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem6.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem6.Control = this.txtSumOfPymntReceived;
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 60);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(404, 30);
            this.layoutControlItem6.Text = "Total Received";
            this.layoutControlItem6.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciPaymentRcvdPercntage
            // 
            this.lciPaymentRcvdPercntage.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciPaymentRcvdPercntage.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciPaymentRcvdPercntage.Control = this.txtPaymentRcvdPercntage;
            this.lciPaymentRcvdPercntage.Location = new System.Drawing.Point(404, 60);
            this.lciPaymentRcvdPercntage.Name = "lciPaymentRcvdPercntage";
            this.lciPaymentRcvdPercntage.Size = new System.Drawing.Size(685, 30);
            this.lciPaymentRcvdPercntage.Text = "PaymentRcvd%";
            this.lciPaymentRcvdPercntage.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlGroup19
            // 
            this.layoutControlGroup19.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem33,
            this.layoutControlItem44});
            this.layoutControlGroup19.Location = new System.Drawing.Point(0, 121);
            this.layoutControlGroup19.Name = "layoutControlGroup19";
            this.layoutControlGroup19.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup19.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup19.Size = new System.Drawing.Size(1097, 371);
            this.layoutControlGroup19.Text = "Payment Terms";
            // 
            // layoutControlItem33
            // 
            this.layoutControlItem33.Control = this.standaloneBarDockControl1;
            this.layoutControlItem33.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem33.Name = "layoutControlItem33";
            this.layoutControlItem33.Size = new System.Drawing.Size(1089, 45);
            this.layoutControlItem33.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem33.TextVisible = false;
            // 
            // layoutControlItem44
            // 
            this.layoutControlItem44.Control = this.gcPaymentTerms;
            this.layoutControlItem44.Location = new System.Drawing.Point(0, 45);
            this.layoutControlItem44.Name = "layoutControlItem44";
            this.layoutControlItem44.Size = new System.Drawing.Size(1089, 295);
            this.layoutControlItem44.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem44.TextVisible = false;
            // 
            // layoutControlGroup20
            // 
            this.layoutControlGroup20.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem51,
            this.layoutControlItem47,
            this.layoutControlItem48,
            this.layoutControlItem49,
            this.layoutControlItem45,
            this.simpleSeparator1,
            this.layoutControlItem46,
            this.layoutControlItem27,
            this.layoutControlItem58,
            this.simpleSeparator4,
            this.layoutControlItem50,
            this.lciContSignToOFA,
            this.lciContSignToSIC,
            this.lciContSignToFIC,
            this.lciDIPtoDIC,
            this.layoutControlItem53,
            this.lciDICtoFIC,
            this.layoutControlItem68,
            this.lciSBOSheetPRRaisedDt,
            this.lciBRFDATE,
            this.layoutControlItem61,
            this.dsssssssssfsd,
            this.layoutControlItem60,
            this.lciEngDeadLineDate,
            this.layoutControlItem55,
            this.lciTriggerDate,
            this.layoutControlItem59,
            this.layoutControlItem52,
            this.layoutControlItem30,
            this.lciLDSAsPerPC,
            this.emptySpaceItem5});
            this.layoutControlGroup20.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup20.Name = "layoutControlGroup20";
            this.layoutControlGroup20.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup20.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlGroup20.Text = "Other Specs";
            // 
            // layoutControlItem51
            // 
            this.layoutControlItem51.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem51.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.layoutControlItem51.Control = this.ckbPanaltyApplicable;
            this.layoutControlItem51.Location = new System.Drawing.Point(0, 183);
            this.layoutControlItem51.MinSize = new System.Drawing.Size(25, 25);
            this.layoutControlItem51.Name = "layoutControlItem51";
            this.layoutControlItem51.Size = new System.Drawing.Size(29, 60);
            this.layoutControlItem51.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem51.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem51.TextVisible = false;
            // 
            // layoutControlItem47
            // 
            this.layoutControlItem47.Control = this.txtSheetColor;
            this.layoutControlItem47.Location = new System.Drawing.Point(518, 276);
            this.layoutControlItem47.Name = "layoutControlItem47";
            this.layoutControlItem47.Size = new System.Drawing.Size(579, 216);
            this.layoutControlItem47.Text = "Sheet Color";
            this.layoutControlItem47.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem47.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem48
            // 
            this.layoutControlItem48.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem48.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem48.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.layoutControlItem48.Control = this.txtPanaltyNotes;
            this.layoutControlItem48.Location = new System.Drawing.Point(29, 183);
            this.layoutControlItem48.Name = "layoutControlItem48";
            this.layoutControlItem48.Size = new System.Drawing.Size(409, 60);
            this.layoutControlItem48.Text = "Panelty Notes";
            this.layoutControlItem48.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem49
            // 
            this.layoutControlItem49.Control = this.ckbInspectionRequired;
            this.layoutControlItem49.Location = new System.Drawing.Point(0, 3);
            this.layoutControlItem49.MinSize = new System.Drawing.Size(25, 25);
            this.layoutControlItem49.Name = "layoutControlItem49";
            this.layoutControlItem49.Size = new System.Drawing.Size(29, 60);
            this.layoutControlItem49.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem49.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem49.TextVisible = false;
            // 
            // layoutControlItem45
            // 
            this.layoutControlItem45.Control = this.txtSteelColor;
            this.layoutControlItem45.Location = new System.Drawing.Point(0, 276);
            this.layoutControlItem45.Name = "layoutControlItem45";
            this.layoutControlItem45.Size = new System.Drawing.Size(518, 216);
            this.layoutControlItem45.Text = "Steel Color";
            this.layoutControlItem45.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem45.TextSize = new System.Drawing.Size(122, 16);
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 0);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1097, 3);
            // 
            // layoutControlItem46
            // 
            this.layoutControlItem46.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem46.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem46.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.layoutControlItem46.Control = this.txtInspectionNotes;
            this.layoutControlItem46.Location = new System.Drawing.Point(29, 3);
            this.layoutControlItem46.Name = "layoutControlItem46";
            this.layoutControlItem46.Size = new System.Drawing.Size(409, 60);
            this.layoutControlItem46.Text = "Inspection Notes";
            this.layoutControlItem46.TextLocation = DevExpress.Utils.Locations.Left;
            this.layoutControlItem46.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem27
            // 
            this.layoutControlItem27.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem27.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem27.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.layoutControlItem27.Control = this.txtSpecialPaintNotes;
            this.layoutControlItem27.Location = new System.Drawing.Point(29, 63);
            this.layoutControlItem27.Name = "layoutControlItem27";
            this.layoutControlItem27.Size = new System.Drawing.Size(409, 120);
            this.layoutControlItem27.Text = "Special Paint Notes";
            this.layoutControlItem27.TextLocation = DevExpress.Utils.Locations.Left;
            this.layoutControlItem27.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem58
            // 
            this.layoutControlItem58.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem58.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem58.Control = this.dtpCycleEndDate;
            this.layoutControlItem58.Location = new System.Drawing.Point(768, 213);
            this.layoutControlItem58.Name = "layoutControlItem58";
            this.layoutControlItem58.Size = new System.Drawing.Size(329, 30);
            this.layoutControlItem58.Text = "Cycle EndDate";
            this.layoutControlItem58.TextSize = new System.Drawing.Size(122, 16);
            // 
            // simpleSeparator4
            // 
            this.simpleSeparator4.AllowHotTrack = false;
            this.simpleSeparator4.Location = new System.Drawing.Point(0, 273);
            this.simpleSeparator4.Name = "simpleSeparator4";
            this.simpleSeparator4.Size = new System.Drawing.Size(1097, 3);
            // 
            // layoutControlItem50
            // 
            this.layoutControlItem50.Control = this.ckbSpecialPaintReqd;
            this.layoutControlItem50.Location = new System.Drawing.Point(0, 63);
            this.layoutControlItem50.MinSize = new System.Drawing.Size(25, 25);
            this.layoutControlItem50.Name = "layoutControlItem50";
            this.layoutControlItem50.Size = new System.Drawing.Size(29, 120);
            this.layoutControlItem50.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem50.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem50.TextVisible = false;
            // 
            // lciContSignToOFA
            // 
            this.lciContSignToOFA.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciContSignToOFA.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciContSignToOFA.Control = this.txtContSignToOFA;
            this.lciContSignToOFA.Location = new System.Drawing.Point(29, 243);
            this.lciContSignToOFA.Name = "lciContSignToOFA";
            this.lciContSignToOFA.Size = new System.Drawing.Size(216, 30);
            this.lciContSignToOFA.Text = "ContSignToOFA";
            this.lciContSignToOFA.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciContSignToSIC
            // 
            this.lciContSignToSIC.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciContSignToSIC.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciContSignToSIC.Control = this.txtContSignToSIC;
            this.lciContSignToSIC.Location = new System.Drawing.Point(438, 243);
            this.lciContSignToSIC.Name = "lciContSignToSIC";
            this.lciContSignToSIC.Size = new System.Drawing.Size(216, 30);
            this.lciContSignToSIC.Text = "ContSignToSIC";
            this.lciContSignToSIC.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciContSignToFIC
            // 
            this.lciContSignToFIC.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciContSignToFIC.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciContSignToFIC.Control = this.txtContSignToFIC;
            this.lciContSignToFIC.Location = new System.Drawing.Point(245, 243);
            this.lciContSignToFIC.Name = "lciContSignToFIC";
            this.lciContSignToFIC.Size = new System.Drawing.Size(193, 30);
            this.lciContSignToFIC.Text = "ContSignToFIC";
            this.lciContSignToFIC.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciContSignToFIC.TextSize = new System.Drawing.Size(85, 16);
            this.lciContSignToFIC.TextToControlDistance = 5;
            // 
            // lciDIPtoDIC
            // 
            this.lciDIPtoDIC.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciDIPtoDIC.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciDIPtoDIC.Control = this.txtDIPtoDIC;
            this.lciDIPtoDIC.Location = new System.Drawing.Point(654, 243);
            this.lciDIPtoDIC.Name = "lciDIPtoDIC";
            this.lciDIPtoDIC.Size = new System.Drawing.Size(238, 30);
            this.lciDIPtoDIC.Text = "DIPtoDIC";
            this.lciDIPtoDIC.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem53
            // 
            this.layoutControlItem53.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem53.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem53.Control = this.dtpContractLapseDate;
            this.layoutControlItem53.Location = new System.Drawing.Point(438, 183);
            this.layoutControlItem53.Name = "layoutControlItem53";
            this.layoutControlItem53.Size = new System.Drawing.Size(330, 30);
            this.layoutControlItem53.Text = "Contract Lapse Date";
            this.layoutControlItem53.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciDICtoFIC
            // 
            this.lciDICtoFIC.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciDICtoFIC.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciDICtoFIC.Control = this.txtDICtoFIC;
            this.lciDICtoFIC.Location = new System.Drawing.Point(892, 243);
            this.lciDICtoFIC.Name = "lciDICtoFIC";
            this.lciDICtoFIC.Size = new System.Drawing.Size(205, 30);
            this.lciDICtoFIC.Text = "DICtoFIC";
            this.lciDICtoFIC.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem68
            // 
            this.layoutControlItem68.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem68.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem68.Control = this.dtpSBOSheetETADt;
            this.layoutControlItem68.Location = new System.Drawing.Point(438, 33);
            this.layoutControlItem68.Name = "layoutControlItem68";
            this.layoutControlItem68.Size = new System.Drawing.Size(328, 30);
            this.layoutControlItem68.Text = "SBOSheetETADt";
            this.layoutControlItem68.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciSBOSheetPRRaisedDt
            // 
            this.lciSBOSheetPRRaisedDt.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciSBOSheetPRRaisedDt.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciSBOSheetPRRaisedDt.Control = this.dtpSBOSheetPRRaisedDt;
            this.lciSBOSheetPRRaisedDt.Location = new System.Drawing.Point(766, 33);
            this.lciSBOSheetPRRaisedDt.Name = "lciSBOSheetPRRaisedDt";
            this.lciSBOSheetPRRaisedDt.Size = new System.Drawing.Size(331, 30);
            this.lciSBOSheetPRRaisedDt.Text = "SBOSheetPRRaisedDt";
            this.lciSBOSheetPRRaisedDt.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciBRFDATE
            // 
            this.lciBRFDATE.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciBRFDATE.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciBRFDATE.Control = this.dtpBRFDate;
            this.lciBRFDATE.Location = new System.Drawing.Point(766, 3);
            this.lciBRFDATE.Name = "lciBRFDATE";
            this.lciBRFDATE.Size = new System.Drawing.Size(331, 30);
            this.lciBRFDATE.Text = "BRF Date";
            this.lciBRFDATE.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem61
            // 
            this.layoutControlItem61.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem61.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem61.Control = this.txtBRFRev;
            this.layoutControlItem61.Location = new System.Drawing.Point(438, 3);
            this.layoutControlItem61.Name = "layoutControlItem61";
            this.layoutControlItem61.Size = new System.Drawing.Size(328, 30);
            this.layoutControlItem61.Text = "BRF REV";
            this.layoutControlItem61.TextSize = new System.Drawing.Size(122, 16);
            // 
            // dsssssssssfsd
            // 
            this.dsssssssssfsd.AppearanceItemCaption.Options.UseTextOptions = true;
            this.dsssssssssfsd.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.dsssssssssfsd.Control = this.dtpPOSignedDate;
            this.dsssssssssfsd.Location = new System.Drawing.Point(438, 63);
            this.dsssssssssfsd.Name = "dsssssssssfsd";
            this.dsssssssssfsd.OptionsToolTip.ToolTip = "Contract / PO Signed Date";
            this.dsssssssssfsd.Size = new System.Drawing.Size(330, 30);
            this.dsssssssssfsd.Text = "Cont/PO Signed Date";
            this.dsssssssssfsd.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem60
            // 
            this.layoutControlItem60.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem60.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem60.Control = this.txtContApprDdlnWeeks;
            this.layoutControlItem60.Location = new System.Drawing.Point(768, 63);
            this.layoutControlItem60.Name = "layoutControlItem60";
            this.layoutControlItem60.OptionsToolTip.ToolTip = "Contract Approval DeadLine in Weeks";
            this.layoutControlItem60.Size = new System.Drawing.Size(329, 30);
            this.layoutControlItem60.Text = "ContAppDdLn_Wks";
            this.layoutControlItem60.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciEngDeadLineDate
            // 
            this.lciEngDeadLineDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciEngDeadLineDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciEngDeadLineDate.Control = this.dtpEngDeadLineDate;
            this.lciEngDeadLineDate.Location = new System.Drawing.Point(438, 93);
            this.lciEngDeadLineDate.Name = "lciEngDeadLineDate";
            this.lciEngDeadLineDate.Size = new System.Drawing.Size(330, 30);
            this.lciEngDeadLineDate.Text = "EngDeadLineDate";
            this.lciEngDeadLineDate.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem55
            // 
            this.layoutControlItem55.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem55.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem55.Control = this.dtpContApprDdlnDate;
            this.layoutControlItem55.CustomizationFormText = "Cntrct Aprvll Deadline";
            this.layoutControlItem55.Location = new System.Drawing.Point(768, 93);
            this.layoutControlItem55.Name = "layoutControlItem55";
            this.layoutControlItem55.OptionsToolTip.ToolTip = "Contract Approval DeadLine Date";
            this.layoutControlItem55.Size = new System.Drawing.Size(329, 30);
            this.layoutControlItem55.Text = "ContApprDdln_Date";
            this.layoutControlItem55.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciTriggerDate
            // 
            this.lciTriggerDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciTriggerDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciTriggerDate.Control = this.dtpTriggerDate;
            this.lciTriggerDate.Location = new System.Drawing.Point(438, 123);
            this.lciTriggerDate.Name = "lciTriggerDate";
            this.lciTriggerDate.Size = new System.Drawing.Size(330, 30);
            this.lciTriggerDate.Text = "TriggerDate";
            this.lciTriggerDate.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem59
            // 
            this.layoutControlItem59.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem59.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem59.Control = this.dtpFabricationDdlnDate;
            this.layoutControlItem59.Location = new System.Drawing.Point(438, 153);
            this.layoutControlItem59.Name = "layoutControlItem59";
            this.layoutControlItem59.OptionsToolTip.ToolTip = "Fabrication Trigger DeadLine Date";
            this.layoutControlItem59.Size = new System.Drawing.Size(659, 30);
            this.layoutControlItem59.Text = "FabDeadLine";
            this.layoutControlItem59.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem52
            // 
            this.layoutControlItem52.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem52.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem52.Control = this.txtDeliveryWeeks;
            this.layoutControlItem52.Location = new System.Drawing.Point(768, 123);
            this.layoutControlItem52.Name = "layoutControlItem52";
            this.layoutControlItem52.OptionsToolTip.ToolTip = "Fabricatoin Delivery Weeks";
            this.layoutControlItem52.Size = new System.Drawing.Size(329, 30);
            this.layoutControlItem52.Text = "DeliveryWeeks";
            this.layoutControlItem52.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem30
            // 
            this.layoutControlItem30.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem30.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem30.Control = this.dtpCycleStartDate;
            this.layoutControlItem30.Location = new System.Drawing.Point(438, 213);
            this.layoutControlItem30.Name = "layoutControlItem30";
            this.layoutControlItem30.Size = new System.Drawing.Size(330, 30);
            this.layoutControlItem30.Text = "Cycle StartDate";
            this.layoutControlItem30.TextSize = new System.Drawing.Size(122, 16);
            // 
            // lciLDSAsPerPC
            // 
            this.lciLDSAsPerPC.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLDSAsPerPC.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLDSAsPerPC.Control = this.dtpLDSAsPerPC;
            this.lciLDSAsPerPC.Location = new System.Drawing.Point(768, 183);
            this.lciLDSAsPerPC.Name = "lciLDSAsPerPC";
            this.lciLDSAsPerPC.Size = new System.Drawing.Size(329, 30);
            this.lciLDSAsPerPC.Text = "LDSAsPerPC";
            this.lciLDSAsPerPC.TextSize = new System.Drawing.Size(122, 16);
            // 
            // emptySpaceItem5
            // 
            this.emptySpaceItem5.AllowHotTrack = false;
            this.emptySpaceItem5.Location = new System.Drawing.Point(0, 243);
            this.emptySpaceItem5.Name = "emptySpaceItem5";
            this.emptySpaceItem5.Size = new System.Drawing.Size(29, 30);
            this.emptySpaceItem5.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlGroup3
            // 
            this.layoutControlGroup3.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem39});
            this.layoutControlGroup3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup3.Name = "layoutControlGroup3";
            this.layoutControlGroup3.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup3.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlGroup3.Text = "SubContract Info";
            // 
            // layoutControlItem39
            // 
            this.layoutControlItem39.Control = this.gcSubContractPaymnts;
            this.layoutControlItem39.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem39.Name = "layoutControlItem39";
            this.layoutControlItem39.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlItem39.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem39.TextVisible = false;
            // 
            // layoutControlGroup13
            // 
            this.layoutControlGroup13.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem16,
            this.emptySpaceItem8,
            this.layoutControlItem17,
            this.layoutControlItem18,
            this.layoutControlItem19});
            this.layoutControlGroup13.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup13.Name = "layoutControlGroup13";
            this.layoutControlGroup13.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup13.Size = new System.Drawing.Size(1097, 492);
            this.layoutControlGroup13.Text = "Audit Trail Info";
            this.layoutControlGroup13.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItem16
            // 
            this.layoutControlItem16.Control = this.txtCreatedBy;
            this.layoutControlItem16.CustomizationFormText = "Created By";
            this.layoutControlItem16.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem16.Name = "layoutControlItem16";
            this.layoutControlItem16.Size = new System.Drawing.Size(398, 30);
            this.layoutControlItem16.Text = "Created By";
            this.layoutControlItem16.TextSize = new System.Drawing.Size(122, 16);
            // 
            // emptySpaceItem8
            // 
            this.emptySpaceItem8.AllowHotTrack = false;
            this.emptySpaceItem8.Location = new System.Drawing.Point(0, 60);
            this.emptySpaceItem8.Name = "emptySpaceItem8";
            this.emptySpaceItem8.Size = new System.Drawing.Size(1097, 432);
            this.emptySpaceItem8.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem17
            // 
            this.layoutControlItem17.Control = this.dtpCreatedDate;
            this.layoutControlItem17.CustomizationFormText = "Created Date";
            this.layoutControlItem17.Location = new System.Drawing.Point(398, 0);
            this.layoutControlItem17.Name = "layoutControlItem17";
            this.layoutControlItem17.Size = new System.Drawing.Size(699, 30);
            this.layoutControlItem17.Text = "Created Date";
            this.layoutControlItem17.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem18
            // 
            this.layoutControlItem18.Control = this.txtUpdatedBy;
            this.layoutControlItem18.CustomizationFormText = "Updated By";
            this.layoutControlItem18.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem18.Name = "layoutControlItem18";
            this.layoutControlItem18.Size = new System.Drawing.Size(398, 30);
            this.layoutControlItem18.Text = "Updated By";
            this.layoutControlItem18.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem19
            // 
            this.layoutControlItem19.Control = this.dtpUpdatedDate;
            this.layoutControlItem19.CustomizationFormText = "Updated Date";
            this.layoutControlItem19.Location = new System.Drawing.Point(398, 30);
            this.layoutControlItem19.Name = "layoutControlItem19";
            this.layoutControlItem19.Size = new System.Drawing.Size(699, 30);
            this.layoutControlItem19.Text = "Updated Date";
            this.layoutControlItem19.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem32
            // 
            this.layoutControlItem32.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem32.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem32.Control = this.cmbProjectType;
            this.layoutControlItem32.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItem32.Name = "layoutControlItem32";
            this.layoutControlItem32.Padding = new DevExpress.XtraLayout.Utils.Padding(7, 3, 3, 3);
            this.layoutControlItem32.Size = new System.Drawing.Size(422, 30);
            this.layoutControlItem32.Text = "Project Type";
            this.layoutControlItem32.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem32.TextSize = new System.Drawing.Size(72, 16);
            this.layoutControlItem32.TextToControlDistance = 5;
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem5.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem5.Control = this.dtpJobEnteredDate;
            this.layoutControlItem5.Location = new System.Drawing.Point(1263, 0);
            this.layoutControlItem5.MaxSize = new System.Drawing.Size(286, 30);
            this.layoutControlItem5.MinSize = new System.Drawing.Size(286, 30);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(286, 30);
            this.layoutControlItem5.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem5.Text = "Job Entered Date";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem31
            // 
            this.layoutControlItem31.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem31.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem31.Control = this.txtProjectName;
            this.layoutControlItem31.Location = new System.Drawing.Point(422, 30);
            this.layoutControlItem31.Name = "layoutControlItem31";
            this.layoutControlItem31.Padding = new DevExpress.XtraLayout.Utils.Padding(20, 3, 3, 3);
            this.layoutControlItem31.Size = new System.Drawing.Size(1127, 30);
            this.layoutControlItem31.Text = "Project Name";
            this.layoutControlItem31.TextSize = new System.Drawing.Size(122, 16);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem3.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem3.Control = this.ldtProjectEngineer;
            this.layoutControlItem3.Location = new System.Drawing.Point(422, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Padding = new DevExpress.XtraLayout.Utils.Padding(20, 3, 3, 3);
            this.layoutControlItem3.Size = new System.Drawing.Size(373, 30);
            this.layoutControlItem3.Text = "PMD Engineer";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(122, 16);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(795, 0);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(468, 30);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lciManualJobNo
            // 
            this.lciManualJobNo.Control = this.txtManualJobNumber;
            this.lciManualJobNo.Location = new System.Drawing.Point(304, 0);
            this.lciManualJobNo.Name = "lciManualJobNo";
            this.lciManualJobNo.Size = new System.Drawing.Size(118, 30);
            this.lciManualJobNo.Text = "JobNumer";
            this.lciManualJobNo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciManualJobNo.TextSize = new System.Drawing.Size(57, 16);
            this.lciManualJobNo.TextToControlDistance = 5;
            this.lciManualJobNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciFabCompDdlnDate
            // 
            this.lciFabCompDdlnDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciFabCompDdlnDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciFabCompDdlnDate.Control = this.dtpFabCompDdlnDate;
            this.lciFabCompDdlnDate.Location = new System.Drawing.Point(422, 609);
            this.lciFabCompDdlnDate.Name = "lciFabCompDdlnDate";
            this.lciFabCompDdlnDate.Size = new System.Drawing.Size(1127, 30);
            this.lciFabCompDdlnDate.Text = "FabCompDdlnDate";
            this.lciFabCompDdlnDate.TextSize = new System.Drawing.Size(122, 16);
            this.lciFabCompDdlnDate.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // xtpBuildingsInfo
            // 
            this.xtpBuildingsInfo.Controls.Add(this.layoutControl5);
            this.xtpBuildingsInfo.Name = "xtpBuildingsInfo";
            this.xtpBuildingsInfo.Size = new System.Drawing.Size(1555, 651);
            this.xtpBuildingsInfo.Text = "Buildings Info";
            // 
            // layoutControl5
            // 
            this.layoutControl5.Controls.Add(this.gcBuildings);
            this.layoutControl5.Controls.Add(this.sabdcBuildings);
            this.layoutControl5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl5.Location = new System.Drawing.Point(0, 0);
            this.layoutControl5.Name = "layoutControl5";
            this.layoutControl5.Root = this.layoutControlGroup8;
            this.layoutControl5.Size = new System.Drawing.Size(1555, 651);
            this.layoutControl5.TabIndex = 0;
            this.layoutControl5.Text = "layoutControl5";
            // 
            // layoutControlGroup8
            // 
            this.layoutControlGroup8.AppearanceGroup.BackColor = System.Drawing.Color.Transparent;
            this.layoutControlGroup8.AppearanceGroup.Options.UseBackColor = true;
            this.layoutControlGroup8.AppearanceTabPage.PageClient.BackColor = System.Drawing.Color.Transparent;
            this.layoutControlGroup8.AppearanceTabPage.PageClient.BorderColor = System.Drawing.Color.Transparent;
            this.layoutControlGroup8.AppearanceTabPage.PageClient.Options.UseBackColor = true;
            this.layoutControlGroup8.AppearanceTabPage.PageClient.Options.UseBorderColor = true;
            this.layoutControlGroup8.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup8.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem22,
            this.layoutControlItem2});
            this.layoutControlGroup8.Name = "Root";
            this.layoutControlGroup8.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup8.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup8.Size = new System.Drawing.Size(1555, 651);
            this.layoutControlGroup8.TextVisible = false;
            // 
            // layoutControlItem22
            // 
            this.layoutControlItem22.Control = this.sabdcBuildings;
            this.layoutControlItem22.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem22.Name = "layoutControlItem22";
            this.layoutControlItem22.Size = new System.Drawing.Size(1553, 45);
            this.layoutControlItem22.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem22.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.gcBuildings;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 45);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1553, 604);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // txtAreaCode
            // 
            this.txtAreaCode.Location = new System.Drawing.Point(665, 7);
            this.txtAreaCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAreaCode.Name = "txtAreaCode";
            this.txtAreaCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.txtAreaCode.Properties.Appearance.Options.UseFont = true;
            this.txtAreaCode.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtAreaCode.Properties.MaxLength = 2;
            this.txtAreaCode.Properties.ReadOnly = true;
            this.txtAreaCode.Size = new System.Drawing.Size(50, 24);
            this.txtAreaCode.StyleController = this.lytBasePanel;
            this.txtAreaCode.TabIndex = 4;
            this.txtAreaCode.EditValueChanged += new System.EventHandler(this.txtAreaCode_EditValueChanged);
            // 
            // txtJobCode
            // 
            this.txtJobCode.Location = new System.Drawing.Point(815, 7);
            this.txtJobCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtJobCode.Name = "txtJobCode";
            this.txtJobCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.txtJobCode.Properties.Appearance.Options.UseFont = true;
            this.txtJobCode.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtJobCode.Properties.ReadOnly = true;
            this.txtJobCode.Size = new System.Drawing.Size(168, 24);
            this.txtJobCode.StyleController = this.lytBasePanel;
            this.txtJobCode.TabIndex = 4;
            // 
            // txtJobRevision
            // 
            this.txtJobRevision.EditValue = "0";
            this.txtJobRevision.Location = new System.Drawing.Point(1058, 7);
            this.txtJobRevision.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtJobRevision.Name = "txtJobRevision";
            this.txtJobRevision.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtJobRevision.Properties.Appearance.Options.UseFont = true;
            this.txtJobRevision.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtJobRevision.Size = new System.Drawing.Size(69, 24);
            this.txtJobRevision.StyleController = this.lytBasePanel;
            this.txtJobRevision.TabIndex = 8;
            // 
            // ckbIsActive
            // 
            this.ckbIsActive.Location = new System.Drawing.Point(1202, 7);
            this.ckbIsActive.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsActive.Name = "ckbIsActive";
            this.ckbIsActive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ckbIsActive.Properties.Appearance.Options.UseFont = true;
            this.ckbIsActive.Properties.Caption = "";
            this.ckbIsActive.Size = new System.Drawing.Size(78, 19);
            this.ckbIsActive.StyleController = this.lytBasePanel;
            this.ckbIsActive.TabIndex = 19;
            // 
            // layoutControlGroup6
            // 
            this.layoutControlGroup6.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup6.Name = "layoutControlGroup6";
            this.layoutControlGroup6.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup6.Size = new System.Drawing.Size(1157, 593);
            this.layoutControlGroup6.Text = "Phases";
            // 
            // layoutControlGroup7
            // 
            this.layoutControlGroup7.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup7.Name = "layoutControlGroup7";
            this.layoutControlGroup7.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup7.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup7.Size = new System.Drawing.Size(1335, 587);
            this.layoutControlGroup7.Text = "Buildings";
            this.layoutControlGroup7.TextLocation = DevExpress.Utils.Locations.Right;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.AppearanceTabPage.Header.BackColor = System.Drawing.Color.DarkKhaki;
            this.lytGpBasePanel.AppearanceTabPage.Header.BackColor2 = System.Drawing.Color.AliceBlue;
            this.lytGpBasePanel.AppearanceTabPage.Header.Options.UseBackColor = true;
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciJobNumber,
            this.lciJobRevision,
            this.lciIsActive,
            this.emptySpaceItem6,
            this.emptySpaceItem4,
            this.simpleSeparator3,
            this.simpleSeparator2,
            this.layoutControlItem1,
            this.layoutControlItem28,
            this.layoutControlItem29});
            this.lytGpBasePanel.Name = "Root";
            this.lytGpBasePanel.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.lytGpBasePanel.Size = new System.Drawing.Size(1557, 714);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // lciJobNumber
            // 
            this.lciJobNumber.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciJobNumber.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciJobNumber.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciJobNumber.Control = this.txtJobCode;
            this.lciJobNumber.ControlAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.lciJobNumber.CustomizationFormText = "Job Code";
            this.lciJobNumber.Location = new System.Drawing.Point(717, 3);
            this.lciJobNumber.Name = "lciJobNumber";
            this.lciJobNumber.Padding = new DevExpress.XtraLayout.Utils.Padding(40, 3, 3, 3);
            this.lciJobNumber.Size = new System.Drawing.Size(268, 32);
            this.lciJobNumber.Text = "Job Code";
            this.lciJobNumber.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciJobNumber.TextSize = new System.Drawing.Size(52, 16);
            this.lciJobNumber.TextToControlDistance = 5;
            // 
            // lciJobRevision
            // 
            this.lciJobRevision.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciJobRevision.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciJobRevision.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciJobRevision.Control = this.txtJobRevision;
            this.lciJobRevision.ControlAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.lciJobRevision.CustomizationFormText = "JobRevision";
            this.lciJobRevision.Location = new System.Drawing.Point(985, 3);
            this.lciJobRevision.Name = "lciJobRevision";
            this.lciJobRevision.Size = new System.Drawing.Size(144, 32);
            this.lciJobRevision.Text = "JobRevision";
            this.lciJobRevision.TextSize = new System.Drawing.Size(66, 16);
            // 
            // lciIsActive
            // 
            this.lciIsActive.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciIsActive.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciIsActive.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciIsActive.Control = this.ckbIsActive;
            this.lciIsActive.ControlAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.lciIsActive.CustomizationFormText = "IsActive";
            this.lciIsActive.Location = new System.Drawing.Point(1129, 3);
            this.lciIsActive.Name = "lciIsActive";
            this.lciIsActive.Size = new System.Drawing.Size(153, 32);
            this.lciIsActive.Text = "IsActive";
            this.lciIsActive.TextSize = new System.Drawing.Size(66, 16);
            // 
            // emptySpaceItem6
            // 
            this.emptySpaceItem6.AllowHotTrack = false;
            this.emptySpaceItem6.Location = new System.Drawing.Point(1282, 0);
            this.emptySpaceItem6.Name = "emptySpaceItem6";
            this.emptySpaceItem6.Size = new System.Drawing.Size(273, 38);
            this.emptySpaceItem6.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem4
            // 
            this.emptySpaceItem4.AllowHotTrack = false;
            this.emptySpaceItem4.Location = new System.Drawing.Point(0, 0);
            this.emptySpaceItem4.Name = "emptySpaceItem4";
            this.emptySpaceItem4.Size = new System.Drawing.Size(388, 38);
            this.emptySpaceItem4.TextSize = new System.Drawing.Size(0, 0);
            // 
            // simpleSeparator3
            // 
            this.simpleSeparator3.AllowHotTrack = false;
            this.simpleSeparator3.Location = new System.Drawing.Point(388, 35);
            this.simpleSeparator3.Name = "simpleSeparator3";
            this.simpleSeparator3.Size = new System.Drawing.Size(894, 3);
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.Location = new System.Drawing.Point(388, 0);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(894, 3);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.xtcJobDetails;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 38);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlItem1.Size = new System.Drawing.Size(1555, 674);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem28
            // 
            this.layoutControlItem28.Control = this.rdgAutoManual;
            this.layoutControlItem28.Location = new System.Drawing.Point(388, 3);
            this.layoutControlItem28.Name = "layoutControlItem28";
            this.layoutControlItem28.Size = new System.Drawing.Size(204, 32);
            this.layoutControlItem28.Text = " ";
            this.layoutControlItem28.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem28.TextVisible = false;
            // 
            // layoutControlItem29
            // 
            this.layoutControlItem29.Control = this.txtAreaCode;
            this.layoutControlItem29.Location = new System.Drawing.Point(592, 3);
            this.layoutControlItem29.MaxSize = new System.Drawing.Size(125, 32);
            this.layoutControlItem29.MinSize = new System.Drawing.Size(125, 32);
            this.layoutControlItem29.Name = "layoutControlItem29";
            this.layoutControlItem29.Size = new System.Drawing.Size(125, 32);
            this.layoutControlItem29.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem29.Text = "Area Code";
            this.layoutControlItem29.TextSize = new System.Drawing.Size(66, 16);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem1.Location = new System.Drawing.Point(272, 322);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(140, 24);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem2.Location = new System.Drawing.Point(0, 417);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(543, 24);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // JOB_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1600, 769);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "JOB_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "JOB";
            ((System.ComponentModel.ISupportInitialize)(this.gvPhases)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcBuildings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBuildings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rdgAutoManual.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtcJobDetails)).EndInit();
            this.xtcJobDetails.ResumeLayout(false);
            this.xtpJobInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl2)).EndInit();
            this.layoutControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtBRFRev.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpBRFDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpBRFDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPaymentRcvdPercntage.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEngDeadLineDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEngDeadLineDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabCompDdlnDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabCompDdlnDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLDSAsPerPC.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLDSAsPerPC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetETADt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetETADt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetPRRaisedDt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSBOSheetPRRaisedDt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTriggerDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTriggerDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContSignToOFA.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContSignToSIC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDICtoFIC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDIPtoDIC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContSignToFIC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInquiryType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContApprDdlnWeeks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContApprDdlnDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContApprDdlnDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPOSignedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPOSignedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtManualJobNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSumOfPymntReceived.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleEndDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleEndDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleStartDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCycleStartDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcWeightsSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvWeightsSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeliveryWeeks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbInspectionRequired.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbPanaltyApplicable.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbSpecialPaintReqd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPanaltyNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSheetColor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInspectionNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSteelColor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpecialPaintNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHOQRev.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPaymentTerms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPaymentTerms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjCurrencyRate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectFunctionalValue.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectValue.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSubContractPaymnts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSubContractPaymnts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPayerNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsDeclarationReceived.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAlternatePayerName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustTRNNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustContactNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustCountry.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustEmirate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustFlatNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustOfficeTitle.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustStreetAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtCustomer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpJobEnteredDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpJobEnteredDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobPrefix.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbJobOrderType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtFREIGHTMODE.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbProjectType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtProjCurrency.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtHOQCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEstimationNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContractLapseDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpContractLapseDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtProjectEngineer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtSalesEngineer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtSalesOffice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtRegionalOffice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabricationDdlnDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpFabricationDdlnDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup18)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem21)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem37)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem38)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem54)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem20)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem57)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem25)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem24)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem23)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem26)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem34)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem35)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem36)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup17)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem41)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem40)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem43)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem42)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPaymentRcvdPercntage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup19)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem33)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem44)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup20)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem51)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem47)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem48)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem49)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem45)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem46)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem27)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem58)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem50)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContSignToOFA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContSignToSIC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContSignToFIC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDIPtoDIC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem53)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDICtoFIC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem68)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSBOSheetPRRaisedDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBRFDATE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem61)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsssssssssfsd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem60)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEngDeadLineDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem55)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTriggerDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem59)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem52)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem30)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLDSAsPerPC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem39)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem17)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem18)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem19)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem32)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem31)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciManualJobNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFabCompDdlnDate)).EndInit();
            this.xtpBuildingsInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl5)).EndInit();
            this.layoutControl5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem22)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAreaCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobRevision.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobRevision)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem28)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem29)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private DevExpress.XtraEditors.TextEdit txtJobCode;
        private DevExpress.XtraEditors.TextEdit txtJobRevision;
        private DevExpress.XtraEditors.CheckEdit ckbIsActive;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;        
        private DevExpress.XtraLayout.LayoutControl lytBasePanel;
        private DevExpress.XtraLayout.LayoutControlGroup lytGpBasePanel;  
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar2;
        private DevExpress.XtraBars.BarButtonItem btnAdd;
        private DevExpress.XtraBars.BarButtonItem btnUpdate;
        private DevExpress.XtraBars.BarButtonItem btnSearch;
        private DevExpress.XtraBars.BarButtonItem btnCancel;
        private DevExpress.XtraBars.BarButtonItem btnDelete;
        private DevExpress.XtraBars.BarButtonItem btnQuit;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.Bar barBuilding;
        private DevExpress.XtraBars.BarButtonItem btniAddBuilding;
        private DevExpress.XtraLayout.LayoutControlItem lciIsActive;
        private DevExpress.XtraLayout.LayoutControlItem lciJobRevision;
        private DevExpress.XtraLayout.LayoutControlItem lciJobNumber;
        private DevExpress.XtraTab.XtraTabControl xtcJobDetails;
        private DevExpress.XtraTab.XtraTabPage xtpJobInfo;
        private DevExpress.XtraLayout.LayoutControl layoutControl2;
        private DevExpress.XtraEditors.DateEdit dtpJobEnteredDate;
        private DevExpress.XtraEditors.TextEdit txtJobPrefix;
        private DevExpress.XtraEditors.MemoEdit txtRemarks;
        private DevExpress.XtraEditors.ComboBoxEdit cmbJobOrderType;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem6;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup7;
        private DevExpress.XtraTab.XtraTabPage xtpBuildingsInfo;
        private DevExpress.XtraLayout.LayoutControl layoutControl5;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup8;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup9;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem20;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem21;
        private DevExpress.XtraEditors.LookUpEdit ldtCustomer;
        private DevExpress.XtraEditors.LookUpEdit ldtFREIGHTMODE;
        private DevExpress.XtraEditors.MemoEdit txtCustStreetAddress;
        private DevExpress.XtraEditors.TextEdit txtCustEmirate;
        private DevExpress.XtraEditors.TextEdit txtCustFlatNo;
        private DevExpress.XtraEditors.TextEdit txtCustOfficeTitle;
        private DevExpress.XtraEditors.TextEdit txtCustContactNo;
        private DevExpress.XtraEditors.TextEdit txtCustCountry;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup6;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraEditors.DateEdit dtpUpdatedDate;
        private DevExpress.XtraEditors.TextEdit txtCreatedBy;
        private DevExpress.XtraEditors.DateEdit dtpCreatedDate;
        private DevExpress.XtraEditors.TextEdit txtUpdatedBy;
        private DevExpress.XtraGrid.GridControl gcBuildings;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBuildings;
        private DevExpress.XtraGrid.Columns.GridColumn gcBuildingCode;
        private DevExpress.XtraGrid.Columns.GridColumn gcBuildingNumber;
        private DevExpress.XtraGrid.Columns.GridColumn gcEstimatedWeight;
        private DevExpress.XtraGrid.Columns.GridColumn gcRemarks;
        private DevExpress.XtraBars.StandaloneBarDockControl sabdcBuildings;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem22;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn gcBuildingStatus;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPhases;
        private DevExpress.XtraGrid.Columns.GridColumn gcPhaseCode;
        private DevExpress.XtraGrid.Columns.GridColumn gcPhaseNumber;
        private DevExpress.XtraGrid.Columns.GridColumn gcPhaseStatus;
        private DevExpress.XtraGrid.Columns.GridColumn gcPhaseRemarks;
        private DevExpress.XtraGrid.Columns.GridColumn gcPhaseEstimatedWeight;
        private DevExpress.XtraBars.BarButtonItem mnuViewPhases;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup11;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem9;
        private DevExpress.XtraEditors.TextEdit txtCustTRNNo;
        private DevExpress.XtraEditors.ComboBoxEdit cmbProjectType;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup3;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup13;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem16;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem8;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem17;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem18;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem19;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem31;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem32;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup10;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem12;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem10;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup5;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup4;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem11;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup12;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem15;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem25;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem14;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem24;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem23;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem26;
        private DevExpress.XtraEditors.MemoEdit txtPayerNotes;
        private DevExpress.XtraEditors.CheckEdit ckbIsDeclarationReceived;
        private DevExpress.XtraEditors.TextEdit txtAlternatePayerName;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup14;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem10;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem13;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup15;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem34;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem35;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem36;
        private DevExpress.XtraLayout.SplitterItem splitterItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem37;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem38;
        private DevExpress.XtraGrid.GridControl gcSubContractPaymnts;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSubContractPaymnts;
        private DevExpress.XtraGrid.Columns.GridColumn gcSubcontName;
        private DevExpress.XtraGrid.Columns.GridColumn gcsubcPhaseCode;
        private DevExpress.XtraGrid.Columns.GridColumn gcSubcValue;
        private DevExpress.XtraGrid.Columns.GridColumn gcSubcCurrency;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem39;
        private DevExpress.XtraEditors.TextEdit txtProjCurrencyRate;
        private DevExpress.XtraEditors.TextEdit txtProjectFunctionalValue;
        private DevExpress.XtraEditors.TextEdit txtProjectValue;
        private DevExpress.XtraEditors.LookUpEdit ldtProjCurrency;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup16;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem40;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem41;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem42;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem43;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup17;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup18;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup19;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem btniPaymentTerm;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraGrid.GridControl gcPaymentTerms;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPaymentTerms;
        private DevExpress.XtraGrid.Columns.GridColumn gcSubcPaidValue;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem33;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem44;
        private DevExpress.XtraGrid.Columns.GridColumn gcMilestone;
        private DevExpress.XtraGrid.Columns.GridColumn gcPymntMode;
        private DevExpress.XtraGrid.Columns.GridColumn gcPymntPercentage;
        private DevExpress.XtraGrid.Columns.GridColumn gcDesc;
        private DevExpress.XtraEditors.LookUpEdit ldtHOQCode;
        private DevExpress.XtraEditors.MemoEdit txtEstimationNotes;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraEditors.TextEdit txtHOQRev;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private DevExpress.XtraEditors.CheckEdit ckbPanaltyApplicable;
        private DevExpress.XtraEditors.CheckEdit ckbSpecialPaintReqd;
        private DevExpress.XtraEditors.MemoEdit txtPanaltyNotes;
        private DevExpress.XtraEditors.MemoEdit txtSheetColor;
        private DevExpress.XtraEditors.MemoEdit txtInspectionNotes;
        private DevExpress.XtraEditors.MemoEdit txtSteelColor;
        private DevExpress.XtraEditors.MemoEdit txtSpecialPaintNotes;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup20;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem27;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem45;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem46;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem50;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem51;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem47;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem48;
        private DevExpress.XtraEditors.CheckEdit ckbInspectionRequired;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem49;
        private DevExpress.XtraEditors.TextEdit txtDeliveryWeeks;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem52;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem53;
        private DevExpress.XtraEditors.DateEdit dtpContractLapseDate;
        private DevExpress.XtraEditors.MemoEdit txtProjectName;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraGrid.GridControl gcWeightsSummary;
        private DevExpress.XtraGrid.Views.Grid.GridView gvWeightsSummary;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnWS_Phase;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnEstWt;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnBomWt;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnShippedWt;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem57;
        private DevExpress.XtraEditors.LookUpEdit ldtProjectEngineer;
        private DevExpress.XtraEditors.LookUpEdit ldtSalesEngineer;
        private DevExpress.XtraBars.BarButtonItem btniAddDwgRev;
        private DevExpress.XtraEditors.DateEdit dtpCycleEndDate;
        private DevExpress.XtraEditors.DateEdit dtpCycleStartDate;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem30;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem58;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnBuildingCode;
        private DevExpress.XtraEditors.LookUpEdit ldtSalesOffice;
        private DevExpress.XtraEditors.LookUpEdit ldtRegionalOffice;
        private DevExpress.XtraEditors.TextEdit txtSumOfPymntReceived;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraEditors.RadioGroup rdgAutoManual;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem28;
        private DevExpress.XtraEditors.TextEdit txtManualJobNumber;
        private DevExpress.XtraLayout.LayoutControlItem lciManualJobNo;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnFinanceStatus;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnPhaseStatus;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.Bar bar4;
        private DevExpress.XtraBars.BarButtonItem btniReserveJob;
        private DevExpress.XtraBars.BarButtonItem btniUseReservation;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnReqSts;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnRequestNo;
        private DevExpress.XtraBars.BarButtonItem barButtonItem2;
        private DevExpress.XtraGrid.Columns.GridColumn colPhaseDescription;
        private DevExpress.XtraEditors.TextEdit txtAreaCode;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem29;
        private DevExpress.XtraGrid.Columns.GridColumn gcIdenticalBdgTo;
        private DevExpress.XtraEditors.TextEdit txtContApprDdlnWeeks;
        private DevExpress.XtraEditors.DateEdit dtpContApprDdlnDate;
        private DevExpress.XtraEditors.DateEdit dtpPOSignedDate;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem59;
        private DevExpress.XtraLayout.LayoutControlItem dsssssssssfsd;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem55;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem60;
        private DevExpress.XtraEditors.DateEdit dtpFabricationDdlnDate;
        private DevExpress.XtraEditors.TextEdit txtInquiryType;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem54;
        private DevExpress.XtraEditors.TextEdit txtPaymentRcvdPercntage;
        private DevExpress.XtraEditors.DateEdit dtpEngDeadLineDate;
        private DevExpress.XtraEditors.DateEdit dtpFabCompDdlnDate;
        private DevExpress.XtraEditors.DateEdit dtpLDSAsPerPC;
        private DevExpress.XtraEditors.DateEdit dtpSBOSheetETADt;
        private DevExpress.XtraEditors.DateEdit dtpSBOSheetPRRaisedDt;
        private DevExpress.XtraEditors.DateEdit dtpTriggerDate;
        private DevExpress.XtraEditors.TextEdit txtContSignToOFA;
        private DevExpress.XtraEditors.TextEdit txtContSignToSIC;
        private DevExpress.XtraEditors.TextEdit txtDICtoFIC;
        private DevExpress.XtraEditors.TextEdit txtDIPtoDIC;
        private DevExpress.XtraEditors.TextEdit txtContSignToFIC;
        private DevExpress.XtraLayout.LayoutControlItem lciPaymentRcvdPercntage;
        private DevExpress.XtraLayout.LayoutControlItem lciContSignToFIC;
        private DevExpress.XtraLayout.LayoutControlItem lciContSignToOFA;
        private DevExpress.XtraLayout.LayoutControlItem lciContSignToSIC;
        private DevExpress.XtraLayout.LayoutControlItem lciDICtoFIC;
        private DevExpress.XtraLayout.LayoutControlItem lciDIPtoDIC;
        private DevExpress.XtraLayout.LayoutControlItem lciEngDeadLineDate;
        private DevExpress.XtraLayout.LayoutControlItem lciFabCompDdlnDate;
        private DevExpress.XtraLayout.LayoutControlItem lciLDSAsPerPC;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem68;
        private DevExpress.XtraLayout.LayoutControlItem lciSBOSheetPRRaisedDt;
        private DevExpress.XtraLayout.LayoutControlItem lciTriggerDate;
        private DevExpress.XtraEditors.TextEdit txtBRFRev;
        private DevExpress.XtraEditors.DateEdit dtpBRFDate;
        private DevExpress.XtraLayout.LayoutControlItem lciBRFDATE;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem61;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem5;
        private DevExpress.XtraGrid.Columns.GridColumn gdmnMfgUnitCode;
		
    }
}
     
