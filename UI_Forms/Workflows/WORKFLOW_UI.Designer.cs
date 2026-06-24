/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class WORKFLOW_UI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WORKFLOW_UI));
            this.lytBasePanel = new DevExpress.XtraLayout.LayoutControl();
            this.ldtEmailGroup = new DevExpress.XtraEditors.LookUpEdit();
            this.xtcWorkflowDetails = new DevExpress.XtraTab.XtraTabControl();
            this.xtpWorkflowDetails = new DevExpress.XtraTab.XtraTabPage();
            this.gcMembers = new DevExpress.XtraGrid.GridControl();
            this.gvMembers = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gclmnApproverWFRole = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnApprovalOrder = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnEmailGroup = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnExpTAT = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnEscLevel = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnRemarks = new DevExpress.XtraGrid.Columns.GridColumn();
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
            this.btnAddMember = new DevExpress.XtraBars.BarButtonItem();
            this.standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.txtName = new DevExpress.XtraEditors.TextEdit();
            this.txtCreatedBy = new DevExpress.XtraEditors.TextEdit();
            this.txtUpdatedBy = new DevExpress.XtraEditors.TextEdit();
            this.dtpCreatedDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpUpdatedDate = new DevExpress.XtraEditors.DateEdit();
            this.ckbIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.txtRemarks = new DevExpress.XtraEditors.MemoEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciName = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciIsActive = new DevExpress.XtraLayout.LayoutControlItem();
            this.tabbedControlGroup1 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciRemarks = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup3 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciCreatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCreatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ldtEmailGroup.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtcWorkflowDetails)).BeginInit();
            this.xtcWorkflowDetails.SuspendLayout();
            this.xtpWorkflowDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.ldtEmailGroup);
            this.lytBasePanel.Controls.Add(this.xtcWorkflowDetails);
            this.lytBasePanel.Controls.Add(this.txtName);
            this.lytBasePanel.Controls.Add(this.txtCreatedBy);
            this.lytBasePanel.Controls.Add(this.txtUpdatedBy);
            this.lytBasePanel.Controls.Add(this.dtpCreatedDate);
            this.lytBasePanel.Controls.Add(this.dtpUpdatedDate);
            this.lytBasePanel.Controls.Add(this.ckbIsActive);
            this.lytBasePanel.Controls.Add(this.txtRemarks);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1087, 329, 812, 500);
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(1157, 478);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // ldtEmailGroup
            // 
            this.ldtEmailGroup.Location = new System.Drawing.Point(737, 6);
            this.ldtEmailGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtEmailGroup.Name = "ldtEmailGroup";
            this.ldtEmailGroup.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtEmailGroup.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtEmailGroup.Properties.NullText = "";
            this.ldtEmailGroup.Size = new System.Drawing.Size(343, 22);
            this.ldtEmailGroup.StyleController = this.lytBasePanel;
            this.ldtEmailGroup.TabIndex = 14;
            // 
            // xtcWorkflowDetails
            // 
            this.xtcWorkflowDetails.Location = new System.Drawing.Point(18, 78);
            this.xtcWorkflowDetails.Name = "xtcWorkflowDetails";
            this.xtcWorkflowDetails.PaintStyleName = "PropertyView";
            this.xtcWorkflowDetails.SelectedTabPage = this.xtpWorkflowDetails;
            this.xtcWorkflowDetails.Size = new System.Drawing.Size(1121, 382);
            this.xtcWorkflowDetails.TabIndex = 13;
            this.xtcWorkflowDetails.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtpWorkflowDetails});
            // 
            // xtpWorkflowDetails
            // 
            this.xtpWorkflowDetails.Controls.Add(this.gcMembers);
            this.xtpWorkflowDetails.Controls.Add(this.standaloneBarDockControl1);
            this.xtpWorkflowDetails.Name = "xtpWorkflowDetails";
            this.xtpWorkflowDetails.Size = new System.Drawing.Size(1119, 358);
            this.xtpWorkflowDetails.Text = "Workflow Details";
            // 
            // gcMembers
            // 
            this.gcMembers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcMembers.Location = new System.Drawing.Point(0, 39);
            this.gcMembers.MainView = this.gvMembers;
            this.gcMembers.MenuManager = this.barManager1;
            this.gcMembers.Name = "gcMembers";
            this.gcMembers.Size = new System.Drawing.Size(1119, 319);
            this.gcMembers.TabIndex = 1;
            this.gcMembers.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvMembers});
            // 
            // gvMembers
            // 
            this.gvMembers.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gclmnApproverWFRole,
            this.gclmnApprovalOrder,
            this.gclmnEmailGroup,
            this.gclmnExpTAT,
            this.gclmnEscLevel,
            this.gclmnRemarks});
            this.gvMembers.GridControl = this.gcMembers;
            this.gvMembers.Name = "gvMembers";
            this.gvMembers.OptionsBehavior.Editable = false;
            this.gvMembers.OptionsBehavior.ReadOnly = true;
            this.gvMembers.OptionsView.ShowGroupPanel = false;
            // 
            // gclmnApproverWFRole
            // 
            this.gclmnApproverWFRole.Caption = "Approver Workflow Role";
            this.gclmnApproverWFRole.FieldName = "APPROVERWFROLEID";
            this.gclmnApproverWFRole.Name = "gclmnApproverWFRole";
            this.gclmnApproverWFRole.Visible = true;
            this.gclmnApproverWFRole.VisibleIndex = 0;
            this.gclmnApproverWFRole.Width = 189;
            // 
            // gclmnApprovalOrder
            // 
            this.gclmnApprovalOrder.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnApprovalOrder.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalOrder.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnApprovalOrder.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalOrder.Caption = "Approval Order";
            this.gclmnApprovalOrder.FieldName = "APPROVALORDER";
            this.gclmnApprovalOrder.MaxWidth = 120;
            this.gclmnApprovalOrder.Name = "gclmnApprovalOrder";
            this.gclmnApprovalOrder.Visible = true;
            this.gclmnApprovalOrder.VisibleIndex = 1;
            this.gclmnApprovalOrder.Width = 115;
            // 
            // gclmnEmailGroup
            // 
            this.gclmnEmailGroup.Caption = "Email Group";
            this.gclmnEmailGroup.FieldName = "EMAILGROUPID";
            this.gclmnEmailGroup.Name = "gclmnEmailGroup";
            this.gclmnEmailGroup.Width = 115;
            // 
            // gclmnExpTAT
            // 
            this.gclmnExpTAT.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnExpTAT.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnExpTAT.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnExpTAT.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnExpTAT.Caption = "Exp TurnAroundTime";
            this.gclmnExpTAT.FieldName = "EXPECTEDTAT";
            this.gclmnExpTAT.MaxWidth = 150;
            this.gclmnExpTAT.Name = "gclmnExpTAT";
            this.gclmnExpTAT.Visible = true;
            this.gclmnExpTAT.VisibleIndex = 2;
            this.gclmnExpTAT.Width = 118;
            // 
            // gclmnEscLevel
            // 
            this.gclmnEscLevel.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnEscLevel.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnEscLevel.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnEscLevel.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnEscLevel.Caption = "Escallation Level";
            this.gclmnEscLevel.FieldName = "ESCALLATIONLEVEL";
            this.gclmnEscLevel.MaxWidth = 120;
            this.gclmnEscLevel.Name = "gclmnEscLevel";
            this.gclmnEscLevel.Width = 115;
            // 
            // gclmnRemarks
            // 
            this.gclmnRemarks.Caption = "Remarks";
            this.gclmnRemarks.FieldName = "REMARKS";
            this.gclmnRemarks.Name = "gclmnRemarks";
            this.gclmnRemarks.Visible = true;
            this.gclmnRemarks.VisibleIndex = 3;
            this.gclmnRemarks.Width = 562;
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
            this.btnAddMember});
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
            this.bar1.FloatLocation = new System.Drawing.Point(553, 438);
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btnAddMember, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.StandaloneBarDockControl = this.standaloneBarDockControl1;
            this.bar1.Text = "Custom 4";
            // 
            // btnAddMember
            // 
            this.btnAddMember.Caption = "Add Member";
            this.btnAddMember.Id = 17;
            this.btnAddMember.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAddMember.ImageOptions.Image")));
            this.btnAddMember.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnAddMember.ImageOptions.LargeImage")));
            this.btnAddMember.Name = "btnAddMember";
            this.btnAddMember.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnAddMember_ItemClick);
            // 
            // standaloneBarDockControl1
            // 
            this.standaloneBarDockControl1.AutoSize = true;
            this.standaloneBarDockControl1.CausesValidation = false;
            this.standaloneBarDockControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.standaloneBarDockControl1.Location = new System.Drawing.Point(0, 0);
            this.standaloneBarDockControl1.Manager = this.barManager1;
            this.standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            this.standaloneBarDockControl1.Size = new System.Drawing.Size(1119, 39);
            this.standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(1157, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 508);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(1157, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 478);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1157, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 478);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(98, 7);
            this.txtName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtName.Name = "txtName";
            this.txtName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.txtName.Properties.Appearance.Options.UseFont = true;
            this.txtName.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtName.Size = new System.Drawing.Size(538, 22);
            this.txtName.StyleController = this.lytBasePanel;
            this.txtName.TabIndex = 5;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(112, 78);
            this.txtCreatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.Size = new System.Drawing.Size(420, 22);
            this.txtCreatedBy.StyleController = this.lytBasePanel;
            this.txtCreatedBy.TabIndex = 8;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Location = new System.Drawing.Point(112, 106);
            this.txtUpdatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.Size = new System.Drawing.Size(420, 22);
            this.txtUpdatedBy.StyleController = this.lytBasePanel;
            this.txtUpdatedBy.TabIndex = 9;
            // 
            // dtpCreatedDate
            // 
            this.dtpCreatedDate.EditValue = new System.DateTime(2023, 1, 4, 0, 0, 0, 0);
            this.dtpCreatedDate.Location = new System.Drawing.Point(632, 78);
            this.dtpCreatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCreatedDate.Name = "dtpCreatedDate";
            this.dtpCreatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCreatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpCreatedDate.Size = new System.Drawing.Size(507, 22);
            this.dtpCreatedDate.StyleController = this.lytBasePanel;
            this.dtpCreatedDate.TabIndex = 10;
            // 
            // dtpUpdatedDate
            // 
            this.dtpUpdatedDate.EditValue = new System.DateTime(2023, 1, 4, 0, 0, 0, 0);
            this.dtpUpdatedDate.Location = new System.Drawing.Point(632, 106);
            this.dtpUpdatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpUpdatedDate.Name = "dtpUpdatedDate";
            this.dtpUpdatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpUpdatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpUpdatedDate.Size = new System.Drawing.Size(507, 22);
            this.dtpUpdatedDate.StyleController = this.lytBasePanel;
            this.dtpUpdatedDate.TabIndex = 11;
            // 
            // ckbIsActive
            // 
            this.ckbIsActive.AutoSizeInLayoutControl = true;
            this.ckbIsActive.Location = new System.Drawing.Point(1135, 6);
            this.ckbIsActive.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsActive.Name = "ckbIsActive";
            this.ckbIsActive.Properties.Caption = "";
            this.ckbIsActive.Size = new System.Drawing.Size(19, 19);
            this.ckbIsActive.StyleController = this.lytBasePanel;
            this.ckbIsActive.TabIndex = 12;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(18, 78);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(1121, 382);
            this.txtRemarks.StyleController = this.lytBasePanel;
            this.txtRemarks.TabIndex = 6;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciName,
            this.lciIsActive,
            this.tabbedControlGroup1,
            this.simpleSeparator2,
            this.layoutControlItem2});
            this.lytGpBasePanel.Name = "Root";
            this.lytGpBasePanel.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.lytGpBasePanel.Size = new System.Drawing.Size(1157, 478);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // lciName
            // 
            this.lciName.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciName.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lciName.Control = this.txtName;
            this.lciName.CustomizationFormText = "Name";
            this.lciName.Location = new System.Drawing.Point(0, 3);
            this.lciName.Name = "lciName";
            this.lciName.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4);
            this.lciName.Size = new System.Drawing.Size(640, 30);
            this.lciName.Text = "Workflow Name";
            this.lciName.TextLocation = DevExpress.Utils.Locations.Left;
            this.lciName.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciIsActive
            // 
            this.lciIsActive.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciIsActive.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciIsActive.Control = this.ckbIsActive;
            this.lciIsActive.CustomizationFormText = "IsActive";
            this.lciIsActive.Location = new System.Drawing.Point(1083, 3);
            this.lciIsActive.Name = "lciIsActive";
            this.lciIsActive.Size = new System.Drawing.Size(74, 30);
            this.lciIsActive.Text = "IsActive";
            this.lciIsActive.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciIsActive.TextLocation = DevExpress.Utils.Locations.Left;
            this.lciIsActive.TextSize = new System.Drawing.Size(44, 16);
            this.lciIsActive.TextToControlDistance = 5;
            // 
            // tabbedControlGroup1
            // 
            this.tabbedControlGroup1.Location = new System.Drawing.Point(0, 33);
            this.tabbedControlGroup1.Name = "tabbedControlGroup1";
            this.tabbedControlGroup1.SelectedTabPage = this.layoutControlGroup2;
            this.tabbedControlGroup1.SelectedTabPageIndex = 0;
            this.tabbedControlGroup1.Size = new System.Drawing.Size(1157, 445);
            this.tabbedControlGroup1.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup2,
            this.layoutControlGroup1,
            this.layoutControlGroup3});
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Size = new System.Drawing.Size(1127, 388);
            this.layoutControlGroup2.Text = "Workflow Members Detail";
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.xtcWorkflowDetails;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1127, 388);
            this.layoutControlItem1.Text = "Workflow Details";
            this.layoutControlItem1.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciRemarks});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Size = new System.Drawing.Size(1127, 388);
            this.layoutControlGroup1.Text = "Workflow Remarks";
            this.layoutControlGroup1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciRemarks
            // 
            this.lciRemarks.Control = this.txtRemarks;
            this.lciRemarks.CustomizationFormText = "Remarks";
            this.lciRemarks.Location = new System.Drawing.Point(0, 0);
            this.lciRemarks.Name = "lciRemarks";
            this.lciRemarks.Size = new System.Drawing.Size(1127, 388);
            this.lciRemarks.Text = "Workflow Remarks";
            this.lciRemarks.TextLocation = DevExpress.Utils.Locations.Top;
            this.lciRemarks.TextSize = new System.Drawing.Size(0, 0);
            this.lciRemarks.TextVisible = false;
            // 
            // layoutControlGroup3
            // 
            this.layoutControlGroup3.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciCreatedBy,
            this.lciCreatedDate,
            this.lciUpdatedBy,
            this.lciUpdatedDate,
            this.emptySpaceItem4});
            this.layoutControlGroup3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup3.Name = "layoutControlGroup3";
            this.layoutControlGroup3.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup3.Size = new System.Drawing.Size(1127, 388);
            this.layoutControlGroup3.Text = "Audit Trail";
            this.layoutControlGroup3.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciCreatedBy
            // 
            this.lciCreatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedBy.Control = this.txtCreatedBy;
            this.lciCreatedBy.CustomizationFormText = "CreatedBy";
            this.lciCreatedBy.Location = new System.Drawing.Point(0, 0);
            this.lciCreatedBy.Name = "lciCreatedBy";
            this.lciCreatedBy.Size = new System.Drawing.Size(520, 28);
            this.lciCreatedBy.Text = "CreatedBy";
            this.lciCreatedBy.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciCreatedDate
            // 
            this.lciCreatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedDate.Control = this.dtpCreatedDate;
            this.lciCreatedDate.CustomizationFormText = "CreatedDate";
            this.lciCreatedDate.Location = new System.Drawing.Point(520, 0);
            this.lciCreatedDate.Name = "lciCreatedDate";
            this.lciCreatedDate.Size = new System.Drawing.Size(607, 28);
            this.lciCreatedDate.Text = "CreatedDate";
            this.lciCreatedDate.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciUpdatedBy
            // 
            this.lciUpdatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedBy.Control = this.txtUpdatedBy;
            this.lciUpdatedBy.CustomizationFormText = "UpdatedBy";
            this.lciUpdatedBy.Location = new System.Drawing.Point(0, 28);
            this.lciUpdatedBy.Name = "lciUpdatedBy";
            this.lciUpdatedBy.Size = new System.Drawing.Size(520, 28);
            this.lciUpdatedBy.Text = "UpdatedBy";
            this.lciUpdatedBy.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciUpdatedDate
            // 
            this.lciUpdatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedDate.Control = this.dtpUpdatedDate;
            this.lciUpdatedDate.CustomizationFormText = "UpdatedDate";
            this.lciUpdatedDate.Location = new System.Drawing.Point(520, 28);
            this.lciUpdatedDate.Name = "lciUpdatedDate";
            this.lciUpdatedDate.Size = new System.Drawing.Size(607, 28);
            this.lciUpdatedDate.Text = "UpdatedDate";
            this.lciUpdatedDate.TextSize = new System.Drawing.Size(91, 16);
            // 
            // emptySpaceItem4
            // 
            this.emptySpaceItem4.AllowHotTrack = false;
            this.emptySpaceItem4.Location = new System.Drawing.Point(0, 56);
            this.emptySpaceItem4.Name = "emptySpaceItem4";
            this.emptySpaceItem4.Size = new System.Drawing.Size(1127, 332);
            this.emptySpaceItem4.TextSize = new System.Drawing.Size(0, 0);
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.Location = new System.Drawing.Point(0, 0);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(1157, 3);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.AppearanceItemCaption.Options.UseTextOptions = true;
            this.layoutControlItem2.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.layoutControlItem2.Control = this.ldtEmailGroup;
            this.layoutControlItem2.Location = new System.Drawing.Point(640, 3);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(443, 30);
            this.layoutControlItem2.Text = "Email Group";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(91, 16);
            this.layoutControlItem2.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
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
            // WORKFLOW_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1157, 533);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "WORKFLOW_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WORKFLOW";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ldtEmailGroup.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtcWorkflowDetails)).EndInit();
            this.xtcWorkflowDetails.ResumeLayout(false);
            this.xtpWorkflowDetails.ResumeLayout(false);
            this.xtpWorkflowDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
			 private DevExpress.XtraEditors.TextEdit txtName;
             private DevExpress.XtraLayout.LayoutControlItem lciName;
             private DevExpress.XtraEditors.TextEdit txtCreatedBy;
             private DevExpress.XtraEditors.TextEdit txtUpdatedBy;
             private DevExpress.XtraEditors.DateEdit dtpCreatedDate;
             private DevExpress.XtraEditors.DateEdit dtpUpdatedDate;
			 private DevExpress.XtraEditors.CheckEdit ckbIsActive;
			 private DevExpress.XtraLayout.LayoutControlItem lciIsActive;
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
        private DevExpress.XtraTab.XtraTabControl xtcWorkflowDetails;
        private DevExpress.XtraTab.XtraTabPage xtpWorkflowDetails;
        private DevExpress.XtraEditors.MemoEdit txtRemarks;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.GridControl gcMembers;
        private DevExpress.XtraGrid.Views.Grid.GridView gvMembers;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem btnAddMember;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnApproverWFRole;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnApprovalOrder;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnExpTAT;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnEscLevel;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnRemarks;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnEmailGroup;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup3;
        private DevExpress.XtraLayout.LayoutControlItem lciCreatedBy;
        private DevExpress.XtraLayout.LayoutControlItem lciCreatedDate;
        private DevExpress.XtraLayout.LayoutControlItem lciUpdatedBy;
        private DevExpress.XtraLayout.LayoutControlItem lciUpdatedDate;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraEditors.LookUpEdit ldtEmailGroup;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem lciRemarks;
		
    }
}
     
