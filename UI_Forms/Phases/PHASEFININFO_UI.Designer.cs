/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class PHASEFININFO_UI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PHASEFININFO_UI));
            this.lytBasePanel = new DevExpress.XtraLayout.LayoutControl();
            this.phaseSearchUC1 = new AJM.UserControls.PhaseSearchUC();
            this.txtPhaseFinNotes = new DevExpress.XtraEditors.MemoEdit();
            this.dtpPCGivenDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpSCGivenDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpPCRequestedDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpSCRequestedDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpLastShipDate = new DevExpress.XtraEditors.DateEdit();
            this.gcPaymentTrans = new DevExpress.XtraGrid.GridControl();
            this.gvPaymentTrans = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcpmntTransDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnSubcontractor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcpmntTransAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcpmntCurrency = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnFunctionalAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.btnAdd = new DevExpress.XtraBars.BarButtonItem();
            this.btnUpdate = new DevExpress.XtraBars.BarButtonItem();
            this.btnDelete = new DevExpress.XtraBars.BarButtonItem();
            this.btnSearch = new DevExpress.XtraBars.BarButtonItem();
            this.btnCancel = new DevExpress.XtraBars.BarButtonItem();
            this.btnQuit = new DevExpress.XtraBars.BarButtonItem();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.btniNewPayment = new DevExpress.XtraBars.BarButtonItem();
            this.standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.gcApprovalRequests = new DevExpress.XtraGrid.GridControl();
            this.gvbApprovalRequests = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridView();
            this.gridBand5 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnPhaseCode = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnPhaseRev = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnRequestedStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand3 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnReqDate = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnREQID = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand2 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnApproverWFRoleId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovalOrder = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovalStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApproverId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovedDate = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApproverRemarks = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand1 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnEmailGroupId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnRequestingStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.txtCreatedBy = new DevExpress.XtraEditors.TextEdit();
            this.dtpCreatedDate = new DevExpress.XtraEditors.DateEdit();
            this.txtUpdatedBy = new DevExpress.XtraEditors.TextEdit();
            this.dtpUpdatedDate = new DevExpress.XtraEditors.DateEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.tabbedControlGroup1 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup4 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciPCGivenDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lciSCGivenDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLastShipDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlGroup3 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciCreatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCreatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem5 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseFinNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCGivenDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCGivenDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCGivenDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCGivenDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCRequestedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCRequestedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCRequestedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCRequestedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLastShipDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLastShipDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPaymentTrans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPaymentTrans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcApprovalRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbApprovalRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPCGivenDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSCGivenDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLastShipDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.phaseSearchUC1);
            this.lytBasePanel.Controls.Add(this.txtPhaseFinNotes);
            this.lytBasePanel.Controls.Add(this.dtpPCGivenDate);
            this.lytBasePanel.Controls.Add(this.dtpSCGivenDate);
            this.lytBasePanel.Controls.Add(this.dtpPCRequestedDate);
            this.lytBasePanel.Controls.Add(this.dtpSCRequestedDate);
            this.lytBasePanel.Controls.Add(this.dtpLastShipDate);
            this.lytBasePanel.Controls.Add(this.gcPaymentTrans);
            this.lytBasePanel.Controls.Add(this.standaloneBarDockControl1);
            this.lytBasePanel.Controls.Add(this.gcApprovalRequests);
            this.lytBasePanel.Controls.Add(this.txtCreatedBy);
            this.lytBasePanel.Controls.Add(this.dtpCreatedDate);
            this.lytBasePanel.Controls.Add(this.txtUpdatedBy);
            this.lytBasePanel.Controls.Add(this.dtpUpdatedDate);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(948, 265, 766, 500);
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(1220, 634);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // phaseSearchUC1
            // 
            this.phaseSearchUC1.Location = new System.Drawing.Point(16, 16);
            this.phaseSearchUC1.Name = "phaseSearchUC1";
            this.phaseSearchUC1.SelectedPhase = null;
            this.phaseSearchUC1.Size = new System.Drawing.Size(236, 602);
            this.phaseSearchUC1.TabIndex = 28;
            this.phaseSearchUC1.SearchSelection += new AJM.UserControls.PhaseSearchHandler(this.phaseSearchUC1_SearchSelection);
            // 
            // txtPhaseFinNotes
            // 
            this.txtPhaseFinNotes.Location = new System.Drawing.Point(391, 148);
            this.txtPhaseFinNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhaseFinNotes.Name = "txtPhaseFinNotes";
            this.txtPhaseFinNotes.Size = new System.Drawing.Size(798, 455);
            this.txtPhaseFinNotes.StyleController = this.lytBasePanel;
            this.txtPhaseFinNotes.TabIndex = 15;
            // 
            // dtpPCGivenDate
            // 
            this.dtpPCGivenDate.EditValue = new System.DateTime(2023, 1, 15, 0, 0, 0, 0);
            this.dtpPCGivenDate.Location = new System.Drawing.Point(850, 64);
            this.dtpPCGivenDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpPCGivenDate.Name = "dtpPCGivenDate";
            this.dtpPCGivenDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpPCGivenDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpPCGivenDate.Size = new System.Drawing.Size(339, 22);
            this.dtpPCGivenDate.StyleController = this.lytBasePanel;
            this.dtpPCGivenDate.TabIndex = 6;
            // 
            // dtpSCGivenDate
            // 
            this.dtpSCGivenDate.EditValue = new System.DateTime(2023, 1, 15, 0, 0, 0, 0);
            this.dtpSCGivenDate.Location = new System.Drawing.Point(850, 92);
            this.dtpSCGivenDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpSCGivenDate.Name = "dtpSCGivenDate";
            this.dtpSCGivenDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpSCGivenDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpSCGivenDate.Size = new System.Drawing.Size(339, 22);
            this.dtpSCGivenDate.StyleController = this.lytBasePanel;
            this.dtpSCGivenDate.TabIndex = 7;
            // 
            // dtpPCRequestedDate
            // 
            this.dtpPCRequestedDate.EditValue = new System.DateTime(2023, 2, 5, 0, 0, 0, 0);
            this.dtpPCRequestedDate.Location = new System.Drawing.Point(391, 64);
            this.dtpPCRequestedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpPCRequestedDate.Name = "dtpPCRequestedDate";
            this.dtpPCRequestedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpPCRequestedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpPCRequestedDate.Size = new System.Drawing.Size(341, 22);
            this.dtpPCRequestedDate.StyleController = this.lytBasePanel;
            this.dtpPCRequestedDate.TabIndex = 25;
            // 
            // dtpSCRequestedDate
            // 
            this.dtpSCRequestedDate.EditValue = new System.DateTime(2023, 2, 5, 0, 0, 0, 0);
            this.dtpSCRequestedDate.Location = new System.Drawing.Point(391, 92);
            this.dtpSCRequestedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpSCRequestedDate.Name = "dtpSCRequestedDate";
            this.dtpSCRequestedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpSCRequestedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpSCRequestedDate.Size = new System.Drawing.Size(341, 22);
            this.dtpSCRequestedDate.StyleController = this.lytBasePanel;
            this.dtpSCRequestedDate.TabIndex = 26;
            // 
            // dtpLastShipDate
            // 
            this.dtpLastShipDate.EditValue = new System.DateTime(2023, 1, 15, 0, 0, 0, 0);
            this.dtpLastShipDate.Location = new System.Drawing.Point(391, 120);
            this.dtpLastShipDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpLastShipDate.Name = "dtpLastShipDate";
            this.dtpLastShipDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpLastShipDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpLastShipDate.Size = new System.Drawing.Size(341, 22);
            this.dtpLastShipDate.StyleController = this.lytBasePanel;
            this.dtpLastShipDate.TabIndex = 8;
            // 
            // gcPaymentTrans
            // 
            this.gcPaymentTrans.Location = new System.Drawing.Point(279, 103);
            this.gcPaymentTrans.MainView = this.gvPaymentTrans;
            this.gcPaymentTrans.MenuManager = this.barManager1;
            this.gcPaymentTrans.Name = "gcPaymentTrans";
            this.gcPaymentTrans.Size = new System.Drawing.Size(910, 500);
            this.gcPaymentTrans.TabIndex = 19;
            this.gcPaymentTrans.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPaymentTrans});
            // 
            // gvPaymentTrans
            // 
            this.gvPaymentTrans.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcpmntTransDate,
            this.gclmnSubcontractor,
            this.gcpmntTransAmount,
            this.gcpmntCurrency,
            this.gclmnFunctionalAmount});
            this.gvPaymentTrans.GridControl = this.gcPaymentTrans;
            this.gvPaymentTrans.Name = "gvPaymentTrans";
            this.gvPaymentTrans.OptionsBehavior.Editable = false;
            this.gvPaymentTrans.OptionsBehavior.ReadOnly = true;
            this.gvPaymentTrans.OptionsView.ShowFooter = true;
            this.gvPaymentTrans.OptionsView.ShowGroupPanel = false;
            // 
            // gcpmntTransDate
            // 
            this.gcpmntTransDate.Caption = "Transaction Date";
            this.gcpmntTransDate.FieldName = "TRANSACTIONDATE";
            this.gcpmntTransDate.Name = "gcpmntTransDate";
            this.gcpmntTransDate.Visible = true;
            this.gcpmntTransDate.VisibleIndex = 0;
            // 
            // gclmnSubcontractor
            // 
            this.gclmnSubcontractor.Caption = "Subcontractor";
            this.gclmnSubcontractor.FieldName = "SUBCONTRACTORID";
            this.gclmnSubcontractor.Name = "gclmnSubcontractor";
            this.gclmnSubcontractor.Visible = true;
            this.gclmnSubcontractor.VisibleIndex = 1;
            // 
            // gcpmntTransAmount
            // 
            this.gcpmntTransAmount.AppearanceCell.Options.UseTextOptions = true;
            this.gcpmntTransAmount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcpmntTransAmount.AppearanceHeader.Options.UseTextOptions = true;
            this.gcpmntTransAmount.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gcpmntTransAmount.Caption = "Transaction Amount";
            this.gcpmntTransAmount.FieldName = "TRANSACTIONAMOUNT";
            this.gcpmntTransAmount.Name = "gcpmntTransAmount";
            this.gcpmntTransAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TRANSACTIONAMOUNT", "SUM={0:0.##}")});
            this.gcpmntTransAmount.Visible = true;
            this.gcpmntTransAmount.VisibleIndex = 3;
            // 
            // gcpmntCurrency
            // 
            this.gcpmntCurrency.AppearanceCell.Options.UseTextOptions = true;
            this.gcpmntCurrency.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcpmntCurrency.AppearanceHeader.Options.UseTextOptions = true;
            this.gcpmntCurrency.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcpmntCurrency.Caption = "Currency";
            this.gcpmntCurrency.FieldName = "CURRENCYCODE";
            this.gcpmntCurrency.Name = "gcpmntCurrency";
            this.gcpmntCurrency.Visible = true;
            this.gcpmntCurrency.VisibleIndex = 2;
            // 
            // gclmnFunctionalAmount
            // 
            this.gclmnFunctionalAmount.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnFunctionalAmount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnFunctionalAmount.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnFunctionalAmount.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gclmnFunctionalAmount.Caption = "Functional Value";
            this.gclmnFunctionalAmount.FieldName = "FUNCTIONALAMOUNT";
            this.gclmnFunctionalAmount.Name = "gclmnFunctionalAmount";
            this.gclmnFunctionalAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "FUNCTIONALAMOUNT", "SUM={0:0.##}")});
            this.gclmnFunctionalAmount.Visible = true;
            this.gclmnFunctionalAmount.VisibleIndex = 4;
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar2,
            this.bar3,
            this.bar1});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.DockControls.Add(this.standaloneBarDockControl1);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.btnAdd,
            this.btnUpdate,
            this.btnSearch,
            this.btnCancel,
            this.btnDelete,
            this.btnQuit,
            this.btniNewPayment});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 18;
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
            new DevExpress.XtraBars.LinkPersistInfo(this.btnQuit)});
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
            this.btnAdd.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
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
            this.btnSearch.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.btnSearch.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnSearch_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Caption = "Cancel";
            this.btnCancel.Id = 3;
            this.btnCancel.ImageOptions.Image = global::AJM.Properties.Resources.Cancel_16;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnCancel.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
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
            // bar3
            // 
            this.bar3.BarName = "Status bar";
            this.bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.bar3.DockCol = 0;
            this.bar3.DockRow = 0;
            this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.bar3.OptionsBar.AllowQuickCustomization = false;
            this.bar3.OptionsBar.DrawDragBorder = false;
            this.bar3.OptionsBar.UseWholeRow = true;
            this.bar3.Text = "Status bar";
            // 
            // bar1
            // 
            this.bar1.BarName = "Custom 4";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Standalone;
            this.bar1.FloatLocation = new System.Drawing.Point(550, 268);
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btniNewPayment, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.StandaloneBarDockControl = this.standaloneBarDockControl1;
            this.bar1.Text = "Custom 4";
            // 
            // btniNewPayment
            // 
            this.btniNewPayment.Caption = "New Payment";
            this.btniNewPayment.Id = 17;
            this.btniNewPayment.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btniNewPayment.ImageOptions.Image")));
            this.btniNewPayment.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btniNewPayment.ImageOptions.LargeImage")));
            this.btniNewPayment.Name = "btniNewPayment";
            this.btniNewPayment.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniNewPayment_ItemClick);
            // 
            // standaloneBarDockControl1
            // 
            this.standaloneBarDockControl1.CausesValidation = false;
            this.standaloneBarDockControl1.Location = new System.Drawing.Point(279, 58);
            this.standaloneBarDockControl1.Manager = this.barManager1;
            this.standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            this.standaloneBarDockControl1.Size = new System.Drawing.Size(910, 39);
            this.standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(1220, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 664);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(1220, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 634);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1220, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 634);
            // 
            // gcApprovalRequests
            // 
            this.gcApprovalRequests.Location = new System.Drawing.Point(279, 58);
            this.gcApprovalRequests.MainView = this.gvbApprovalRequests;
            this.gcApprovalRequests.Name = "gcApprovalRequests";
            this.gcApprovalRequests.Size = new System.Drawing.Size(910, 545);
            this.gcApprovalRequests.TabIndex = 23;
            this.gcApprovalRequests.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvbApprovalRequests});
            this.gcApprovalRequests.DoubleClick += new System.EventHandler(this.gcApprovalRequests_DoubleClick);
            // 
            // gvbApprovalRequests
            // 
            this.gvbApprovalRequests.Bands.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.GridBand[] {
            this.gridBand5,
            this.gridBand3,
            this.gridBand2,
            this.gridBand1});
            this.gvbApprovalRequests.Columns.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn[] {
            this.gclmnREQID,
            this.gclmnApprovalOrder,
            this.gclmnApproverWFRoleId,
            this.gclmnReqDate,
            this.gclmnRequestingStatus,
            this.gclmnApprovalStatus,
            this.gclmnApprovedDate,
            this.gclmnEmailGroupId,
            this.gclmnApproverId,
            this.gclmnApproverRemarks,
            this.gclmnPhaseCode,
            this.gclmnPhaseRev,
            this.gclmnRequestedStatus});
            this.gvbApprovalRequests.GridControl = this.gcApprovalRequests;
            this.gvbApprovalRequests.Name = "gvbApprovalRequests";
            this.gvbApprovalRequests.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvbApprovalRequests.OptionsBehavior.Editable = false;
            this.gvbApprovalRequests.OptionsBehavior.ReadOnly = true;
            this.gvbApprovalRequests.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast;
            this.gvbApprovalRequests.OptionsView.ShowAutoFilterRow = true;
            this.gvbApprovalRequests.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gvbApprovalRequests_PopupMenuShowing);
            // 
            // gridBand5
            // 
            this.gridBand5.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand5.AppearanceHeader.Options.UseFont = true;
            this.gridBand5.Caption = "Job Info";
            this.gridBand5.Columns.Add(this.gclmnPhaseCode);
            this.gridBand5.Columns.Add(this.gclmnPhaseRev);
            this.gridBand5.Columns.Add(this.gclmnRequestedStatus);
            this.gridBand5.Name = "gridBand5";
            this.gridBand5.VisibleIndex = 0;
            this.gridBand5.Width = 324;
            // 
            // gclmnPhaseCode
            // 
            this.gclmnPhaseCode.Caption = "Phase Code";
            this.gclmnPhaseCode.FieldName = "PHASECODES";
            this.gclmnPhaseCode.Name = "gclmnPhaseCode";
            this.gclmnPhaseCode.Visible = true;
            this.gclmnPhaseCode.Width = 142;
            // 
            // gclmnPhaseRev
            // 
            this.gclmnPhaseRev.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnPhaseRev.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnPhaseRev.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnPhaseRev.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnPhaseRev.Caption = "Rev";
            this.gclmnPhaseRev.FieldName = "TARGETPHASEREV";
            this.gclmnPhaseRev.Name = "gclmnPhaseRev";
            this.gclmnPhaseRev.Visible = true;
            this.gclmnPhaseRev.Width = 53;
            // 
            // gclmnRequestedStatus
            // 
            this.gclmnRequestedStatus.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnRequestedStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnRequestedStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnRequestedStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnRequestedStatus.Caption = "Requested Status";
            this.gclmnRequestedStatus.FieldName = "REQUESTEDPHASESTATUS";
            this.gclmnRequestedStatus.Name = "gclmnRequestedStatus";
            this.gclmnRequestedStatus.Visible = true;
            this.gclmnRequestedStatus.Width = 129;
            // 
            // gridBand3
            // 
            this.gridBand3.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand3.AppearanceHeader.Options.UseFont = true;
            this.gridBand3.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand3.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand3.Caption = "Request Info";
            this.gridBand3.Columns.Add(this.gclmnReqDate);
            this.gridBand3.Columns.Add(this.gclmnREQID);
            this.gridBand3.Name = "gridBand3";
            this.gridBand3.VisibleIndex = 1;
            this.gridBand3.Width = 256;
            // 
            // gclmnReqDate
            // 
            this.gclmnReqDate.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnReqDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnReqDate.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnReqDate.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnReqDate.Caption = "Request Date";
            this.gclmnReqDate.FieldName = "REQUESTDATE";
            this.gclmnReqDate.Name = "gclmnReqDate";
            this.gclmnReqDate.Visible = true;
            this.gclmnReqDate.Width = 137;
            // 
            // gclmnREQID
            // 
            this.gclmnREQID.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnREQID.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnREQID.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnREQID.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnREQID.Caption = "Request Number";
            this.gclmnREQID.FieldName = "REQID";
            this.gclmnREQID.Name = "gclmnREQID";
            this.gclmnREQID.Visible = true;
            this.gclmnREQID.Width = 119;
            // 
            // gridBand2
            // 
            this.gridBand2.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand2.AppearanceHeader.Options.UseFont = true;
            this.gridBand2.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand2.Caption = "Workflow Info";
            this.gridBand2.Columns.Add(this.gclmnApproverWFRoleId);
            this.gridBand2.Columns.Add(this.gclmnApprovalOrder);
            this.gridBand2.Columns.Add(this.gclmnApprovalStatus);
            this.gridBand2.Columns.Add(this.gclmnApproverId);
            this.gridBand2.Columns.Add(this.gclmnApprovedDate);
            this.gridBand2.Columns.Add(this.gclmnApproverRemarks);
            this.gridBand2.Name = "gridBand2";
            this.gridBand2.VisibleIndex = 2;
            this.gridBand2.Width = 681;
            // 
            // gclmnApproverWFRoleId
            // 
            this.gclmnApproverWFRoleId.Caption = "Approver Role";
            this.gclmnApproverWFRoleId.FieldName = "APPROVERWFROLEID";
            this.gclmnApproverWFRoleId.Name = "gclmnApproverWFRoleId";
            this.gclmnApproverWFRoleId.Visible = true;
            this.gclmnApproverWFRoleId.Width = 129;
            // 
            // gclmnApprovalOrder
            // 
            this.gclmnApprovalOrder.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnApprovalOrder.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalOrder.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnApprovalOrder.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalOrder.Caption = "Approval Order";
            this.gclmnApprovalOrder.FieldName = "APPROVALORDER";
            this.gclmnApprovalOrder.Name = "gclmnApprovalOrder";
            this.gclmnApprovalOrder.Visible = true;
            this.gclmnApprovalOrder.Width = 113;
            // 
            // gclmnApprovalStatus
            // 
            this.gclmnApprovalStatus.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnApprovalStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnApprovalStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalStatus.Caption = "Approval Status";
            this.gclmnApprovalStatus.FieldName = "APPROVALSTATUS";
            this.gclmnApprovalStatus.Name = "gclmnApprovalStatus";
            this.gclmnApprovalStatus.Visible = true;
            this.gclmnApprovalStatus.Width = 154;
            // 
            // gclmnApproverId
            // 
            this.gclmnApproverId.Caption = "Approver";
            this.gclmnApproverId.FieldName = "APPROVERID";
            this.gclmnApproverId.Name = "gclmnApproverId";
            this.gclmnApproverId.Visible = true;
            // 
            // gclmnApprovedDate
            // 
            this.gclmnApprovedDate.Caption = "Approval Date";
            this.gclmnApprovedDate.FieldName = "APPROVEDDATE";
            this.gclmnApprovedDate.Name = "gclmnApprovedDate";
            this.gclmnApprovedDate.Visible = true;
            this.gclmnApprovedDate.Width = 92;
            // 
            // gclmnApproverRemarks
            // 
            this.gclmnApproverRemarks.Caption = "Approver Remarks";
            this.gclmnApproverRemarks.FieldName = "APPROVERREMARKS";
            this.gclmnApproverRemarks.Name = "gclmnApproverRemarks";
            this.gclmnApproverRemarks.Visible = true;
            this.gclmnApproverRemarks.Width = 118;
            // 
            // gridBand1
            // 
            this.gridBand1.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand1.AppearanceHeader.Options.UseFont = true;
            this.gridBand1.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand1.Caption = "Notification Info";
            this.gridBand1.Columns.Add(this.gclmnEmailGroupId);
            this.gridBand1.Name = "gridBand1";
            this.gridBand1.Visible = false;
            this.gridBand1.VisibleIndex = -1;
            this.gridBand1.Width = 134;
            // 
            // gclmnEmailGroupId
            // 
            this.gclmnEmailGroupId.Caption = "EmailGroup";
            this.gclmnEmailGroupId.FieldName = "EMAILGROUPID";
            this.gclmnEmailGroupId.Name = "gclmnEmailGroupId";
            this.gclmnEmailGroupId.Visible = true;
            this.gclmnEmailGroupId.Width = 134;
            // 
            // gclmnRequestingStatus
            // 
            this.gclmnRequestingStatus.Caption = "Requesting Status";
            this.gclmnRequestingStatus.FieldName = "REQUESTSTATUS";
            this.gclmnRequestingStatus.Name = "gclmnRequestingStatus";
            this.gclmnRequestingStatus.Width = 167;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(391, 58);
            this.txtCreatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.Size = new System.Drawing.Size(341, 22);
            this.txtCreatedBy.StyleController = this.lytBasePanel;
            this.txtCreatedBy.TabIndex = 10;
            // 
            // dtpCreatedDate
            // 
            this.dtpCreatedDate.EditValue = new System.DateTime(2023, 1, 15, 0, 0, 0, 0);
            this.dtpCreatedDate.Location = new System.Drawing.Point(850, 58);
            this.dtpCreatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCreatedDate.Name = "dtpCreatedDate";
            this.dtpCreatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCreatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpCreatedDate.Size = new System.Drawing.Size(339, 22);
            this.dtpCreatedDate.StyleController = this.lytBasePanel;
            this.dtpCreatedDate.TabIndex = 12;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Location = new System.Drawing.Point(391, 86);
            this.txtUpdatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.Size = new System.Drawing.Size(341, 22);
            this.txtUpdatedBy.StyleController = this.lytBasePanel;
            this.txtUpdatedBy.TabIndex = 11;
            // 
            // dtpUpdatedDate
            // 
            this.dtpUpdatedDate.EditValue = new System.DateTime(2023, 1, 15, 0, 0, 0, 0);
            this.dtpUpdatedDate.Location = new System.Drawing.Point(850, 86);
            this.dtpUpdatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpUpdatedDate.Name = "dtpUpdatedDate";
            this.dtpUpdatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpUpdatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpUpdatedDate.Size = new System.Drawing.Size(339, 22);
            this.dtpUpdatedDate.StyleController = this.lytBasePanel;
            this.dtpUpdatedDate.TabIndex = 13;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.tabbedControlGroup1,
            this.layoutControlItem2,
            this.splitterItem1});
            this.lytGpBasePanel.Name = "Root";
            this.lytGpBasePanel.Size = new System.Drawing.Size(1220, 634);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // tabbedControlGroup1
            // 
            this.tabbedControlGroup1.Location = new System.Drawing.Point(248, 0);
            this.tabbedControlGroup1.Name = "tabbedControlGroup1";
            this.tabbedControlGroup1.SelectedTabPage = this.layoutControlGroup4;
            this.tabbedControlGroup1.SelectedTabPageIndex = 2;
            this.tabbedControlGroup1.Size = new System.Drawing.Size(946, 608);
            this.tabbedControlGroup1.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup1,
            this.layoutControlGroup3,
            this.layoutControlGroup4,
            this.layoutControlGroup2});
            // 
            // layoutControlGroup4
            // 
            this.layoutControlGroup4.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem6});
            this.layoutControlGroup4.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup4.Name = "layoutControlGroup4";
            this.layoutControlGroup4.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup4.Size = new System.Drawing.Size(916, 551);
            this.layoutControlGroup4.Text = "Approval Requests";
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.gcApprovalRequests;
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(916, 551);
            this.layoutControlItem6.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem6.TextVisible = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.lciPCGivenDate,
            this.simpleSeparator1,
            this.simpleSeparator2,
            this.lciSCGivenDate,
            this.layoutControlItem7,
            this.layoutControlItem8,
            this.lciLastShipDate,
            this.emptySpaceItem3});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Size = new System.Drawing.Size(916, 551);
            this.layoutControlGroup1.Text = "Finance Phase Info";
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem1.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem1.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.layoutControlItem1.Control = this.txtPhaseFinNotes;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 90);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(916, 461);
            this.layoutControlItem1.Text = "Finance Notes";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(109, 16);
            // 
            // lciPCGivenDate
            // 
            this.lciPCGivenDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciPCGivenDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciPCGivenDate.Control = this.dtpPCGivenDate;
            this.lciPCGivenDate.CustomizationFormText = "PCGivenDate";
            this.lciPCGivenDate.Location = new System.Drawing.Point(459, 6);
            this.lciPCGivenDate.Name = "lciPCGivenDate";
            this.lciPCGivenDate.Size = new System.Drawing.Size(457, 28);
            this.lciPCGivenDate.Text = "PC_GivenDate";
            this.lciPCGivenDate.TextSize = new System.Drawing.Size(109, 16);
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 3);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(916, 3);
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.Location = new System.Drawing.Point(0, 0);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(916, 3);
            // 
            // lciSCGivenDate
            // 
            this.lciSCGivenDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciSCGivenDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciSCGivenDate.Control = this.dtpSCGivenDate;
            this.lciSCGivenDate.CustomizationFormText = "SCGivenDate";
            this.lciSCGivenDate.Location = new System.Drawing.Point(459, 34);
            this.lciSCGivenDate.Name = "lciSCGivenDate";
            this.lciSCGivenDate.Size = new System.Drawing.Size(457, 28);
            this.lciSCGivenDate.Text = "SC_GivenDate";
            this.lciSCGivenDate.TextSize = new System.Drawing.Size(109, 16);
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.Control = this.dtpPCRequestedDate;
            this.layoutControlItem7.Location = new System.Drawing.Point(0, 6);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.Size = new System.Drawing.Size(459, 28);
            this.layoutControlItem7.Text = "PC_RequestedDate";
            this.layoutControlItem7.TextSize = new System.Drawing.Size(109, 16);
            // 
            // layoutControlItem8
            // 
            this.layoutControlItem8.Control = this.dtpSCRequestedDate;
            this.layoutControlItem8.Location = new System.Drawing.Point(0, 34);
            this.layoutControlItem8.Name = "layoutControlItem8";
            this.layoutControlItem8.Size = new System.Drawing.Size(459, 28);
            this.layoutControlItem8.Text = "SC_RequestedDate";
            this.layoutControlItem8.TextSize = new System.Drawing.Size(109, 16);
            // 
            // lciLastShipDate
            // 
            this.lciLastShipDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLastShipDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLastShipDate.Control = this.dtpLastShipDate;
            this.lciLastShipDate.CustomizationFormText = "LastShipDate";
            this.lciLastShipDate.Location = new System.Drawing.Point(0, 62);
            this.lciLastShipDate.Name = "lciLastShipDate";
            this.lciLastShipDate.Size = new System.Drawing.Size(459, 28);
            this.lciLastShipDate.Text = "LastShipDate";
            this.lciLastShipDate.TextSize = new System.Drawing.Size(109, 16);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(459, 62);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(457, 28);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlGroup3
            // 
            this.layoutControlGroup3.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem3,
            this.layoutControlItem4});
            this.layoutControlGroup3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup3.Name = "layoutControlGroup3";
            this.layoutControlGroup3.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup3.Size = new System.Drawing.Size(916, 551);
            this.layoutControlGroup3.Text = "Subcontractors Payments";
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.gcPaymentTrans;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 45);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(916, 506);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.standaloneBarDockControl1;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(916, 45);
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextVisible = false;
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciCreatedBy,
            this.lciCreatedDate,
            this.lciUpdatedBy,
            this.lciUpdatedDate,
            this.emptySpaceItem5});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Size = new System.Drawing.Size(916, 551);
            this.layoutControlGroup2.Text = "Audit Trail";
            this.layoutControlGroup2.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciCreatedBy
            // 
            this.lciCreatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedBy.Control = this.txtCreatedBy;
            this.lciCreatedBy.CustomizationFormText = "CreatedBy";
            this.lciCreatedBy.Location = new System.Drawing.Point(0, 0);
            this.lciCreatedBy.Name = "lciCreatedBy";
            this.lciCreatedBy.Size = new System.Drawing.Size(459, 28);
            this.lciCreatedBy.Text = "CreatedBy";
            this.lciCreatedBy.TextSize = new System.Drawing.Size(109, 16);
            // 
            // lciCreatedDate
            // 
            this.lciCreatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedDate.Control = this.dtpCreatedDate;
            this.lciCreatedDate.CustomizationFormText = "CreatedDate";
            this.lciCreatedDate.Location = new System.Drawing.Point(459, 0);
            this.lciCreatedDate.Name = "lciCreatedDate";
            this.lciCreatedDate.Size = new System.Drawing.Size(457, 28);
            this.lciCreatedDate.Text = "CreatedDate";
            this.lciCreatedDate.TextSize = new System.Drawing.Size(109, 16);
            // 
            // lciUpdatedBy
            // 
            this.lciUpdatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedBy.Control = this.txtUpdatedBy;
            this.lciUpdatedBy.CustomizationFormText = "UpdatedBy";
            this.lciUpdatedBy.Location = new System.Drawing.Point(0, 28);
            this.lciUpdatedBy.Name = "lciUpdatedBy";
            this.lciUpdatedBy.Size = new System.Drawing.Size(459, 28);
            this.lciUpdatedBy.Text = "UpdatedBy";
            this.lciUpdatedBy.TextSize = new System.Drawing.Size(109, 16);
            // 
            // lciUpdatedDate
            // 
            this.lciUpdatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedDate.Control = this.dtpUpdatedDate;
            this.lciUpdatedDate.CustomizationFormText = "UpdatedDate";
            this.lciUpdatedDate.Location = new System.Drawing.Point(459, 28);
            this.lciUpdatedDate.Name = "lciUpdatedDate";
            this.lciUpdatedDate.Size = new System.Drawing.Size(457, 28);
            this.lciUpdatedDate.Text = "UpdatedDate";
            this.lciUpdatedDate.TextSize = new System.Drawing.Size(109, 16);
            // 
            // emptySpaceItem5
            // 
            this.emptySpaceItem5.AllowHotTrack = false;
            this.emptySpaceItem5.Location = new System.Drawing.Point(0, 56);
            this.emptySpaceItem5.Name = "emptySpaceItem5";
            this.emptySpaceItem5.Size = new System.Drawing.Size(916, 495);
            this.emptySpaceItem5.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.phaseSearchUC1;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(242, 608);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // splitterItem1
            // 
            this.splitterItem1.AllowHotTrack = true;
            this.splitterItem1.Location = new System.Drawing.Point(242, 0);
            this.splitterItem1.Name = "splitterItem1";
            this.splitterItem1.Size = new System.Drawing.Size(6, 608);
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
            // PHASEFININFO_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1220, 689);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "PHASEFININFO_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PHASEFININFO";
            this.Load += new System.EventHandler(this.PHASEFININFO_UI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseFinNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCGivenDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCGivenDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCGivenDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCGivenDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCRequestedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpPCRequestedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCRequestedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpSCRequestedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLastShipDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpLastShipDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPaymentTrans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPaymentTrans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcApprovalRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbApprovalRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPCGivenDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSCGivenDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLastShipDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private DevExpress.XtraEditors.DateEdit dtpPCGivenDate;
        private DevExpress.XtraEditors.DateEdit dtpSCGivenDate;
        private DevExpress.XtraEditors.DateEdit dtpLastShipDate;
             private DevExpress.XtraEditors.TextEdit txtCreatedBy;
             private DevExpress.XtraEditors.TextEdit txtUpdatedBy;
             private DevExpress.XtraEditors.DateEdit dtpCreatedDate;
             private DevExpress.XtraEditors.DateEdit dtpUpdatedDate;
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
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraEditors.MemoEdit txtPhaseFinNotes;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem btniNewPayment;
        private DevExpress.XtraGrid.GridControl gcPaymentTrans;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPaymentTrans;
        private DevExpress.XtraGrid.Columns.GridColumn gcpmntTransDate;
        private DevExpress.XtraGrid.Columns.GridColumn gcpmntTransAmount;
        private DevExpress.XtraGrid.Columns.GridColumn gcpmntCurrency;
        private DevExpress.XtraGrid.GridControl gcApprovalRequests;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gvbApprovalRequests;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand2;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverWFRoleId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalOrder;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovedDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverRemarks;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand3;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnReqDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnREQID;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnRequestingStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand1;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnEmailGroupId;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnSubcontractor;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnFunctionalAmount;
        private DevExpress.XtraEditors.DateEdit dtpPCRequestedDate;
        private DevExpress.XtraEditors.DateEdit dtpSCRequestedDate;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem lciPCGivenDate;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.LayoutControlItem lciSCGivenDate;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraLayout.LayoutControlItem lciLastShipDate;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.LayoutControlItem lciCreatedBy;
        private DevExpress.XtraLayout.LayoutControlItem lciCreatedDate;
        private DevExpress.XtraLayout.LayoutControlItem lciUpdatedBy;
        private DevExpress.XtraLayout.LayoutControlItem lciUpdatedDate;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem5;
        private UserControls.PhaseSearchUC phaseSearchUC1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.SplitterItem splitterItem1;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand5;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnPhaseCode;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnPhaseRev;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnRequestedStatus;
		
    }
}
     
