/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  Securities.UI_Forms
{
    partial class APPUSER_UI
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
            this.txtAppid = new DevExpress.XtraEditors.TextEdit();
            this.ldtUserid = new DevExpress.XtraEditors.LookUpEdit();
            this.dtpAssigneddate = new DevExpress.XtraEditors.DateEdit();
            this.ckbIsactive = new DevExpress.XtraEditors.CheckEdit();
            this.txtRemarks = new DevExpress.XtraEditors.TextEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciAppid = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUserid = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciAssigneddate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciIsactive = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciRemarks = new DevExpress.XtraLayout.LayoutControlItem();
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
            ((System.ComponentModel.ISupportInitialize)(this.txtAppid.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtUserid.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpAssigneddate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpAssigneddate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsactive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAppid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUserid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAssigneddate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsactive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.txtId);
            this.lytBasePanel.Controls.Add(this.txtAppid);
            this.lytBasePanel.Controls.Add(this.ldtUserid);
            this.lytBasePanel.Controls.Add(this.dtpAssigneddate);
            this.lytBasePanel.Controls.Add(this.ckbIsactive);
            this.lytBasePanel.Controls.Add(this.txtRemarks);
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
            this.txtId.Location = new System.Drawing.Point(109, 16);
            this.txtId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(532, 22);
            this.txtId.StyleController = this.lytBasePanel;
            this.txtId.TabIndex = 4;
            // 
            // txtAppid
            // 
            this.txtAppid.Location = new System.Drawing.Point(109, 44);
            this.txtAppid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAppid.Name = "txtAppid";
            this.txtAppid.Size = new System.Drawing.Size(532, 22);
            this.txtAppid.StyleController = this.lytBasePanel;
            this.txtAppid.TabIndex = 5;
            // 
            // ldtUserid
            // 
            this.ldtUserid.Location = new System.Drawing.Point(109, 72);
            this.ldtUserid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtUserid.Name = "ldtUserid";
            this.ldtUserid.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtUserid.Properties.NullText = "";
            this.ldtUserid.Size = new System.Drawing.Size(532, 22);
            this.ldtUserid.StyleController = this.lytBasePanel;
            this.ldtUserid.TabIndex = 6;
            // 
            // dtpAssigneddate
            // 
            this.dtpAssigneddate.EditValue = new System.DateTime(2023, 1, 29, 0, 0, 0, 0);
            this.dtpAssigneddate.Location = new System.Drawing.Point(109, 100);
            this.dtpAssigneddate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpAssigneddate.Name = "dtpAssigneddate";
            this.dtpAssigneddate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpAssigneddate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpAssigneddate.Size = new System.Drawing.Size(532, 22);
            this.dtpAssigneddate.StyleController = this.lytBasePanel;
            this.dtpAssigneddate.TabIndex = 7;
            // 
            // ckbIsactive
            // 
            this.ckbIsactive.Location = new System.Drawing.Point(109, 128);
            this.ckbIsactive.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsactive.Name = "ckbIsactive";
            this.ckbIsactive.Size = new System.Drawing.Size(532, 20);
            this.ckbIsactive.StyleController = this.lytBasePanel;
            this.ckbIsactive.TabIndex = 8;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(109, 154);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(532, 22);
            this.txtRemarks.StyleController = this.lytBasePanel;
            this.txtRemarks.TabIndex = 9;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciId,
            this.lciAppid,
            this.lciUserid,
            this.lciAssigneddate,
            this.lciIsactive,
            this.lciRemarks});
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
            this.lciId.Text = "ID";
            this.lciId.TextSize = new System.Drawing.Size(90, 16);
            // 
            // lciAppid
            // 
            this.lciAppid.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciAppid.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciAppid.Control = this.txtAppid;
            this.lciAppid.CustomizationFormText = "Appid";
            this.lciAppid.Location = new System.Drawing.Point(0, 28);
            this.lciAppid.Name = "lciAppid";
            this.lciAppid.Size = new System.Drawing.Size(631, 28);
            this.lciAppid.Text = "APPID";
            this.lciAppid.TextSize = new System.Drawing.Size(90, 16);
            // 
            // lciUserid
            // 
            this.lciUserid.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUserid.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUserid.Control = this.ldtUserid;
            this.lciUserid.CustomizationFormText = "Userid";
            this.lciUserid.Location = new System.Drawing.Point(0, 56);
            this.lciUserid.Name = "lciUserid";
            this.lciUserid.Size = new System.Drawing.Size(631, 28);
            this.lciUserid.Text = "USERID";
            this.lciUserid.TextSize = new System.Drawing.Size(90, 16);
            // 
            // lciAssigneddate
            // 
            this.lciAssigneddate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciAssigneddate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciAssigneddate.Control = this.dtpAssigneddate;
            this.lciAssigneddate.CustomizationFormText = "Assigneddate";
            this.lciAssigneddate.Location = new System.Drawing.Point(0, 84);
            this.lciAssigneddate.Name = "lciAssigneddate";
            this.lciAssigneddate.Size = new System.Drawing.Size(631, 28);
            this.lciAssigneddate.Text = "ASSIGNEDDATE";
            this.lciAssigneddate.TextSize = new System.Drawing.Size(90, 16);
            // 
            // lciIsactive
            // 
            this.lciIsactive.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciIsactive.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciIsactive.Control = this.ckbIsactive;
            this.lciIsactive.CustomizationFormText = "Isactive";
            this.lciIsactive.Location = new System.Drawing.Point(0, 112);
            this.lciIsactive.Name = "lciIsactive";
            this.lciIsactive.Size = new System.Drawing.Size(631, 26);
            this.lciIsactive.Text = "ISACTIVE";
            this.lciIsactive.TextSize = new System.Drawing.Size(90, 16);
            // 
            // lciRemarks
            // 
            this.lciRemarks.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciRemarks.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciRemarks.Control = this.txtRemarks;
            this.lciRemarks.CustomizationFormText = "Remarks";
            this.lciRemarks.Location = new System.Drawing.Point(0, 138);
            this.lciRemarks.Name = "lciRemarks";
            this.lciRemarks.Size = new System.Drawing.Size(631, 270);
            this.lciRemarks.Text = "REMARKS";
            this.lciRemarks.TextSize = new System.Drawing.Size(90, 16);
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
            // APPUSER_UI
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
            this.Name = "APPUSER_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "APPUSER";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAppid.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtUserid.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpAssigneddate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpAssigneddate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsactive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAppid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUserid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAssigneddate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsactive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }                
			 private DevExpress.XtraEditors.TextEdit txtId;
			 private DevExpress.XtraLayout.LayoutControlItem lciId;
			 private DevExpress.XtraEditors.TextEdit txtAppid;
			 private DevExpress.XtraLayout.LayoutControlItem lciAppid;
			 private DevExpress.XtraEditors.LookUpEdit ldtUserid;
			 private DevExpress.XtraLayout.LayoutControlItem lciUserid;
			 private DevExpress.XtraEditors.DateEdit dtpAssigneddate;
			 private DevExpress.XtraLayout.LayoutControlItem lciAssigneddate;
			 private DevExpress.XtraEditors.CheckEdit ckbIsactive;
			 private DevExpress.XtraLayout.LayoutControlItem lciIsactive;
			 private DevExpress.XtraEditors.TextEdit txtRemarks;
			 private DevExpress.XtraLayout.LayoutControlItem lciRemarks;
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
     
