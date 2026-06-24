/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class BULKACTIVITYPLAN_UI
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BULKACTIVITYPLAN_UI));
            lytBasePanel = new DevExpress.XtraLayout.LayoutControl();
            xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            xtpTargetPhases = new DevExpress.XtraTab.XtraTabPage();
            gcTargetPhases = new DevExpress.XtraGrid.GridControl();
            scheduledPhaseDtoBindingSource = new BindingSource(components);
            gvTargetPhases = new DevExpress.XtraGrid.Views.Grid.GridView();
            colSourceType = new DevExpress.XtraGrid.Columns.GridColumn();
            colSourceCode = new DevExpress.XtraGrid.Columns.GridColumn();
            colActionDate = new DevExpress.XtraGrid.Columns.GridColumn();
            barManager1 = new DevExpress.XtraBars.BarManager(components);
            bar2 = new DevExpress.XtraBars.Bar();
            btnAdd = new DevExpress.XtraBars.BarButtonItem();
            btnUpdate = new DevExpress.XtraBars.BarButtonItem();
            btnDelete = new DevExpress.XtraBars.BarButtonItem();
            btnSearch = new DevExpress.XtraBars.BarButtonItem();
            btnCancel = new DevExpress.XtraBars.BarButtonItem();
            btnQuit = new DevExpress.XtraBars.BarButtonItem();
            bar3 = new DevExpress.XtraBars.Bar();
            bar1 = new DevExpress.XtraBars.Bar();
            btnIAddSrc = new DevExpress.XtraBars.BarButtonItem();
            standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            xtpRemarks = new DevExpress.XtraTab.XtraTabPage();
            txtRemarks = new DevExpress.XtraEditors.MemoEdit();
            txtId = new DevExpress.XtraEditors.TextEdit();
            txtSourceRev = new DevExpress.XtraEditors.TextEdit();
            txtBRFRevNo = new DevExpress.XtraEditors.TextEdit();
            dtpActionDate = new DevExpress.XtraEditors.DateEdit();
            txtCreatedBy = new DevExpress.XtraEditors.TextEdit();
            txtUpdatedBy = new DevExpress.XtraEditors.TextEdit();
            dtpCreatedDate = new DevExpress.XtraEditors.DateEdit();
            dtpUpdatedDate = new DevExpress.XtraEditors.DateEdit();
            ckbIsActive = new DevExpress.XtraEditors.CheckEdit();
            ldtActivity = new DevExpress.XtraEditors.LookUpEdit();
            ldtActivityAction = new DevExpress.XtraEditors.LookUpEdit();
            cmbInitiatingDept = new DevExpress.XtraEditors.ComboBoxEdit();
            cmbSourceType = new DevExpress.XtraEditors.ComboBoxEdit();
            lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            tabbedControlGroup1 = new DevExpress.XtraLayout.TabbedControlGroup();
            layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            lciId = new DevExpress.XtraLayout.LayoutControlItem();
            lciIsActive = new DevExpress.XtraLayout.LayoutControlItem();
            lciSourceType = new DevExpress.XtraLayout.LayoutControlItem();
            lciSourceRev = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            lciActivityActionId = new DevExpress.XtraLayout.LayoutControlItem();
            lciActivityId = new DevExpress.XtraLayout.LayoutControlItem();
            lciActionDate = new DevExpress.XtraLayout.LayoutControlItem();
            lciBRFRevNo = new DevExpress.XtraLayout.LayoutControlItem();
            lciInitiatingDept = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            lciCreatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            lciCreatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            lciUpdatedBy = new DevExpress.XtraLayout.LayoutControlItem();
            lciUpdatedDate = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)lytBasePanel).BeginInit();
            lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)xtraTabControl1).BeginInit();
            xtraTabControl1.SuspendLayout();
            xtpTargetPhases.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gcTargetPhases).BeginInit();
            ((System.ComponentModel.ISupportInitialize)scheduledPhaseDtoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvTargetPhases).BeginInit();
            ((System.ComponentModel.ISupportInitialize)barManager1).BeginInit();
            xtpRemarks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtRemarks.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtId.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSourceRev.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtBRFRevNo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpActionDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpActionDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtCreatedBy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtUpdatedBy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpCreatedDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpCreatedDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpUpdatedDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpUpdatedDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ckbIsActive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ldtActivity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ldtActivityAction.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbInitiatingDept.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbSourceType.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lytGpBasePanel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tabbedControlGroup1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciIsActive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciSourceType).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciSourceRev).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciActivityActionId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciActivityId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciActionDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciBRFRevNo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciInitiatingDept).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciCreatedBy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciCreatedDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciUpdatedBy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciUpdatedDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            SuspendLayout();
            // 
            // lytBasePanel
            // 
            lytBasePanel.Controls.Add(xtraTabControl1);
            lytBasePanel.Controls.Add(txtId);
            lytBasePanel.Controls.Add(txtSourceRev);
            lytBasePanel.Controls.Add(txtBRFRevNo);
            lytBasePanel.Controls.Add(dtpActionDate);
            lytBasePanel.Controls.Add(txtCreatedBy);
            lytBasePanel.Controls.Add(txtUpdatedBy);
            lytBasePanel.Controls.Add(dtpCreatedDate);
            lytBasePanel.Controls.Add(dtpUpdatedDate);
            lytBasePanel.Controls.Add(ckbIsActive);
            lytBasePanel.Controls.Add(ldtActivity);
            lytBasePanel.Controls.Add(ldtActivityAction);
            lytBasePanel.Controls.Add(cmbInitiatingDept);
            lytBasePanel.Controls.Add(cmbSourceType);
            lytBasePanel.Dock = DockStyle.Fill;
            lytBasePanel.Location = new Point(0, 26);
            lytBasePanel.Name = "lytBasePanel";
            lytBasePanel.Root = lytGpBasePanel;
            lytBasePanel.Size = new Size(719, 392);
            lytBasePanel.TabIndex = 0;
            lytBasePanel.Text = "layoutControl1";
            // 
            // xtraTabControl1
            // 
            xtraTabControl1.Appearance.BackColor = Color.Transparent;
            xtraTabControl1.Appearance.Options.UseBackColor = true;
            xtraTabControl1.Location = new Point(24, 118);
            xtraTabControl1.Margin = new Padding(3, 2, 3, 2);
            xtraTabControl1.Name = "xtraTabControl1";
            xtraTabControl1.PaintStyleName = "PropertyView";
            xtraTabControl1.SelectedTabPage = xtpTargetPhases;
            xtraTabControl1.Size = new Size(671, 226);
            xtraTabControl1.TabIndex = 19;
            xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] { xtpTargetPhases, xtpRemarks });
            // 
            // xtpTargetPhases
            // 
            xtpTargetPhases.Controls.Add(gcTargetPhases);
            xtpTargetPhases.Controls.Add(standaloneBarDockControl1);
            xtpTargetPhases.Margin = new Padding(3, 2, 3, 2);
            xtpTargetPhases.Name = "xtpTargetPhases";
            xtpTargetPhases.Size = new Size(669, 205);
            xtpTargetPhases.Text = "Target Phases";
            // 
            // gcTargetPhases
            // 
            gcTargetPhases.DataSource = scheduledPhaseDtoBindingSource;
            gcTargetPhases.Dock = DockStyle.Fill;
            gcTargetPhases.EmbeddedNavigator.Margin = new Padding(3, 2, 3, 2);
            gcTargetPhases.Location = new Point(0, 29);
            gcTargetPhases.MainView = gvTargetPhases;
            gcTargetPhases.Margin = new Padding(3, 2, 3, 2);
            gcTargetPhases.MenuManager = barManager1;
            gcTargetPhases.Name = "gcTargetPhases";
            gcTargetPhases.Size = new Size(669, 176);
            gcTargetPhases.TabIndex = 0;
            gcTargetPhases.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvTargetPhases });
            // 
            // scheduledPhaseDtoBindingSource
            // 
            scheduledPhaseDtoBindingSource.DataSource = typeof(Extended.DTOs.ActivityPlannerSource_Dto);
            // 
            // gvTargetPhases
            // 
            gvTargetPhases.ColumnPanelRowHeight = 24;
            gvTargetPhases.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colSourceType, colSourceCode, colActionDate });
            gvTargetPhases.DetailHeight = 284;
            gvTargetPhases.GridControl = gcTargetPhases;
            gvTargetPhases.GroupRowHeight = 24;
            gvTargetPhases.Name = "gvTargetPhases";
            gvTargetPhases.OptionsBehavior.ReadOnly = true;
            gvTargetPhases.OptionsEditForm.PopupEditFormWidth = 686;
            gvTargetPhases.OptionsView.ShowGroupPanel = false;
            gvTargetPhases.RowHeight = 24;
            gvTargetPhases.PopupMenuShowing += gvTargetPhases_PopupMenuShowing;
            // 
            // colSourceType
            // 
            colSourceType.FieldName = "SourceType";
            colSourceType.MinWidth = 17;
            colSourceType.Name = "colSourceType";
            colSourceType.Width = 136;
            // 
            // colSourceCode
            // 
            colSourceCode.FieldName = "SourceCode";
            colSourceCode.MinWidth = 17;
            colSourceCode.Name = "colSourceCode";
            colSourceCode.OptionsColumn.AllowEdit = false;
            colSourceCode.OptionsColumn.ReadOnly = true;
            colSourceCode.Visible = true;
            colSourceCode.VisibleIndex = 0;
            colSourceCode.Width = 254;
            // 
            // colActionDate
            // 
            colActionDate.FieldName = "ActionDate";
            colActionDate.MinWidth = 17;
            colActionDate.Name = "colActionDate";
            colActionDate.Visible = true;
            colActionDate.VisibleIndex = 1;
            colActionDate.Width = 257;
            // 
            // barManager1
            // 
            barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] { bar2, bar3, bar1 });
            barManager1.DockControls.Add(barDockControlTop);
            barManager1.DockControls.Add(barDockControlBottom);
            barManager1.DockControls.Add(barDockControlLeft);
            barManager1.DockControls.Add(barDockControlRight);
            barManager1.DockControls.Add(standaloneBarDockControl1);
            barManager1.Form = this;
            barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { btnAdd, btnUpdate, btnSearch, btnCancel, btnDelete, btnQuit, btnIAddSrc, barButtonItem1 });
            barManager1.MainMenu = bar2;
            barManager1.MaxItemId = 19;
            barManager1.StatusBar = bar3;
            // 
            // bar2
            // 
            bar2.BarName = "Main menu";
            bar2.DockCol = 0;
            bar2.DockRow = 0;
            bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            bar2.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(btnAdd), new DevExpress.XtraBars.LinkPersistInfo(btnUpdate), new DevExpress.XtraBars.LinkPersistInfo(btnDelete), new DevExpress.XtraBars.LinkPersistInfo(btnSearch), new DevExpress.XtraBars.LinkPersistInfo(btnCancel), new DevExpress.XtraBars.LinkPersistInfo(btnQuit) });
            bar2.OptionsBar.MultiLine = true;
            bar2.OptionsBar.UseWholeRow = true;
            bar2.Text = "Main menu";
            // 
            // btnAdd
            // 
            btnAdd.Caption = "Add New";
            btnAdd.Id = 0;
            btnAdd.ImageOptions.Image = Properties.Resources.New_16;
            btnAdd.Name = "btnAdd";
            btnAdd.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            btnAdd.ItemClick += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Caption = "Update";
            btnUpdate.Id = 1;
            btnUpdate.ImageOptions.Image = Properties.Resources.Update_16;
            btnUpdate.Name = "btnUpdate";
            btnUpdate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            btnUpdate.ItemClick += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Caption = "Delete";
            btnDelete.Id = 4;
            btnDelete.ImageOptions.Image = Properties.Resources.Trash_16;
            btnDelete.Name = "btnDelete";
            btnDelete.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            btnDelete.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            btnDelete.ItemClick += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Caption = "Search";
            btnSearch.Id = 2;
            btnSearch.ImageOptions.Image = Properties.Resources.Search_16;
            btnSearch.Name = "btnSearch";
            btnSearch.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            btnSearch.ItemClick += btnSearch_Click;
            // 
            // btnCancel
            // 
            btnCancel.Caption = "Cancel";
            btnCancel.Id = 3;
            btnCancel.ImageOptions.Image = Properties.Resources.Cancel_16;
            btnCancel.Name = "btnCancel";
            btnCancel.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            btnCancel.ItemClick += btnCancel_Click;
            // 
            // btnQuit
            // 
            btnQuit.Caption = "Quit";
            btnQuit.Id = 5;
            btnQuit.ImageOptions.Image = Properties.Resources.Quit_16;
            btnQuit.Name = "btnQuit";
            btnQuit.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            btnQuit.ItemClick += btnQuit_Click;
            // 
            // bar3
            // 
            bar3.BarName = "Status bar";
            bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            bar3.DockCol = 0;
            bar3.DockRow = 0;
            bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            bar3.OptionsBar.AllowQuickCustomization = false;
            bar3.OptionsBar.DrawDragBorder = false;
            bar3.OptionsBar.UseWholeRow = true;
            bar3.Text = "Status bar";
            // 
            // bar1
            // 
            bar1.BarName = "Custom 4";
            bar1.DockCol = 0;
            bar1.DockRow = 0;
            bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Standalone;
            bar1.FloatLocation = new Point(488, 459);
            bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, btnIAddSrc, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph) });
            bar1.OptionsBar.UseWholeRow = true;
            bar1.StandaloneBarDockControl = standaloneBarDockControl1;
            bar1.Text = "Custom 4";
            // 
            // btnIAddSrc
            // 
            btnIAddSrc.Caption = "Add";
            btnIAddSrc.Id = 17;
            btnIAddSrc.ImageOptions.Image = (Image)resources.GetObject("btnIAddSrc.ImageOptions.Image");
            btnIAddSrc.ImageOptions.LargeImage = (Image)resources.GetObject("btnIAddSrc.ImageOptions.LargeImage");
            btnIAddSrc.Name = "btnIAddSrc";
            btnIAddSrc.ItemClick += btnIAddSrc_ItemClick;
            // 
            // standaloneBarDockControl1
            // 
            standaloneBarDockControl1.AutoSize = true;
            standaloneBarDockControl1.CausesValidation = false;
            standaloneBarDockControl1.Dock = DockStyle.Top;
            standaloneBarDockControl1.Location = new Point(0, 0);
            standaloneBarDockControl1.Manager = barManager1;
            standaloneBarDockControl1.Margin = new Padding(3, 2, 3, 2);
            standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            standaloneBarDockControl1.Size = new Size(669, 29);
            standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // barDockControlTop
            // 
            barDockControlTop.CausesValidation = false;
            barDockControlTop.Dock = DockStyle.Top;
            barDockControlTop.Location = new Point(0, 0);
            barDockControlTop.Manager = barManager1;
            barDockControlTop.Margin = new Padding(3, 2, 3, 2);
            barDockControlTop.Size = new Size(719, 26);
            // 
            // barDockControlBottom
            // 
            barDockControlBottom.CausesValidation = false;
            barDockControlBottom.Dock = DockStyle.Bottom;
            barDockControlBottom.Location = new Point(0, 418);
            barDockControlBottom.Manager = barManager1;
            barDockControlBottom.Margin = new Padding(3, 2, 3, 2);
            barDockControlBottom.Size = new Size(719, 21);
            // 
            // barDockControlLeft
            // 
            barDockControlLeft.CausesValidation = false;
            barDockControlLeft.Dock = DockStyle.Left;
            barDockControlLeft.Location = new Point(0, 26);
            barDockControlLeft.Manager = barManager1;
            barDockControlLeft.Margin = new Padding(3, 2, 3, 2);
            barDockControlLeft.Size = new Size(0, 392);
            // 
            // barDockControlRight
            // 
            barDockControlRight.CausesValidation = false;
            barDockControlRight.Dock = DockStyle.Right;
            barDockControlRight.Location = new Point(719, 26);
            barDockControlRight.Manager = barManager1;
            barDockControlRight.Margin = new Padding(3, 2, 3, 2);
            barDockControlRight.Size = new Size(0, 392);
            // 
            // barButtonItem1
            // 
            barButtonItem1.Caption = "Email Preview";
            barButtonItem1.Id = 18;
            barButtonItem1.Name = "barButtonItem1";
            barButtonItem1.ItemClick += barButtonItem1_ItemClick;
            // 
            // xtpRemarks
            // 
            xtpRemarks.Controls.Add(txtRemarks);
            xtpRemarks.Margin = new Padding(3, 2, 3, 2);
            xtpRemarks.Name = "xtpRemarks";
            xtpRemarks.Size = new Size(669, 205);
            xtpRemarks.Text = "Remarks";
            // 
            // txtRemarks
            // 
            txtRemarks.Dock = DockStyle.Fill;
            txtRemarks.Location = new Point(0, 0);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            txtRemarks.Size = new Size(669, 205);
            txtRemarks.TabIndex = 13;
            // 
            // txtId
            // 
            txtId.Location = new Point(94, 46);
            txtId.Name = "txtId";
            txtId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            txtId.Size = new Size(55, 20);
            txtId.StyleController = lytBasePanel;
            txtId.TabIndex = 4;
            // 
            // txtSourceRev
            // 
            txtSourceRev.Location = new Point(94, 348);
            txtSourceRev.Name = "txtSourceRev";
            txtSourceRev.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            txtSourceRev.Size = new Size(262, 20);
            txtSourceRev.StyleController = lytBasePanel;
            txtSourceRev.TabIndex = 7;
            // 
            // txtBRFRevNo
            // 
            txtBRFRevNo.Location = new Point(432, 70);
            txtBRFRevNo.Name = "txtBRFRevNo";
            txtBRFRevNo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            txtBRFRevNo.Size = new Size(50, 20);
            txtBRFRevNo.StyleController = lytBasePanel;
            txtBRFRevNo.TabIndex = 8;
            // 
            // dtpActionDate
            // 
            dtpActionDate.EditValue = new DateTime(2023, 3, 4, 0, 0, 0, 0);
            dtpActionDate.Location = new Point(432, 94);
            dtpActionDate.Name = "dtpActionDate";
            dtpActionDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            dtpActionDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtpActionDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton() });
            dtpActionDate.Size = new Size(263, 20);
            dtpActionDate.StyleController = lytBasePanel;
            dtpActionDate.TabIndex = 11;
            // 
            // txtCreatedBy
            // 
            txtCreatedBy.Location = new Point(94, 46);
            txtCreatedBy.Name = "txtCreatedBy";
            txtCreatedBy.Size = new Size(262, 20);
            txtCreatedBy.StyleController = lytBasePanel;
            txtCreatedBy.TabIndex = 14;
            // 
            // txtUpdatedBy
            // 
            txtUpdatedBy.Location = new Point(94, 70);
            txtUpdatedBy.Name = "txtUpdatedBy";
            txtUpdatedBy.Size = new Size(262, 20);
            txtUpdatedBy.StyleController = lytBasePanel;
            txtUpdatedBy.TabIndex = 15;
            // 
            // dtpCreatedDate
            // 
            dtpCreatedDate.EditValue = new DateTime(2023, 3, 4, 0, 0, 0, 0);
            dtpCreatedDate.Location = new Point(430, 46);
            dtpCreatedDate.Name = "dtpCreatedDate";
            dtpCreatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtpCreatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton() });
            dtpCreatedDate.Size = new Size(265, 20);
            dtpCreatedDate.StyleController = lytBasePanel;
            dtpCreatedDate.TabIndex = 16;
            // 
            // dtpUpdatedDate
            // 
            dtpUpdatedDate.EditValue = new DateTime(2023, 3, 4, 0, 0, 0, 0);
            dtpUpdatedDate.Location = new Point(430, 70);
            dtpUpdatedDate.Name = "dtpUpdatedDate";
            dtpUpdatedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtpUpdatedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton() });
            dtpUpdatedDate.Size = new Size(265, 20);
            dtpUpdatedDate.StyleController = lytBasePanel;
            dtpUpdatedDate.TabIndex = 17;
            // 
            // ckbIsActive
            // 
            ckbIsActive.AutoSizeInLayoutControl = true;
            ckbIsActive.Location = new Point(676, 46);
            ckbIsActive.Name = "ckbIsActive";
            ckbIsActive.Properties.Caption = "";
            ckbIsActive.Size = new Size(19, 19);
            ckbIsActive.StyleController = lytBasePanel;
            ckbIsActive.TabIndex = 18;
            // 
            // ldtActivity
            // 
            ldtActivity.Location = new Point(94, 70);
            ldtActivity.Name = "ldtActivity";
            ldtActivity.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            ldtActivity.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            ldtActivity.Properties.NullText = "";
            ldtActivity.Size = new Size(264, 20);
            ldtActivity.StyleController = lytBasePanel;
            ldtActivity.TabIndex = 9;
            ldtActivity.EditValueChanged += ldtActivity_EditValueChanged;
            // 
            // ldtActivityAction
            // 
            ldtActivityAction.Location = new Point(94, 94);
            ldtActivityAction.Name = "ldtActivityAction";
            ldtActivityAction.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            ldtActivityAction.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            ldtActivityAction.Properties.NullText = "";
            ldtActivityAction.Size = new Size(264, 20);
            ldtActivityAction.StyleController = lytBasePanel;
            ldtActivityAction.TabIndex = 10;
            ldtActivityAction.EditValueChanged += ldtActivityAction_EditValueChanged;
            // 
            // cmbInitiatingDept
            // 
            cmbInitiatingDept.Location = new Point(556, 70);
            cmbInitiatingDept.Name = "cmbInitiatingDept";
            cmbInitiatingDept.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            cmbInitiatingDept.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbInitiatingDept.Size = new Size(139, 20);
            cmbInitiatingDept.StyleController = lytBasePanel;
            cmbInitiatingDept.TabIndex = 12;
            // 
            // cmbSourceType
            // 
            cmbSourceType.Location = new Point(430, 348);
            cmbSourceType.Name = "cmbSourceType";
            cmbSourceType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            cmbSourceType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbSourceType.Properties.PopupSizeable = true;
            cmbSourceType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbSourceType.Size = new Size(265, 20);
            cmbSourceType.StyleController = lytBasePanel;
            cmbSourceType.TabIndex = 5;
            // 
            // lytGpBasePanel
            // 
            lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            lytGpBasePanel.GroupBordersVisible = false;
            lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { tabbedControlGroup1 });
            lytGpBasePanel.Name = "lytGpBasePanel";
            lytGpBasePanel.Size = new Size(719, 392);
            lytGpBasePanel.TextVisible = false;
            // 
            // tabbedControlGroup1
            // 
            tabbedControlGroup1.Location = new Point(0, 0);
            tabbedControlGroup1.Name = "tabbedControlGroup1";
            tabbedControlGroup1.SelectedTabPage = layoutControlGroup1;
            tabbedControlGroup1.Size = new Size(699, 372);
            tabbedControlGroup1.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlGroup1, layoutControlGroup2 });
            // 
            // layoutControlGroup1
            // 
            layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciId, lciIsActive, lciSourceType, lciSourceRev, layoutControlItem1, emptySpaceItem4, lciActivityActionId, lciActivityId, lciActionDate, lciBRFRevNo, lciInitiatingDept });
            layoutControlGroup1.Location = new Point(0, 0);
            layoutControlGroup1.Name = "layoutControlGroup1";
            layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            layoutControlGroup1.Size = new Size(675, 326);
            layoutControlGroup1.Text = "Activity Plan Info";
            // 
            // lciId
            // 
            lciId.AppearanceItemCaption.Options.UseTextOptions = true;
            lciId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciId.Control = txtId;
            lciId.CustomizationFormText = "Id";
            lciId.Location = new Point(0, 0);
            lciId.Name = "lciId";
            lciId.Size = new Size(129, 24);
            lciId.Text = "Id";
            lciId.TextSize = new Size(66, 13);
            lciId.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciIsActive
            // 
            lciIsActive.AppearanceItemCaption.Options.UseTextOptions = true;
            lciIsActive.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciIsActive.Control = ckbIsActive;
            lciIsActive.CustomizationFormText = "IsActive";
            lciIsActive.Location = new Point(608, 0);
            lciIsActive.Name = "lciIsActive";
            lciIsActive.Size = new Size(67, 24);
            lciIsActive.Text = "IsActive";
            lciIsActive.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            lciIsActive.TextSize = new Size(39, 13);
            lciIsActive.TextToControlDistance = 5;
            lciIsActive.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciSourceType
            // 
            lciSourceType.AppearanceItemCaption.Options.UseTextOptions = true;
            lciSourceType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciSourceType.Control = cmbSourceType;
            lciSourceType.CustomizationFormText = "SourceType";
            lciSourceType.Location = new Point(336, 302);
            lciSourceType.Name = "lciSourceType";
            lciSourceType.Size = new Size(339, 24);
            lciSourceType.Text = "SourceType";
            lciSourceType.TextSize = new Size(66, 13);
            // 
            // lciSourceRev
            // 
            lciSourceRev.AppearanceItemCaption.Options.UseTextOptions = true;
            lciSourceRev.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciSourceRev.Control = txtSourceRev;
            lciSourceRev.CustomizationFormText = "SourceRev";
            lciSourceRev.Location = new Point(0, 302);
            lciSourceRev.Name = "lciSourceRev";
            lciSourceRev.Size = new Size(336, 24);
            lciSourceRev.Text = "SourceRev";
            lciSourceRev.TextSize = new Size(66, 13);
            lciSourceRev.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = xtraTabControl1;
            layoutControlItem1.Location = new Point(0, 72);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(675, 230);
            layoutControlItem1.TextVisible = false;
            // 
            // emptySpaceItem4
            // 
            emptySpaceItem4.Location = new Point(129, 0);
            emptySpaceItem4.Name = "emptySpaceItem4";
            emptySpaceItem4.Size = new Size(479, 24);
            emptySpaceItem4.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciActivityActionId
            // 
            lciActivityActionId.AppearanceItemCaption.Options.UseTextOptions = true;
            lciActivityActionId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciActivityActionId.Control = ldtActivityAction;
            lciActivityActionId.CustomizationFormText = "ActivityActionId";
            lciActivityActionId.Location = new Point(0, 48);
            lciActivityActionId.Name = "lciActivityActionId";
            lciActivityActionId.Size = new Size(338, 24);
            lciActivityActionId.Text = "ActivityAction";
            lciActivityActionId.TextSize = new Size(66, 13);
            // 
            // lciActivityId
            // 
            lciActivityId.AppearanceItemCaption.Options.UseTextOptions = true;
            lciActivityId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciActivityId.Control = ldtActivity;
            lciActivityId.CustomizationFormText = "ActivityId";
            lciActivityId.Location = new Point(0, 24);
            lciActivityId.Name = "lciActivityId";
            lciActivityId.Size = new Size(338, 24);
            lciActivityId.Text = "Activity";
            lciActivityId.TextSize = new Size(66, 13);
            // 
            // lciActionDate
            // 
            lciActionDate.AppearanceItemCaption.Options.UseTextOptions = true;
            lciActionDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciActionDate.Control = dtpActionDate;
            lciActionDate.CustomizationFormText = "ActionDate";
            lciActionDate.Location = new Point(338, 48);
            lciActionDate.Name = "lciActionDate";
            lciActionDate.Size = new Size(337, 24);
            lciActionDate.Text = "ActionDate";
            lciActionDate.TextSize = new Size(66, 13);
            // 
            // lciBRFRevNo
            // 
            lciBRFRevNo.AppearanceItemCaption.Options.UseTextOptions = true;
            lciBRFRevNo.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciBRFRevNo.Control = txtBRFRevNo;
            lciBRFRevNo.CustomizationFormText = "BRFRevNo";
            lciBRFRevNo.Location = new Point(338, 24);
            lciBRFRevNo.Name = "lciBRFRevNo";
            lciBRFRevNo.Size = new Size(124, 24);
            lciBRFRevNo.Text = "BRF_RevNo";
            lciBRFRevNo.TextSize = new Size(66, 13);
            // 
            // lciInitiatingDept
            // 
            lciInitiatingDept.AppearanceItemCaption.Options.UseTextOptions = true;
            lciInitiatingDept.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciInitiatingDept.Control = cmbInitiatingDept;
            lciInitiatingDept.CustomizationFormText = "InitiatingDept";
            lciInitiatingDept.Location = new Point(462, 24);
            lciInitiatingDept.Name = "lciInitiatingDept";
            lciInitiatingDept.Size = new Size(213, 24);
            lciInitiatingDept.Text = "InitiatingDept";
            lciInitiatingDept.TextSize = new Size(66, 13);
            // 
            // layoutControlGroup2
            // 
            layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciCreatedBy, lciCreatedDate, lciUpdatedBy, lciUpdatedDate, emptySpaceItem3 });
            layoutControlGroup2.Location = new Point(0, 0);
            layoutControlGroup2.Name = "layoutControlGroup2";
            layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            layoutControlGroup2.Size = new Size(675, 326);
            layoutControlGroup2.Text = "Audit Trail";
            layoutControlGroup2.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciCreatedBy
            // 
            lciCreatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            lciCreatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciCreatedBy.Control = txtCreatedBy;
            lciCreatedBy.CustomizationFormText = "CreatedBy";
            lciCreatedBy.Location = new Point(0, 0);
            lciCreatedBy.Name = "lciCreatedBy";
            lciCreatedBy.Size = new Size(336, 24);
            lciCreatedBy.Text = "CreatedBy";
            lciCreatedBy.TextSize = new Size(66, 13);
            // 
            // lciCreatedDate
            // 
            lciCreatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            lciCreatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciCreatedDate.Control = dtpCreatedDate;
            lciCreatedDate.CustomizationFormText = "CreatedDate";
            lciCreatedDate.Location = new Point(336, 0);
            lciCreatedDate.Name = "lciCreatedDate";
            lciCreatedDate.Size = new Size(339, 24);
            lciCreatedDate.Text = "CreatedDate";
            lciCreatedDate.TextSize = new Size(66, 13);
            // 
            // lciUpdatedBy
            // 
            lciUpdatedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            lciUpdatedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciUpdatedBy.Control = txtUpdatedBy;
            lciUpdatedBy.CustomizationFormText = "UpdatedBy";
            lciUpdatedBy.Location = new Point(0, 24);
            lciUpdatedBy.Name = "lciUpdatedBy";
            lciUpdatedBy.Size = new Size(336, 24);
            lciUpdatedBy.Text = "UpdatedBy";
            lciUpdatedBy.TextSize = new Size(66, 13);
            // 
            // lciUpdatedDate
            // 
            lciUpdatedDate.AppearanceItemCaption.Options.UseTextOptions = true;
            lciUpdatedDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lciUpdatedDate.Control = dtpUpdatedDate;
            lciUpdatedDate.CustomizationFormText = "UpdatedDate";
            lciUpdatedDate.Location = new Point(336, 24);
            lciUpdatedDate.Name = "lciUpdatedDate";
            lciUpdatedDate.Size = new Size(339, 24);
            lciUpdatedDate.Text = "UpdatedDate";
            lciUpdatedDate.TextSize = new Size(66, 13);
            // 
            // emptySpaceItem3
            // 
            emptySpaceItem3.Location = new Point(0, 48);
            emptySpaceItem3.Name = "emptySpaceItem3";
            emptySpaceItem3.Size = new Size(675, 278);
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            emptySpaceItem1.Location = new Point(272, 322);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(140, 24);
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
            emptySpaceItem2.Location = new Point(0, 417);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(543, 24);
            // 
            // BULKACTIVITYPLAN_UI
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(719, 439);
            Controls.Add(lytBasePanel);
            Controls.Add(barDockControlLeft);
            Controls.Add(barDockControlRight);
            Controls.Add(barDockControlBottom);
            Controls.Add(barDockControlTop);
            Name = "BULKACTIVITYPLAN_UI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BULKACTIVITYPLAN_PH_UI";
            ((System.ComponentModel.ISupportInitialize)lytBasePanel).EndInit();
            lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)xtraTabControl1).EndInit();
            xtraTabControl1.ResumeLayout(false);
            xtpTargetPhases.ResumeLayout(false);
            xtpTargetPhases.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gcTargetPhases).EndInit();
            ((System.ComponentModel.ISupportInitialize)scheduledPhaseDtoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvTargetPhases).EndInit();
            ((System.ComponentModel.ISupportInitialize)barManager1).EndInit();
            xtpRemarks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtRemarks.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtId.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSourceRev.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtBRFRevNo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpActionDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpActionDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtCreatedBy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtUpdatedBy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpCreatedDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpCreatedDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpUpdatedDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpUpdatedDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ckbIsActive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ldtActivity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ldtActivityAction.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbInitiatingDept.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbSourceType.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lytGpBasePanel).EndInit();
            ((System.ComponentModel.ISupportInitialize)tabbedControlGroup1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciId).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciIsActive).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciSourceType).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciSourceRev).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciActivityActionId).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciActivityId).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciActionDate).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciBRFRevNo).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciInitiatingDept).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup2).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciCreatedBy).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciCreatedDate).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciUpdatedBy).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciUpdatedDate).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }
        private DevExpress.XtraEditors.TextEdit txtId;
        private DevExpress.XtraEditors.TextEdit txtSourceRev;
        private DevExpress.XtraEditors.TextEdit txtBRFRevNo;
        private DevExpress.XtraEditors.DateEdit dtpActionDate;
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
        private DevExpress.XtraEditors.LookUpEdit ldtActivity;
        private DevExpress.XtraEditors.LookUpEdit ldtActivityAction;
        private DevExpress.XtraEditors.ComboBoxEdit cmbInitiatingDept;
        private DevExpress.XtraEditors.MemoEdit txtRemarks;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSourceType;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem lciId;
        private DevExpress.XtraLayout.LayoutControlItem lciSourceType;
        private DevExpress.XtraLayout.LayoutControlItem lciSourceRev;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtpRemarks;
        private DevExpress.XtraTab.XtraTabPage xtpTargetPhases;
        private DevExpress.XtraGrid.GridControl gcTargetPhases;
        private DevExpress.XtraGrid.Views.Grid.GridView gvTargetPhases;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraBars.BarButtonItem btnIAddSrc;
        private System.Windows.Forms.BindingSource scheduledPhaseDtoBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colSourceType;
        private DevExpress.XtraGrid.Columns.GridColumn colSourceCode;
        private DevExpress.XtraGrid.Columns.GridColumn colActionDate;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraLayout.LayoutControlItem lciActivityActionId;
        private DevExpress.XtraLayout.LayoutControlItem lciActivityId;
        private DevExpress.XtraLayout.LayoutControlItem lciActionDate;
        private DevExpress.XtraLayout.LayoutControlItem lciBRFRevNo;
        private DevExpress.XtraLayout.LayoutControlItem lciInitiatingDept;
		
    }
}
     
