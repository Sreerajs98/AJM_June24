/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class JOBPMDINFO_UI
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
            this.txtId = new DevExpress.XtraEditors.TextEdit();
            this.txtJobPMDNotes = new DevExpress.XtraEditors.TextEdit();
            this.txtJobCode = new DevExpress.XtraEditors.TextEdit();
            this.txtJobPMDRev = new DevExpress.XtraEditors.TextEdit();
            this.txtCreatedBy = new DevExpress.XtraEditors.TextEdit();
            this.txtUpdatedBy = new DevExpress.XtraEditors.TextEdit();
            this.dtpCreatedDate = new DevExpress.XtraEditors.DateEdit();
            this.dtpUpdatedDate = new DevExpress.XtraEditors.DateEdit();
            this.ckbIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciJobPMDNotes = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciJobCode = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciJobPMDRev = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCreatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCreatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciIsActive = new DevExpress.XtraLayout.LayoutControlItem();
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
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobPMDNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobPMDRev.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobPMDNotes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobPMDRev)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.txtId);
            this.lytBasePanel.Controls.Add(this.txtJobPMDNotes);
            this.lytBasePanel.Controls.Add(this.txtJobCode);
            this.lytBasePanel.Controls.Add(this.txtJobPMDRev);
            this.lytBasePanel.Controls.Add(this.txtCreatedBy);
            this.lytBasePanel.Controls.Add(this.txtUpdatedBy);
            this.lytBasePanel.Controls.Add(this.dtpCreatedDate);
            this.lytBasePanel.Controls.Add(this.dtpUpdatedDate);
            this.lytBasePanel.Controls.Add(this.ckbIsActive);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(657, 434);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(95, 16);
            this.txtId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(546, 22);
            this.txtId.StyleController = this.lytBasePanel;
            this.txtId.TabIndex = 4;
            // 
            // txtJobPMDNotes
            // 
            this.txtJobPMDNotes.Location = new System.Drawing.Point(95, 44);
            this.txtJobPMDNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtJobPMDNotes.Name = "txtJobPMDNotes";
            this.txtJobPMDNotes.Size = new System.Drawing.Size(546, 22);
            this.txtJobPMDNotes.StyleController = this.lytBasePanel;
            this.txtJobPMDNotes.TabIndex = 5;
            // 
            // txtJobCode
            // 
            this.txtJobCode.Location = new System.Drawing.Point(95, 72);
            this.txtJobCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtJobCode.Name = "txtJobCode";
            this.txtJobCode.Size = new System.Drawing.Size(546, 22);
            this.txtJobCode.StyleController = this.lytBasePanel;
            this.txtJobCode.TabIndex = 6;
            // 
            // txtJobPMDRev
            // 
            this.txtJobPMDRev.Location = new System.Drawing.Point(95, 100);
            this.txtJobPMDRev.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtJobPMDRev.Name = "txtJobPMDRev";
            this.txtJobPMDRev.Size = new System.Drawing.Size(546, 22);
            this.txtJobPMDRev.StyleController = this.lytBasePanel;
            this.txtJobPMDRev.TabIndex = 7;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(95, 128);
            this.txtCreatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.Size = new System.Drawing.Size(546, 22);
            this.txtCreatedBy.StyleController = this.lytBasePanel;
            this.txtCreatedBy.TabIndex = 8;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Location = new System.Drawing.Point(95, 156);
            this.txtUpdatedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.Size = new System.Drawing.Size(546, 22);
            this.txtUpdatedBy.StyleController = this.lytBasePanel;
            this.txtUpdatedBy.TabIndex = 9;
            // 
            // dtpCreatedDate
            // 
            this.dtpCreatedDate.EditValue = new System.DateTime(2023, 2, 2, 0, 0, 0, 0);
            this.dtpCreatedDate.Location = new System.Drawing.Point(95, 184);
            this.dtpCreatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCreatedDate.Name = "dtpCreatedDate";
            this.dtpCreatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpCreatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpCreatedDate.Size = new System.Drawing.Size(546, 22);
            this.dtpCreatedDate.StyleController = this.lytBasePanel;
            this.dtpCreatedDate.TabIndex = 10;
            // 
            // dtpUpdatedDate
            // 
            this.dtpUpdatedDate.EditValue = new System.DateTime(2023, 2, 2, 0, 0, 0, 0);
            this.dtpUpdatedDate.Location = new System.Drawing.Point(95, 212);
            this.dtpUpdatedDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpUpdatedDate.Name = "dtpUpdatedDate";
            this.dtpUpdatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpUpdatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpUpdatedDate.Size = new System.Drawing.Size(546, 22);
            this.dtpUpdatedDate.StyleController = this.lytBasePanel;
            this.dtpUpdatedDate.TabIndex = 11;
            // 
            // ckbIsActive
            // 
            this.ckbIsActive.Location = new System.Drawing.Point(95, 240);
            this.ckbIsActive.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsActive.Name = "ckbIsActive";
            this.ckbIsActive.Size = new System.Drawing.Size(546, 20);
            this.ckbIsActive.StyleController = this.lytBasePanel;
            this.ckbIsActive.TabIndex = 12;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciId,
            this.lciJobPMDNotes,
            this.lciJobCode,
            this.lciJobPMDRev,
            this.lciCreatedBy,
            this.lciUpdatedBy,
            this.lciCreatedDate,
            this.lciUpdatedDate,
            this.lciIsActive});
            this.lytGpBasePanel.Name = "lytGpBasePanel";
            this.lytGpBasePanel.Size = new System.Drawing.Size(657, 434);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // lciId
            // 
            this.lciId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciId.Control = this.txtId;
            this.lciId.CustomizationFormText = "Id";
            this.lciId.Location = new System.Drawing.Point(0, 0);
            this.lciId.Name = "lciId";
            this.lciId.Size = new System.Drawing.Size(631, 28);
            this.lciId.Text = "Id";
            this.lciId.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciJobPMDNotes
            // 
            this.lciJobPMDNotes.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciJobPMDNotes.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciJobPMDNotes.Control = this.txtJobPMDNotes;
            this.lciJobPMDNotes.CustomizationFormText = "JobPMDNotes";
            this.lciJobPMDNotes.Location = new System.Drawing.Point(0, 28);
            this.lciJobPMDNotes.Name = "lciJobPMDNotes";
            this.lciJobPMDNotes.Size = new System.Drawing.Size(631, 28);
            this.lciJobPMDNotes.Text = "JobPMDNotes";
            this.lciJobPMDNotes.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciJobCode
            // 
            this.lciJobCode.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciJobCode.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciJobCode.Control = this.txtJobCode;
            this.lciJobCode.CustomizationFormText = "JobCode";
            this.lciJobCode.Location = new System.Drawing.Point(0, 56);
            this.lciJobCode.Name = "lciJobCode";
            this.lciJobCode.Size = new System.Drawing.Size(631, 28);
            this.lciJobCode.Text = "JobCode";
            this.lciJobCode.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciJobPMDRev
            // 
            this.lciJobPMDRev.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciJobPMDRev.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciJobPMDRev.Control = this.txtJobPMDRev;
            this.lciJobPMDRev.CustomizationFormText = "JobPMDRev";
            this.lciJobPMDRev.Location = new System.Drawing.Point(0, 84);
            this.lciJobPMDRev.Name = "lciJobPMDRev";
            this.lciJobPMDRev.Size = new System.Drawing.Size(631, 28);
            this.lciJobPMDRev.Text = "JobPMDRev";
            this.lciJobPMDRev.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciCreatedBy
            // 
            this.lciCreatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedBy.Control = this.txtCreatedBy;
            this.lciCreatedBy.CustomizationFormText = "CreatedBy";
            this.lciCreatedBy.Location = new System.Drawing.Point(0, 112);
            this.lciCreatedBy.Name = "lciCreatedBy";
            this.lciCreatedBy.Size = new System.Drawing.Size(631, 28);
            this.lciCreatedBy.Text = "CreatedBy";
            this.lciCreatedBy.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciUpdatedBy
            // 
            this.lciUpdatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedBy.Control = this.txtUpdatedBy;
            this.lciUpdatedBy.CustomizationFormText = "UpdatedBy";
            this.lciUpdatedBy.Location = new System.Drawing.Point(0, 140);
            this.lciUpdatedBy.Name = "lciUpdatedBy";
            this.lciUpdatedBy.Size = new System.Drawing.Size(631, 28);
            this.lciUpdatedBy.Text = "UpdatedBy";
            this.lciUpdatedBy.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciCreatedDate
            // 
            this.lciCreatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCreatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCreatedDate.Control = this.dtpCreatedDate;
            this.lciCreatedDate.CustomizationFormText = "CreatedDate";
            this.lciCreatedDate.Location = new System.Drawing.Point(0, 168);
            this.lciCreatedDate.Name = "lciCreatedDate";
            this.lciCreatedDate.Size = new System.Drawing.Size(631, 28);
            this.lciCreatedDate.Text = "CreatedDate";
            this.lciCreatedDate.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciUpdatedDate
            // 
            this.lciUpdatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUpdatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUpdatedDate.Control = this.dtpUpdatedDate;
            this.lciUpdatedDate.CustomizationFormText = "UpdatedDate";
            this.lciUpdatedDate.Location = new System.Drawing.Point(0, 196);
            this.lciUpdatedDate.Name = "lciUpdatedDate";
            this.lciUpdatedDate.Size = new System.Drawing.Size(631, 28);
            this.lciUpdatedDate.Text = "UpdatedDate";
            this.lciUpdatedDate.TextSize = new System.Drawing.Size(76, 16);
            // 
            // lciIsActive
            // 
            this.lciIsActive.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciIsActive.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciIsActive.Control = this.ckbIsActive;
            this.lciIsActive.CustomizationFormText = "IsActive";
            this.lciIsActive.Location = new System.Drawing.Point(0, 224);
            this.lciIsActive.Name = "lciIsActive";
            this.lciIsActive.Size = new System.Drawing.Size(631, 184);
            this.lciIsActive.Text = "IsActive";
            this.lciIsActive.TextSize = new System.Drawing.Size(76, 16);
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
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(657, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 464);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(657, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 434);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(657, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 434);
            // 
            // JOBPMDINFO_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(657, 489);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "JOBPMDINFO_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "JOBPMDINFO";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobPMDNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobPMDRev.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUpdatedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpCreatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpUpdatedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobPMDNotes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobPMDRev)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCreatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdatedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }                
			 private DevExpress.XtraEditors.TextEdit txtId;
			 private DevExpress.XtraLayout.LayoutControlItem lciId;
			 private DevExpress.XtraEditors.TextEdit txtJobPMDNotes;
			 private DevExpress.XtraLayout.LayoutControlItem lciJobPMDNotes;
			 private DevExpress.XtraEditors.TextEdit txtJobCode;
			 private DevExpress.XtraLayout.LayoutControlItem lciJobCode;
			 private DevExpress.XtraEditors.TextEdit txtJobPMDRev;
			 private DevExpress.XtraLayout.LayoutControlItem lciJobPMDRev;
			 private DevExpress.XtraEditors.TextEdit txtCreatedBy;
			 private DevExpress.XtraLayout.LayoutControlItem lciCreatedBy;
			 private DevExpress.XtraEditors.TextEdit txtUpdatedBy;
			 private DevExpress.XtraLayout.LayoutControlItem lciUpdatedBy;
			 private DevExpress.XtraEditors.DateEdit dtpCreatedDate;
			 private DevExpress.XtraLayout.LayoutControlItem lciCreatedDate;
			 private DevExpress.XtraEditors.DateEdit dtpUpdatedDate;
			 private DevExpress.XtraLayout.LayoutControlItem lciUpdatedDate;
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
		
    }
}
     
