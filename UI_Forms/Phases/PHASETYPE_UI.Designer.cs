/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class PHASETYPE_UI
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
            this.txtPhaseTypeCode = new DevExpress.XtraEditors.TextEdit();
            this.txtPhaseRange = new DevExpress.XtraEditors.TextEdit();
            this.txtRangeStart = new DevExpress.XtraEditors.TextEdit();
            this.txtRangeEnd = new DevExpress.XtraEditors.TextEdit();
            this.ckbIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.txtPhaseDesc = new DevExpress.XtraEditors.MemoEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciPhaseTypeCode = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciPhaseDesc = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciPhaseRange = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciRangeStart = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciRangeEnd = new DevExpress.XtraLayout.LayoutControlItem();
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
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseTypeCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseRange.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRangeStart.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRangeEnd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseDesc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPhaseTypeCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPhaseDesc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPhaseRange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRangeStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRangeEnd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.txtId);
            this.lytBasePanel.Controls.Add(this.txtPhaseTypeCode);
            this.lytBasePanel.Controls.Add(this.txtPhaseRange);
            this.lytBasePanel.Controls.Add(this.txtRangeStart);
            this.lytBasePanel.Controls.Add(this.txtRangeEnd);
            this.lytBasePanel.Controls.Add(this.ckbIsActive);
            this.lytBasePanel.Controls.Add(this.txtPhaseDesc);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(655, 278);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(110, 16);
            this.txtId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(79, 22);
            this.txtId.StyleController = this.lytBasePanel;
            this.txtId.TabIndex = 4;
            // 
            // txtPhaseTypeCode
            // 
            this.txtPhaseTypeCode.Location = new System.Drawing.Point(110, 44);
            this.txtPhaseTypeCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhaseTypeCode.Name = "txtPhaseTypeCode";
            this.txtPhaseTypeCode.Size = new System.Drawing.Size(410, 22);
            this.txtPhaseTypeCode.StyleController = this.lytBasePanel;
            this.txtPhaseTypeCode.TabIndex = 5;
            // 
            // txtPhaseRange
            // 
            this.txtPhaseRange.Location = new System.Drawing.Point(110, 212);
            this.txtPhaseRange.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhaseRange.Name = "txtPhaseRange";
            this.txtPhaseRange.Size = new System.Drawing.Size(529, 22);
            this.txtPhaseRange.StyleController = this.lytBasePanel;
            this.txtPhaseRange.TabIndex = 7;
            // 
            // txtRangeStart
            // 
            this.txtRangeStart.Location = new System.Drawing.Point(110, 240);
            this.txtRangeStart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRangeStart.Name = "txtRangeStart";
            this.txtRangeStart.Size = new System.Drawing.Size(214, 22);
            this.txtRangeStart.StyleController = this.lytBasePanel;
            this.txtRangeStart.TabIndex = 8;
            // 
            // txtRangeEnd
            // 
            this.txtRangeEnd.Location = new System.Drawing.Point(424, 240);
            this.txtRangeEnd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRangeEnd.Name = "txtRangeEnd";
            this.txtRangeEnd.Size = new System.Drawing.Size(215, 22);
            this.txtRangeEnd.StyleController = this.lytBasePanel;
            this.txtRangeEnd.TabIndex = 9;
            // 
            // ckbIsActive
            // 
            this.ckbIsActive.AutoSizeInLayoutControl = true;
            this.ckbIsActive.Location = new System.Drawing.Point(620, 44);
            this.ckbIsActive.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsActive.Name = "ckbIsActive";
            this.ckbIsActive.Properties.Caption = "";
            this.ckbIsActive.Size = new System.Drawing.Size(19, 19);
            this.ckbIsActive.StyleController = this.lytBasePanel;
            this.ckbIsActive.TabIndex = 10;
            // 
            // txtPhaseDesc
            // 
            this.txtPhaseDesc.Location = new System.Drawing.Point(110, 72);
            this.txtPhaseDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhaseDesc.Name = "txtPhaseDesc";
            this.txtPhaseDesc.Size = new System.Drawing.Size(529, 134);
            this.txtPhaseDesc.StyleController = this.lytBasePanel;
            this.txtPhaseDesc.TabIndex = 6;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciId,
            this.lciPhaseTypeCode,
            this.lciPhaseDesc,
            this.lciPhaseRange,
            this.lciRangeStart,
            this.lciRangeEnd,
            this.lciIsActive,
            this.emptySpaceItem3});
            this.lytGpBasePanel.Name = "lytGpBasePanel";
            this.lytGpBasePanel.Size = new System.Drawing.Size(655, 278);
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
            this.lciId.Size = new System.Drawing.Size(179, 28);
            this.lciId.Text = "Id";
            this.lciId.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciPhaseTypeCode
            // 
            this.lciPhaseTypeCode.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciPhaseTypeCode.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciPhaseTypeCode.Control = this.txtPhaseTypeCode;
            this.lciPhaseTypeCode.CustomizationFormText = "PhaseTypeCode";
            this.lciPhaseTypeCode.Location = new System.Drawing.Point(0, 28);
            this.lciPhaseTypeCode.Name = "lciPhaseTypeCode";
            this.lciPhaseTypeCode.Size = new System.Drawing.Size(510, 28);
            this.lciPhaseTypeCode.Text = "PhaseTypeCode";
            this.lciPhaseTypeCode.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciPhaseDesc
            // 
            this.lciPhaseDesc.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciPhaseDesc.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciPhaseDesc.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lciPhaseDesc.Control = this.txtPhaseDesc;
            this.lciPhaseDesc.CustomizationFormText = "PhaseDesc";
            this.lciPhaseDesc.Location = new System.Drawing.Point(0, 56);
            this.lciPhaseDesc.Name = "lciPhaseDesc";
            this.lciPhaseDesc.Size = new System.Drawing.Size(629, 140);
            this.lciPhaseDesc.Text = "PhaseDesc";
            this.lciPhaseDesc.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciPhaseRange
            // 
            this.lciPhaseRange.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciPhaseRange.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciPhaseRange.Control = this.txtPhaseRange;
            this.lciPhaseRange.CustomizationFormText = "PhaseRange";
            this.lciPhaseRange.Location = new System.Drawing.Point(0, 196);
            this.lciPhaseRange.Name = "lciPhaseRange";
            this.lciPhaseRange.Size = new System.Drawing.Size(629, 28);
            this.lciPhaseRange.Text = "PhaseRange";
            this.lciPhaseRange.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciRangeStart
            // 
            this.lciRangeStart.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciRangeStart.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciRangeStart.Control = this.txtRangeStart;
            this.lciRangeStart.CustomizationFormText = "RangeStart";
            this.lciRangeStart.Location = new System.Drawing.Point(0, 224);
            this.lciRangeStart.Name = "lciRangeStart";
            this.lciRangeStart.Size = new System.Drawing.Size(314, 28);
            this.lciRangeStart.Text = "RangeStart";
            this.lciRangeStart.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciRangeEnd
            // 
            this.lciRangeEnd.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciRangeEnd.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciRangeEnd.Control = this.txtRangeEnd;
            this.lciRangeEnd.CustomizationFormText = "RangeEnd";
            this.lciRangeEnd.Location = new System.Drawing.Point(314, 224);
            this.lciRangeEnd.Name = "lciRangeEnd";
            this.lciRangeEnd.Size = new System.Drawing.Size(315, 28);
            this.lciRangeEnd.Text = "RangeEnd";
            this.lciRangeEnd.TextSize = new System.Drawing.Size(91, 16);
            // 
            // lciIsActive
            // 
            this.lciIsActive.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciIsActive.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciIsActive.Control = this.ckbIsActive;
            this.lciIsActive.CustomizationFormText = "IsActive";
            this.lciIsActive.Location = new System.Drawing.Point(510, 28);
            this.lciIsActive.Name = "lciIsActive";
            this.lciIsActive.Size = new System.Drawing.Size(119, 28);
            this.lciIsActive.Text = "IsActive";
            this.lciIsActive.TextSize = new System.Drawing.Size(91, 16);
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
            this.barDockControlTop.Size = new System.Drawing.Size(655, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 308);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(655, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 278);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(655, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 278);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(179, 0);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(450, 28);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // PHASETYPE_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(655, 333);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "PHASETYPE_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PHASETYPE";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseTypeCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseRange.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRangeStart.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRangeEnd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhaseDesc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPhaseTypeCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPhaseDesc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPhaseRange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRangeStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRangeEnd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }                
			 private DevExpress.XtraEditors.TextEdit txtId;
			 private DevExpress.XtraLayout.LayoutControlItem lciId;
			 private DevExpress.XtraEditors.TextEdit txtPhaseTypeCode;
             private DevExpress.XtraLayout.LayoutControlItem lciPhaseTypeCode;
			 private DevExpress.XtraLayout.LayoutControlItem lciPhaseDesc;
			 private DevExpress.XtraEditors.TextEdit txtPhaseRange;
			 private DevExpress.XtraLayout.LayoutControlItem lciPhaseRange;
			 private DevExpress.XtraEditors.TextEdit txtRangeStart;
			 private DevExpress.XtraLayout.LayoutControlItem lciRangeStart;
			 private DevExpress.XtraEditors.TextEdit txtRangeEnd;
			 private DevExpress.XtraLayout.LayoutControlItem lciRangeEnd;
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
        private DevExpress.XtraEditors.MemoEdit txtPhaseDesc;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
		
    }
}
     
