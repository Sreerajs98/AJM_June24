/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class JOBSHPINFO_UI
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
            this.lytBasePanel = new DevExpress.XtraLayout.LayoutControl();
            this.jobSearchUC1 = new AJM.UserControls.JobSearchUC();
            this.txtCreatedBy = new DevExpress.XtraEditors.TextEdit();
            this.txtUpdatedBy = new DevExpress.XtraEditors.TextEdit();
            this.dtpCreatedDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpUpdatedDate = new DevExpress.XtraEditors.DateEdit();
            this.txtShippingNotes = new DevExpress.XtraEditors.MemoEdit();
            this.ldtJob = new DevExpress.XtraEditors.LookUpEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.tabbedControlGroup1 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciJobId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciShippingNotes = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lciCreatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCreatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.btnAdd = new DevExpress.XtraBars.BarButtonItem();
            this.btnUpdate = new DevExpress.XtraBars.BarButtonItem();
            this.btnDelete = new DevExpress.XtraBars.BarButtonItem();
            this.btnSearch = new DevExpress.XtraBars.BarButtonItem();
            this.btnCancel = new DevExpress.XtraBars.BarButtonItem();
            this.btnQuit = new DevExpress.XtraBars.BarButtonItem();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtShippingNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtJob.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciShippingNotes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.jobSearchUC1);
            this.lytBasePanel.Controls.Add(this.txtCreatedBy);
            this.lytBasePanel.Controls.Add(this.txtUpdatedBy);
            this.lytBasePanel.Controls.Add(this.dtpCreatedDate);
            this.lytBasePanel.Controls.Add(this.dtpUpdatedDate);
            this.lytBasePanel.Controls.Add(this.txtShippingNotes);
            this.lytBasePanel.Controls.Add(this.ldtJob);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(775, 445);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // jobSearchUC1
            // 
            this.jobSearchUC1.Location = new System.Drawing.Point(14, 14);
            this.jobSearchUC1.Name = "jobSearchUC1";
            this.jobSearchUC1.Size = new System.Drawing.Size(167, 417);
            this.jobSearchUC1.TabIndex = 11;
            this.jobSearchUC1.JobSearchSelection += new AJM.UserControls.JobSearchHandler(this.jobSearchUC1_JobSearchSelection);
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(284, 58);
            this.txtCreatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.Size = new System.Drawing.Size(185, 22);
            this.txtCreatedBy.StyleController = this.lytBasePanel;
            this.txtCreatedBy.TabIndex = 7;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Location = new System.Drawing.Point(284, 86);
            this.txtUpdatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.Size = new System.Drawing.Size(185, 22);
            this.txtUpdatedBy.StyleController = this.lytBasePanel;
            this.txtUpdatedBy.TabIndex = 8;
            // 
            // dtpCreatedDate
            // 
            this.dtpCreatedDate.EditValue = new System.DateTime(2022, 12, 8, 0, 0, 0, 0);
            this.dtpCreatedDate.Location = new System.Drawing.Point(559, 58);
            this.dtpCreatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCreatedDate.Name = "dtpCreatedDate";
            this.dtpCreatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCreatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpCreatedDate.Size = new System.Drawing.Size(185, 22);
            this.dtpCreatedDate.StyleController = this.lytBasePanel;
            this.dtpCreatedDate.TabIndex = 9;
            // 
            // dtpUpdatedDate
            // 
            this.dtpUpdatedDate.EditValue = new System.DateTime(2022, 12, 8, 0, 0, 0, 0);
            this.dtpUpdatedDate.Location = new System.Drawing.Point(559, 86);
            this.dtpUpdatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpUpdatedDate.Name = "dtpUpdatedDate";
            this.dtpUpdatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpUpdatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpUpdatedDate.Size = new System.Drawing.Size(185, 22);
            this.dtpUpdatedDate.StyleController = this.lytBasePanel;
            this.dtpUpdatedDate.TabIndex = 10;
            // 
            // txtShippingNotes
            // 
            this.txtShippingNotes.Location = new System.Drawing.Point(284, 86);
            this.txtShippingNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtShippingNotes.Name = "txtShippingNotes";
            this.txtShippingNotes.Size = new System.Drawing.Size(460, 328);
            this.txtShippingNotes.StyleController = this.lytBasePanel;
            this.txtShippingNotes.TabIndex = 5;
            // 
            // ldtJob
            // 
            this.ldtJob.Location = new System.Drawing.Point(284, 58);
            this.ldtJob.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtJob.Name = "ldtJob";
            this.ldtJob.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtJob.Properties.NullText = "";
            this.ldtJob.Size = new System.Drawing.Size(460, 22);
            this.ldtJob.StyleController = this.lytBasePanel;
            this.ldtJob.TabIndex = 6;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.tabbedControlGroup1,
            this.layoutControlItem1});
            this.lytGpBasePanel.Name = "lytGpBasePanel";
            this.lytGpBasePanel.Size = new System.Drawing.Size(775, 445);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // tabbedControlGroup1
            // 
            this.tabbedControlGroup1.Location = new System.Drawing.Point(169, 0);
            this.tabbedControlGroup1.Name = "tabbedControlGroup1";
            this.tabbedControlGroup1.SelectedTabPage = this.layoutControlGroup1;
            this.tabbedControlGroup1.SelectedTabPageIndex = 0;
            this.tabbedControlGroup1.Size = new System.Drawing.Size(580, 419);
            this.tabbedControlGroup1.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup1,
            this.layoutControlGroup2});
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciJobId,
            this.lciShippingNotes});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Size = new System.Drawing.Size(550, 362);
            this.layoutControlGroup1.Text = "Job Shipping Information";
            // 
            // lciJobId
            // 
            this.lciJobId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciJobId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciJobId.Control = this.ldtJob;
            this.lciJobId.CustomizationFormText = "Job Code";
            this.lciJobId.Location = new System.Drawing.Point(0, 0);
            this.lciJobId.Name = "lciJobId";
            this.lciJobId.Size = new System.Drawing.Size(550, 28);
            this.lciJobId.Text = "Job Code";
            this.lciJobId.TextSize = new System.Drawing.Size(81, 16);
            // 
            // lciShippingNotes
            // 
            this.lciShippingNotes.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciShippingNotes.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciShippingNotes.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lciShippingNotes.Control = this.txtShippingNotes;
            this.lciShippingNotes.CustomizationFormText = "ShippingNotes";
            this.lciShippingNotes.Location = new System.Drawing.Point(0, 28);
            this.lciShippingNotes.Name = "lciShippingNotes";
            this.lciShippingNotes.Size = new System.Drawing.Size(550, 334);
            this.lciShippingNotes.Text = "ShippingNotes";
            this.lciShippingNotes.TextSize = new System.Drawing.Size(81, 16);
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem3,
            this.lciCreatedBy,
            this.lciCreatedDate,
            this.lciUpdatedBy,
            this.lciUpdatedDate});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Size = new System.Drawing.Size(550, 362);
            this.layoutControlGroup2.Text = "Audit Trail";
            this.layoutControlGroup2.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(0, 56);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(550, 306);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lciCreatedBy
            // 
            this.lciCreatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedBy.Control = this.txtCreatedBy;
            this.lciCreatedBy.CustomizationFormText = "CreatedBy";
            this.lciCreatedBy.Location = new System.Drawing.Point(0, 0);
            this.lciCreatedBy.Name = "lciCreatedBy";
            this.lciCreatedBy.Size = new System.Drawing.Size(275, 28);
            this.lciCreatedBy.Text = "CreatedBy";
            this.lciCreatedBy.TextSize = new System.Drawing.Size(81, 16);
            // 
            // lciCreatedDate
            // 
            this.lciCreatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedDate.Control = this.dtpCreatedDate;
            this.lciCreatedDate.CustomizationFormText = "CreatedDate";
            this.lciCreatedDate.Location = new System.Drawing.Point(275, 0);
            this.lciCreatedDate.Name = "lciCreatedDate";
            this.lciCreatedDate.Size = new System.Drawing.Size(275, 28);
            this.lciCreatedDate.Text = "CreatedDate";
            this.lciCreatedDate.TextSize = new System.Drawing.Size(81, 16);
            // 
            // lciUpdatedBy
            // 
            this.lciUpdatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedBy.Control = this.txtUpdatedBy;
            this.lciUpdatedBy.CustomizationFormText = "UpdatedBy";
            this.lciUpdatedBy.Location = new System.Drawing.Point(0, 28);
            this.lciUpdatedBy.Name = "lciUpdatedBy";
            this.lciUpdatedBy.Size = new System.Drawing.Size(275, 28);
            this.lciUpdatedBy.Text = "UpdatedBy";
            this.lciUpdatedBy.TextSize = new System.Drawing.Size(81, 16);
            // 
            // lciUpdatedDate
            // 
            this.lciUpdatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedDate.Control = this.dtpUpdatedDate;
            this.lciUpdatedDate.CustomizationFormText = "UpdatedDate";
            this.lciUpdatedDate.Location = new System.Drawing.Point(275, 28);
            this.lciUpdatedDate.Name = "lciUpdatedDate";
            this.lciUpdatedDate.Size = new System.Drawing.Size(275, 28);
            this.lciUpdatedDate.Text = "UpdatedDate";
            this.lciUpdatedDate.TextSize = new System.Drawing.Size(81, 16);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.jobSearchUC1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.MaxSize = new System.Drawing.Size(169, 0);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(169, 82);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Padding = new DevExpress.XtraLayout.Utils.Padding(1, 1, 1, 1);
            this.layoutControlItem1.Size = new System.Drawing.Size(169, 419);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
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
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar2,
            this.bar3});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.btnAdd,
            this.btnUpdate,
            this.btnSearch,
            this.btnCancel,
            this.btnDelete,
            this.btnQuit});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 17;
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
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(775, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 475);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(775, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 445);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(775, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 445);
            // 
            // JOBSHPINFO_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(775, 500);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "JOBSHPINFO_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "JOBSHPINFO";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtShippingNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtJob.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciShippingNotes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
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
        private DevExpress.XtraEditors.MemoEdit txtShippingNotes;
        private DevExpress.XtraEditors.LookUpEdit ldtJob;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem lciJobId;
        private DevExpress.XtraLayout.LayoutControlItem lciShippingNotes;
        private UserControls.JobSearchUC jobSearchUC1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.LayoutControlItem lciCreatedBy;
        private DevExpress.XtraLayout.LayoutControlItem lciCreatedDate;
        private DevExpress.XtraLayout.LayoutControlItem lciUpdatedBy;
        private DevExpress.XtraLayout.LayoutControlItem lciUpdatedDate;
		
    }
}
     
