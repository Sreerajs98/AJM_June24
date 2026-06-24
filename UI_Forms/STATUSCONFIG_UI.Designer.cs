/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class STATUSCONFIG_UI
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
            this.txtStatusCode = new DevExpress.XtraEditors.TextEdit();
            this.ckbUserSelectable = new DevExpress.XtraEditors.CheckEdit();
            this.ckbIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.ldtWorkflow = new DevExpress.XtraEditors.LookUpEdit();
            this.ldtEmailGroup = new DevExpress.XtraEditors.LookUpEdit();
            this.cmbSourceType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.cmbDepartment = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtStatusDesc = new DevExpress.XtraEditors.MemoEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciStatusDesc = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciDepartment = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciSourceType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciWorkflowId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEmailGroupId = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lciIsActive = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUserSelectable = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciStatusCode = new DevExpress.XtraLayout.LayoutControlItem();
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
            ((System.ComponentModel.ISupportInitialize)(this.txtStatusCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbUserSelectable.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtWorkflow.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtEmailGroup.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSourceType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDepartment.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStatusDesc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciStatusDesc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSourceType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciWorkflowId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmailGroupId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUserSelectable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciStatusCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.txtId);
            this.lytBasePanel.Controls.Add(this.txtStatusCode);
            this.lytBasePanel.Controls.Add(this.ckbUserSelectable);
            this.lytBasePanel.Controls.Add(this.ckbIsActive);
            this.lytBasePanel.Controls.Add(this.ldtWorkflow);
            this.lytBasePanel.Controls.Add(this.ldtEmailGroup);
            this.lytBasePanel.Controls.Add(this.cmbSourceType);
            this.lytBasePanel.Controls.Add(this.cmbDepartment);
            this.lytBasePanel.Controls.Add(this.txtStatusDesc);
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
            this.txtId.Location = new System.Drawing.Point(104, 16);
            this.txtId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtId.Name = "txtId";
            this.txtId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtId.Size = new System.Drawing.Size(537, 22);
            this.txtId.StyleController = this.lytBasePanel;
            this.txtId.TabIndex = 4;
            // 
            // txtStatusCode
            // 
            this.txtStatusCode.Location = new System.Drawing.Point(104, 44);
            this.txtStatusCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtStatusCode.Name = "txtStatusCode";
            this.txtStatusCode.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtStatusCode.Size = new System.Drawing.Size(537, 22);
            this.txtStatusCode.StyleController = this.lytBasePanel;
            this.txtStatusCode.TabIndex = 5;
            // 
            // ckbUserSelectable
            // 
            this.ckbUserSelectable.AutoSizeInLayoutControl = true;
            this.ckbUserSelectable.Location = new System.Drawing.Point(622, 399);
            this.ckbUserSelectable.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbUserSelectable.Name = "ckbUserSelectable";
            this.ckbUserSelectable.Properties.Caption = "";
            this.ckbUserSelectable.Size = new System.Drawing.Size(19, 19);
            this.ckbUserSelectable.StyleController = this.lytBasePanel;
            this.ckbUserSelectable.TabIndex = 11;
            // 
            // ckbIsActive
            // 
            this.ckbIsActive.AutoSizeInLayoutControl = true;
            this.ckbIsActive.Location = new System.Drawing.Point(104, 399);
            this.ckbIsActive.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsActive.Name = "ckbIsActive";
            this.ckbIsActive.Properties.Caption = "";
            this.ckbIsActive.Size = new System.Drawing.Size(19, 19);
            this.ckbIsActive.StyleController = this.lytBasePanel;
            this.ckbIsActive.TabIndex = 12;
            // 
            // ldtWorkflow
            // 
            this.ldtWorkflow.Location = new System.Drawing.Point(104, 100);
            this.ldtWorkflow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtWorkflow.Name = "ldtWorkflow";
            this.ldtWorkflow.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtWorkflow.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtWorkflow.Properties.NullText = "";
            this.ldtWorkflow.Size = new System.Drawing.Size(221, 22);
            this.ldtWorkflow.StyleController = this.lytBasePanel;
            this.ldtWorkflow.TabIndex = 9;
            // 
            // ldtEmailGroup
            // 
            this.ldtEmailGroup.Location = new System.Drawing.Point(419, 100);
            this.ldtEmailGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtEmailGroup.Name = "ldtEmailGroup";
            this.ldtEmailGroup.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ldtEmailGroup.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtEmailGroup.Properties.NullText = "";
            this.ldtEmailGroup.Size = new System.Drawing.Size(222, 22);
            this.ldtEmailGroup.StyleController = this.lytBasePanel;
            this.ldtEmailGroup.TabIndex = 10;
            // 
            // cmbSourceType
            // 
            this.cmbSourceType.Location = new System.Drawing.Point(104, 72);
            this.cmbSourceType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSourceType.Name = "cmbSourceType";
            this.cmbSourceType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.cmbSourceType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbSourceType.Size = new System.Drawing.Size(221, 22);
            this.cmbSourceType.StyleController = this.lytBasePanel;
            this.cmbSourceType.TabIndex = 8;
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.Location = new System.Drawing.Point(419, 72);
            this.cmbDepartment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.cmbDepartment.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbDepartment.Size = new System.Drawing.Size(222, 22);
            this.cmbDepartment.StyleController = this.lytBasePanel;
            this.cmbDepartment.TabIndex = 7;
            // 
            // txtStatusDesc
            // 
            this.txtStatusDesc.Location = new System.Drawing.Point(104, 128);
            this.txtStatusDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtStatusDesc.Name = "txtStatusDesc";
            this.txtStatusDesc.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtStatusDesc.Size = new System.Drawing.Size(537, 265);
            this.txtStatusDesc.StyleController = this.lytBasePanel;
            this.txtStatusDesc.TabIndex = 6;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciId,
            this.lciStatusDesc,
            this.lciDepartment,
            this.lciSourceType,
            this.lciWorkflowId,
            this.lciEmailGroupId,
            this.emptySpaceItem3,
            this.lciIsActive,
            this.lciUserSelectable,
            this.lciStatusCode});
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
            this.lciId.TextSize = new System.Drawing.Size(85, 16);
            this.lciId.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciStatusDesc
            // 
            this.lciStatusDesc.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciStatusDesc.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciStatusDesc.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lciStatusDesc.Control = this.txtStatusDesc;
            this.lciStatusDesc.CustomizationFormText = "StatusDesc";
            this.lciStatusDesc.Location = new System.Drawing.Point(0, 112);
            this.lciStatusDesc.Name = "lciStatusDesc";
            this.lciStatusDesc.Size = new System.Drawing.Size(631, 271);
            this.lciStatusDesc.Text = "StatusDesc";
            this.lciStatusDesc.TextSize = new System.Drawing.Size(85, 16);
            // 
            // lciDepartment
            // 
            this.lciDepartment.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciDepartment.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciDepartment.Control = this.cmbDepartment;
            this.lciDepartment.CustomizationFormText = "Department";
            this.lciDepartment.Location = new System.Drawing.Point(315, 56);
            this.lciDepartment.Name = "lciDepartment";
            this.lciDepartment.Size = new System.Drawing.Size(316, 28);
            this.lciDepartment.Text = "Department";
            this.lciDepartment.TextSize = new System.Drawing.Size(85, 16);
            // 
            // lciSourceType
            // 
            this.lciSourceType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciSourceType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciSourceType.Control = this.cmbSourceType;
            this.lciSourceType.CustomizationFormText = "SourceType";
            this.lciSourceType.Location = new System.Drawing.Point(0, 56);
            this.lciSourceType.Name = "lciSourceType";
            this.lciSourceType.Size = new System.Drawing.Size(315, 28);
            this.lciSourceType.Text = "SourceType";
            this.lciSourceType.TextSize = new System.Drawing.Size(85, 16);
            // 
            // lciWorkflowId
            // 
            this.lciWorkflowId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciWorkflowId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciWorkflowId.Control = this.ldtWorkflow;
            this.lciWorkflowId.CustomizationFormText = "WorkflowId";
            this.lciWorkflowId.Location = new System.Drawing.Point(0, 84);
            this.lciWorkflowId.Name = "lciWorkflowId";
            this.lciWorkflowId.Size = new System.Drawing.Size(315, 28);
            this.lciWorkflowId.Text = "WorkflowId";
            this.lciWorkflowId.TextSize = new System.Drawing.Size(85, 16);
            // 
            // lciEmailGroupId
            // 
            this.lciEmailGroupId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciEmailGroupId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciEmailGroupId.Control = this.ldtEmailGroup;
            this.lciEmailGroupId.CustomizationFormText = "EmailGroupId";
            this.lciEmailGroupId.Location = new System.Drawing.Point(315, 84);
            this.lciEmailGroupId.Name = "lciEmailGroupId";
            this.lciEmailGroupId.Size = new System.Drawing.Size(316, 28);
            this.lciEmailGroupId.Text = "EmailGroupId";
            this.lciEmailGroupId.TextSize = new System.Drawing.Size(85, 16);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(113, 383);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(405, 25);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lciIsActive
            // 
            this.lciIsActive.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciIsActive.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciIsActive.Control = this.ckbIsActive;
            this.lciIsActive.CustomizationFormText = "IsActive";
            this.lciIsActive.Location = new System.Drawing.Point(0, 383);
            this.lciIsActive.Name = "lciIsActive";
            this.lciIsActive.Size = new System.Drawing.Size(113, 25);
            this.lciIsActive.Text = "IsActive";
            this.lciIsActive.TextSize = new System.Drawing.Size(85, 16);
            this.lciIsActive.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lciUserSelectable
            // 
            this.lciUserSelectable.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciUserSelectable.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciUserSelectable.Control = this.ckbUserSelectable;
            this.lciUserSelectable.CustomizationFormText = "UserSelectable";
            this.lciUserSelectable.Location = new System.Drawing.Point(518, 383);
            this.lciUserSelectable.Name = "lciUserSelectable";
            this.lciUserSelectable.Size = new System.Drawing.Size(113, 25);
            this.lciUserSelectable.Text = "UserSelectable";
            this.lciUserSelectable.TextSize = new System.Drawing.Size(85, 16);
            // 
            // lciStatusCode
            // 
            this.lciStatusCode.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciStatusCode.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciStatusCode.Control = this.txtStatusCode;
            this.lciStatusCode.CustomizationFormText = "StatusCode";
            this.lciStatusCode.Location = new System.Drawing.Point(0, 28);
            this.lciStatusCode.Name = "lciStatusCode";
            this.lciStatusCode.Size = new System.Drawing.Size(631, 28);
            this.lciStatusCode.Text = "StatusCode";
            this.lciStatusCode.TextSize = new System.Drawing.Size(85, 16);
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
            // STATUSCONFIG_UI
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
            this.Name = "STATUSCONFIG_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "STATUSCONFIG";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStatusCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbUserSelectable.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtWorkflow.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtEmailGroup.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSourceType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDepartment.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStatusDesc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciStatusDesc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSourceType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciWorkflowId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmailGroupId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUserSelectable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciStatusCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }                
			 private DevExpress.XtraEditors.TextEdit txtId;
			 private DevExpress.XtraLayout.LayoutControlItem lciId;
			 private DevExpress.XtraEditors.TextEdit txtStatusCode;
             private DevExpress.XtraLayout.LayoutControlItem lciStatusCode;
             private DevExpress.XtraLayout.LayoutControlItem lciStatusDesc;
             private DevExpress.XtraLayout.LayoutControlItem lciDepartment;
             private DevExpress.XtraLayout.LayoutControlItem lciSourceType;
             private DevExpress.XtraLayout.LayoutControlItem lciWorkflowId;
			 private DevExpress.XtraLayout.LayoutControlItem lciEmailGroupId;
			 private DevExpress.XtraEditors.CheckEdit ckbUserSelectable;
			 private DevExpress.XtraLayout.LayoutControlItem lciUserSelectable;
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
        private DevExpress.XtraEditors.LookUpEdit ldtWorkflow;
        private DevExpress.XtraEditors.LookUpEdit ldtEmailGroup;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSourceType;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDepartment;
        private DevExpress.XtraEditors.MemoEdit txtStatusDesc;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
		
    }
}
     
