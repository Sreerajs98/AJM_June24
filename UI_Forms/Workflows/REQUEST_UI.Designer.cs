/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class REQUEST_UI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(REQUEST_UI));
            this.lytBasePanel = new DevExpress.XtraLayout.LayoutControl();
            this.gcTargetPhases = new DevExpress.XtraGrid.GridControl();
            this.gvTargetPhases = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gclmnPhaseCode = new DevExpress.XtraGrid.Columns.GridColumn();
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
            this.btnAddPhase = new DevExpress.XtraBars.BarButtonItem();
            this.standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.ldtEmailGroup = new DevExpress.XtraEditors.LookUpEdit();
            this.txtId = new DevExpress.XtraEditors.TextEdit();
            this.dtpReqDate = new DevExpress.XtraEditors.DateEdit();
            this.txtApprovalStatus = new DevExpress.XtraEditors.TextEdit();
            this.txtRequestorId = new DevExpress.XtraEditors.TextEdit();
            this.ldtWorkflow = new DevExpress.XtraEditors.LookUpEdit();
            this.txtRequestDesc = new DevExpress.XtraEditors.MemoEdit();
            this.ldtRequestedPhaseStatus = new DevExpress.XtraEditors.LookUpEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciWorkflowId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciRequestedPhaseStatus = new DevExpress.XtraLayout.LayoutControlItem();
            this.tabbedControlGroup1 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciRequestDesc = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciApprovalStatus = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciRequestorId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciReqDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcTargetPhases)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvTargetPhases)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtEmailGroup.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReqDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReqDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApprovalStatus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRequestorId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtWorkflow.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRequestDesc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtRequestedPhaseStatus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciWorkflowId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRequestedPhaseStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRequestDesc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciApprovalStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRequestorId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciReqDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.gcTargetPhases);
            this.lytBasePanel.Controls.Add(this.standaloneBarDockControl1);
            this.lytBasePanel.Controls.Add(this.ldtEmailGroup);
            this.lytBasePanel.Controls.Add(this.txtId);
            this.lytBasePanel.Controls.Add(this.dtpReqDate);
            this.lytBasePanel.Controls.Add(this.txtApprovalStatus);
            this.lytBasePanel.Controls.Add(this.txtRequestorId);
            this.lytBasePanel.Controls.Add(this.ldtWorkflow);
            this.lytBasePanel.Controls.Add(this.txtRequestDesc);
            this.lytBasePanel.Controls.Add(this.ldtRequestedPhaseStatus);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(888, 544);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // gcTargetPhases
            // 
            this.gcTargetPhases.Location = new System.Drawing.Point(31, 187);
            this.gcTargetPhases.MainView = this.gvTargetPhases;
            this.gcTargetPhases.MenuManager = this.barManager1;
            this.gcTargetPhases.Name = "gcTargetPhases";
            this.gcTargetPhases.Size = new System.Drawing.Size(826, 326);
            this.gcTargetPhases.TabIndex = 14;
            this.gcTargetPhases.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvTargetPhases});
            // 
            // gvTargetPhases
            // 
            this.gvTargetPhases.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gclmnPhaseCode});
            this.gvTargetPhases.GridControl = this.gcTargetPhases;
            this.gvTargetPhases.Name = "gvTargetPhases";
            this.gvTargetPhases.OptionsBehavior.Editable = false;
            this.gvTargetPhases.OptionsBehavior.ReadOnly = true;
            this.gvTargetPhases.OptionsView.ShowGroupPanel = false;
            this.gvTargetPhases.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gvTargetPhases_PopupMenuShowing);
            // 
            // gclmnPhaseCode
            // 
            this.gclmnPhaseCode.Caption = "Phase Code";
            this.gclmnPhaseCode.FieldName = "TARGETPHASECODE";
            this.gclmnPhaseCode.Name = "gclmnPhaseCode";
            this.gclmnPhaseCode.Visible = true;
            this.gclmnPhaseCode.VisibleIndex = 0;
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
            this.btnAddPhase});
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
            this.btnAdd.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Caption = "Update";
            this.btnUpdate.Id = 1;
            this.btnUpdate.ImageOptions.Image = global::AJM.Properties.Resources.Update_16;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnUpdate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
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
            this.bar1.FloatLocation = new System.Drawing.Point(386, 418);
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btnAddPhase, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.StandaloneBarDockControl = this.standaloneBarDockControl1;
            this.bar1.Text = "Custom 4";
            // 
            // btnAddPhase
            // 
            this.btnAddPhase.Caption = "Add Phase";
            this.btnAddPhase.Id = 17;
            this.btnAddPhase.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPhase.ImageOptions.Image")));
            this.btnAddPhase.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnAddPhase.ImageOptions.LargeImage")));
            this.btnAddPhase.Name = "btnAddPhase";
            this.btnAddPhase.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnAddPhase_ItemClick);
            // 
            // standaloneBarDockControl1
            // 
            this.standaloneBarDockControl1.CausesValidation = false;
            this.standaloneBarDockControl1.Location = new System.Drawing.Point(31, 142);
            this.standaloneBarDockControl1.Manager = this.barManager1;
            this.standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            this.standaloneBarDockControl1.Size = new System.Drawing.Size(826, 39);
            this.standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(888, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 574);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(888, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 544);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(888, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 544);
            // 
            // ldtEmailGroup
            // 
            this.ldtEmailGroup.Location = new System.Drawing.Point(550, 72);
            this.ldtEmailGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtEmailGroup.Name = "ldtEmailGroup";
            this.ldtEmailGroup.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtEmailGroup.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtEmailGroup.Properties.NullText = "";
            this.ldtEmailGroup.Size = new System.Drawing.Size(322, 22);
            this.ldtEmailGroup.StyleController = this.lytBasePanel;
            this.ldtEmailGroup.TabIndex = 13;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(119, 16);
            this.txtId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtId.Name = "txtId";
            this.txtId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtId.Size = new System.Drawing.Size(106, 22);
            this.txtId.StyleController = this.lytBasePanel;
            this.txtId.TabIndex = 4;
            // 
            // dtpReqDate
            // 
            this.dtpReqDate.EditValue = new System.DateTime(2023, 1, 16, 0, 0, 0, 0);
            this.dtpReqDate.Location = new System.Drawing.Point(550, 44);
            this.dtpReqDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpReqDate.Name = "dtpReqDate";
            this.dtpReqDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpReqDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpReqDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpReqDate.Size = new System.Drawing.Size(322, 22);
            this.dtpReqDate.StyleController = this.lytBasePanel;
            this.dtpReqDate.TabIndex = 5;
            // 
            // txtApprovalStatus
            // 
            this.txtApprovalStatus.Location = new System.Drawing.Point(334, 16);
            this.txtApprovalStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtApprovalStatus.Name = "txtApprovalStatus";
            this.txtApprovalStatus.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtApprovalStatus.Size = new System.Drawing.Size(107, 22);
            this.txtApprovalStatus.StyleController = this.lytBasePanel;
            this.txtApprovalStatus.TabIndex = 6;
            // 
            // txtRequestorId
            // 
            this.txtRequestorId.Location = new System.Drawing.Point(550, 16);
            this.txtRequestorId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRequestorId.Name = "txtRequestorId";
            this.txtRequestorId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtRequestorId.Size = new System.Drawing.Size(322, 22);
            this.txtRequestorId.StyleController = this.lytBasePanel;
            this.txtRequestorId.TabIndex = 11;
            // 
            // ldtWorkflow
            // 
            this.ldtWorkflow.Location = new System.Drawing.Point(119, 72);
            this.ldtWorkflow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtWorkflow.Name = "ldtWorkflow";
            this.ldtWorkflow.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtWorkflow.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtWorkflow.Properties.NullText = "";
            this.ldtWorkflow.Size = new System.Drawing.Size(322, 22);
            this.ldtWorkflow.StyleController = this.lytBasePanel;
            this.ldtWorkflow.TabIndex = 12;
            // 
            // txtRequestDesc
            // 
            this.txtRequestDesc.Location = new System.Drawing.Point(31, 142);
            this.txtRequestDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRequestDesc.Name = "txtRequestDesc";
            this.txtRequestDesc.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtRequestDesc.Size = new System.Drawing.Size(826, 371);
            this.txtRequestDesc.StyleController = this.lytBasePanel;
            this.txtRequestDesc.TabIndex = 10;
            // 
            // ldtRequestedPhaseStatus
            // 
            this.ldtRequestedPhaseStatus.Location = new System.Drawing.Point(119, 44);
            this.ldtRequestedPhaseStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtRequestedPhaseStatus.Name = "ldtRequestedPhaseStatus";
            this.ldtRequestedPhaseStatus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.ldtRequestedPhaseStatus.Properties.Appearance.Options.UseFont = true;
            this.ldtRequestedPhaseStatus.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtRequestedPhaseStatus.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtRequestedPhaseStatus.Properties.NullText = "";
            this.ldtRequestedPhaseStatus.Size = new System.Drawing.Size(322, 22);
            this.ldtRequestedPhaseStatus.StyleController = this.lytBasePanel;
            this.ldtRequestedPhaseStatus.TabIndex = 9;
            this.ldtRequestedPhaseStatus.EditValueChanged += new System.EventHandler(this.ldtRequestedPhaseStatus_EditValueChanged);
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.lciWorkflowId,
            this.lciRequestedPhaseStatus,
            this.tabbedControlGroup1,
            this.lciApprovalStatus,
            this.lciRequestorId,
            this.lciId,
            this.lciReqDate});
            this.lytGpBasePanel.Name = "lytGpBasePanel";
            this.lytGpBasePanel.Size = new System.Drawing.Size(888, 544);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem1.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem1.Control = this.ldtEmailGroup;
            this.layoutControlItem1.Location = new System.Drawing.Point(431, 56);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(431, 28);
            this.layoutControlItem1.Text = "Email Group";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(100, 16);
            // 
            // lciWorkflowId
            // 
            this.lciWorkflowId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciWorkflowId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciWorkflowId.Control = this.ldtWorkflow;
            this.lciWorkflowId.CustomizationFormText = "Workflow";
            this.lciWorkflowId.Location = new System.Drawing.Point(0, 56);
            this.lciWorkflowId.Name = "lciWorkflowId";
            this.lciWorkflowId.Size = new System.Drawing.Size(431, 28);
            this.lciWorkflowId.Text = "Workflow";
            this.lciWorkflowId.TextSize = new System.Drawing.Size(100, 16);
            // 
            // lciRequestedPhaseStatus
            // 
            this.lciRequestedPhaseStatus.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciRequestedPhaseStatus.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciRequestedPhaseStatus.Control = this.ldtRequestedPhaseStatus;
            this.lciRequestedPhaseStatus.CustomizationFormText = "RequestedPhaseStatus";
            this.lciRequestedPhaseStatus.Location = new System.Drawing.Point(0, 28);
            this.lciRequestedPhaseStatus.Name = "lciRequestedPhaseStatus";
            this.lciRequestedPhaseStatus.Size = new System.Drawing.Size(431, 28);
            this.lciRequestedPhaseStatus.Text = "Requested Status";
            this.lciRequestedPhaseStatus.TextSize = new System.Drawing.Size(100, 16);
            // 
            // tabbedControlGroup1
            // 
            this.tabbedControlGroup1.Location = new System.Drawing.Point(0, 84);
            this.tabbedControlGroup1.Name = "tabbedControlGroup1";
            this.tabbedControlGroup1.SelectedTabPage = this.layoutControlGroup2;
            this.tabbedControlGroup1.SelectedTabPageIndex = 0;
            this.tabbedControlGroup1.Size = new System.Drawing.Size(862, 434);
            this.tabbedControlGroup1.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup2,
            this.layoutControlGroup1});
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2,
            this.layoutControlItem3});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Size = new System.Drawing.Size(832, 377);
            this.layoutControlGroup2.Text = "Target Phases";
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.gcTargetPhases;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 45);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(832, 332);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.standaloneBarDockControl1;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(832, 45);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciRequestDesc});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Size = new System.Drawing.Size(832, 377);
            this.layoutControlGroup1.Text = "Request Description";
            // 
            // lciRequestDesc
            // 
            this.lciRequestDesc.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciRequestDesc.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciRequestDesc.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lciRequestDesc.Control = this.txtRequestDesc;
            this.lciRequestDesc.CustomizationFormText = "RequestDesc";
            this.lciRequestDesc.Location = new System.Drawing.Point(0, 0);
            this.lciRequestDesc.Name = "lciRequestDesc";
            this.lciRequestDesc.Size = new System.Drawing.Size(832, 377);
            this.lciRequestDesc.Text = "RequestDesc";
            this.lciRequestDesc.TextSize = new System.Drawing.Size(0, 0);
            this.lciRequestDesc.TextVisible = false;
            // 
            // lciApprovalStatus
            // 
            this.lciApprovalStatus.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciApprovalStatus.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciApprovalStatus.Control = this.txtApprovalStatus;
            this.lciApprovalStatus.CustomizationFormText = "ApprovalStatus";
            this.lciApprovalStatus.Location = new System.Drawing.Point(215, 0);
            this.lciApprovalStatus.Name = "lciApprovalStatus";
            this.lciApprovalStatus.Size = new System.Drawing.Size(216, 28);
            this.lciApprovalStatus.Text = "Approval Status";
            this.lciApprovalStatus.TextSize = new System.Drawing.Size(100, 16);
            // 
            // lciRequestorId
            // 
            this.lciRequestorId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciRequestorId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciRequestorId.Control = this.txtRequestorId;
            this.lciRequestorId.CustomizationFormText = "Requestor";
            this.lciRequestorId.Location = new System.Drawing.Point(431, 0);
            this.lciRequestorId.Name = "lciRequestorId";
            this.lciRequestorId.Size = new System.Drawing.Size(431, 28);
            this.lciRequestorId.Text = "Requestor";
            this.lciRequestorId.TextSize = new System.Drawing.Size(100, 16);
            this.lciRequestorId.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciId
            // 
            this.lciId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciId.Control = this.txtId;
            this.lciId.CustomizationFormText = "Id";
            this.lciId.Location = new System.Drawing.Point(0, 0);
            this.lciId.Name = "lciId";
            this.lciId.Size = new System.Drawing.Size(215, 28);
            this.lciId.Text = "Request Id";
            this.lciId.TextSize = new System.Drawing.Size(100, 16);
            // 
            // lciReqDate
            // 
            this.lciReqDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciReqDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciReqDate.Control = this.dtpReqDate;
            this.lciReqDate.CustomizationFormText = "ReqDate";
            this.lciReqDate.Location = new System.Drawing.Point(431, 28);
            this.lciReqDate.Name = "lciReqDate";
            this.lciReqDate.Size = new System.Drawing.Size(431, 28);
            this.lciReqDate.Text = "Request Date";
            this.lciReqDate.TextSize = new System.Drawing.Size(100, 16);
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
            // REQUEST_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(888, 599);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "REQUEST_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REQUEST";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcTargetPhases)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvTargetPhases)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtEmailGroup.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReqDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReqDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApprovalStatus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRequestorId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtWorkflow.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRequestDesc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtRequestedPhaseStatus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciWorkflowId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRequestedPhaseStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRequestDesc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciApprovalStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRequestorId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciReqDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }                
			 private DevExpress.XtraEditors.TextEdit txtId;
			 private DevExpress.XtraLayout.LayoutControlItem lciId;
			 private DevExpress.XtraEditors.DateEdit dtpReqDate;
			 private DevExpress.XtraLayout.LayoutControlItem lciReqDate;
			 private DevExpress.XtraEditors.TextEdit txtApprovalStatus;
             private DevExpress.XtraLayout.LayoutControlItem lciApprovalStatus;
             private DevExpress.XtraLayout.LayoutControlItem lciRequestedPhaseStatus;
			 private DevExpress.XtraEditors.TextEdit txtRequestorId;
			 private DevExpress.XtraLayout.LayoutControlItem lciRequestorId;
			 private DevExpress.XtraEditors.LookUpEdit ldtWorkflow;
			 private DevExpress.XtraLayout.LayoutControlItem lciWorkflowId;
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
        private DevExpress.XtraEditors.MemoEdit txtRequestDesc;
        private DevExpress.XtraEditors.LookUpEdit ldtRequestedPhaseStatus;
        private DevExpress.XtraEditors.LookUpEdit ldtEmailGroup;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem btnAddPhase;
        private DevExpress.XtraGrid.GridControl gcTargetPhases;
        private DevExpress.XtraGrid.Views.Grid.GridView gvTargetPhases;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem lciRequestDesc;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnPhaseCode;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
		
    }
}
     
