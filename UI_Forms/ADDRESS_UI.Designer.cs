/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class ADDRESS_UI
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
            this.txtOfficeTitle = new DevExpress.XtraEditors.TextEdit();
            this.txtFlatNumber = new DevExpress.XtraEditors.TextEdit();
            this.txtEmirate = new DevExpress.XtraEditors.TextEdit();
            this.txtState = new DevExpress.XtraEditors.TextEdit();
            this.txtCountry = new DevExpress.XtraEditors.TextEdit();
            this.txtContactNo = new DevExpress.XtraEditors.TextEdit();
            this.txtContactPerson = new DevExpress.XtraEditors.TextEdit();
            this.ldtPartyId = new DevExpress.XtraEditors.LookUpEdit();
            this.txtStreet = new DevExpress.XtraEditors.MemoEdit();
            this.cmbAddressType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciOfficeTitle = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciStreet = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCountry = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciContactPerson = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciAddressType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciContactNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciFlatNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciPartyId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEmirate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciState = new DevExpress.XtraLayout.LayoutControlItem();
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
            ((System.ComponentModel.ISupportInitialize)(this.txtOfficeTitle.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFlatNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmirate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtState.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCountry.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContactNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContactPerson.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtPartyId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStreet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAddressType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOfficeTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciStreet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCountry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContactPerson)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAddressType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContactNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFlatNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPartyId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmirate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciState)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.txtOfficeTitle);
            this.lytBasePanel.Controls.Add(this.txtFlatNumber);
            this.lytBasePanel.Controls.Add(this.txtEmirate);
            this.lytBasePanel.Controls.Add(this.txtState);
            this.lytBasePanel.Controls.Add(this.txtCountry);
            this.lytBasePanel.Controls.Add(this.txtContactNo);
            this.lytBasePanel.Controls.Add(this.txtContactPerson);
            this.lytBasePanel.Controls.Add(this.ldtPartyId);
            this.lytBasePanel.Controls.Add(this.txtStreet);
            this.lytBasePanel.Controls.Add(this.cmbAddressType);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(653, 315);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // txtOfficeTitle
            // 
            this.txtOfficeTitle.Location = new System.Drawing.Point(94, 37);
            this.txtOfficeTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtOfficeTitle.Name = "txtOfficeTitle";
            this.txtOfficeTitle.Size = new System.Drawing.Size(229, 22);
            this.txtOfficeTitle.StyleController = this.lytBasePanel;
            this.txtOfficeTitle.TabIndex = 5;
            // 
            // txtFlatNumber
            // 
            this.txtFlatNumber.Location = new System.Drawing.Point(414, 37);
            this.txtFlatNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFlatNumber.Name = "txtFlatNumber";
            this.txtFlatNumber.Size = new System.Drawing.Size(230, 22);
            this.txtFlatNumber.StyleController = this.lytBasePanel;
            this.txtFlatNumber.TabIndex = 6;
            // 
            // txtEmirate
            // 
            this.txtEmirate.Location = new System.Drawing.Point(94, 256);
            this.txtEmirate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEmirate.Name = "txtEmirate";
            this.txtEmirate.Size = new System.Drawing.Size(68, 22);
            this.txtEmirate.StyleController = this.lytBasePanel;
            this.txtEmirate.TabIndex = 8;
            // 
            // txtState
            // 
            this.txtState.Location = new System.Drawing.Point(253, 256);
            this.txtState.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(70, 22);
            this.txtState.StyleController = this.lytBasePanel;
            this.txtState.TabIndex = 9;
            // 
            // txtCountry
            // 
            this.txtCountry.Location = new System.Drawing.Point(414, 256);
            this.txtCountry.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new System.Drawing.Size(230, 22);
            this.txtCountry.StyleController = this.lytBasePanel;
            this.txtCountry.TabIndex = 10;
            // 
            // txtContactNo
            // 
            this.txtContactNo.Location = new System.Drawing.Point(414, 284);
            this.txtContactNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtContactNo.Name = "txtContactNo";
            this.txtContactNo.Size = new System.Drawing.Size(230, 22);
            this.txtContactNo.StyleController = this.lytBasePanel;
            this.txtContactNo.TabIndex = 11;
            // 
            // txtContactPerson
            // 
            this.txtContactPerson.Location = new System.Drawing.Point(94, 284);
            this.txtContactPerson.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Size = new System.Drawing.Size(229, 22);
            this.txtContactPerson.StyleController = this.lytBasePanel;
            this.txtContactPerson.TabIndex = 12;
            // 
            // ldtPartyId
            // 
            this.ldtPartyId.Location = new System.Drawing.Point(414, 9);
            this.ldtPartyId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ldtPartyId.Name = "ldtPartyId";
            this.ldtPartyId.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ldtPartyId.Properties.NullText = "";
            this.ldtPartyId.Size = new System.Drawing.Size(230, 22);
            this.ldtPartyId.StyleController = this.lytBasePanel;
            this.ldtPartyId.TabIndex = 14;
            // 
            // txtStreet
            // 
            this.txtStreet.Location = new System.Drawing.Point(94, 65);
            this.txtStreet.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new System.Drawing.Size(550, 185);
            this.txtStreet.StyleController = this.lytBasePanel;
            this.txtStreet.TabIndex = 7;
            // 
            // cmbAddressType
            // 
            this.cmbAddressType.Location = new System.Drawing.Point(94, 9);
            this.cmbAddressType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbAddressType.Name = "cmbAddressType";
            this.cmbAddressType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbAddressType.Properties.Items.AddRange(new object[] {
            "Mailing Address",
            "Billing Address"});
            this.cmbAddressType.Size = new System.Drawing.Size(229, 22);
            this.cmbAddressType.StyleController = this.lytBasePanel;
            this.cmbAddressType.TabIndex = 13;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciOfficeTitle,
            this.lciStreet,
            this.lciCountry,
            this.lciContactPerson,
            this.lciAddressType,
            this.lciContactNo,
            this.lciFlatNumber,
            this.lciPartyId,
            this.lciEmirate,
            this.lciState});
            this.lytGpBasePanel.Name = "lytGpBasePanel";
            this.lytGpBasePanel.Padding = new DevExpress.XtraLayout.Utils.Padding(6, 6, 6, 6);
            this.lytGpBasePanel.Size = new System.Drawing.Size(653, 315);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // lciOfficeTitle
            // 
            this.lciOfficeTitle.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciOfficeTitle.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciOfficeTitle.Control = this.txtOfficeTitle;
            this.lciOfficeTitle.CustomizationFormText = "OfficeTitle";
            this.lciOfficeTitle.Location = new System.Drawing.Point(0, 28);
            this.lciOfficeTitle.Name = "lciOfficeTitle";
            this.lciOfficeTitle.Size = new System.Drawing.Size(320, 28);
            this.lciOfficeTitle.Text = "OfficeTitle";
            this.lciOfficeTitle.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciStreet
            // 
            this.lciStreet.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciStreet.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciStreet.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lciStreet.Control = this.txtStreet;
            this.lciStreet.CustomizationFormText = "Street";
            this.lciStreet.Location = new System.Drawing.Point(0, 56);
            this.lciStreet.Name = "lciStreet";
            this.lciStreet.Size = new System.Drawing.Size(641, 191);
            this.lciStreet.Text = "Street";
            this.lciStreet.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciCountry
            // 
            this.lciCountry.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCountry.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCountry.Control = this.txtCountry;
            this.lciCountry.CustomizationFormText = "Country";
            this.lciCountry.Location = new System.Drawing.Point(320, 247);
            this.lciCountry.Name = "lciCountry";
            this.lciCountry.Size = new System.Drawing.Size(321, 28);
            this.lciCountry.Text = "Country";
            this.lciCountry.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciContactPerson
            // 
            this.lciContactPerson.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciContactPerson.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciContactPerson.Control = this.txtContactPerson;
            this.lciContactPerson.CustomizationFormText = "ContactPerson";
            this.lciContactPerson.Location = new System.Drawing.Point(0, 275);
            this.lciContactPerson.Name = "lciContactPerson";
            this.lciContactPerson.Size = new System.Drawing.Size(320, 28);
            this.lciContactPerson.Text = "ContactPerson";
            this.lciContactPerson.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciAddressType
            // 
            this.lciAddressType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciAddressType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciAddressType.Control = this.cmbAddressType;
            this.lciAddressType.CustomizationFormText = "AddressType";
            this.lciAddressType.Location = new System.Drawing.Point(0, 0);
            this.lciAddressType.Name = "lciAddressType";
            this.lciAddressType.Size = new System.Drawing.Size(320, 28);
            this.lciAddressType.Text = "AddressType";
            this.lciAddressType.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciContactNo
            // 
            this.lciContactNo.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciContactNo.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciContactNo.Control = this.txtContactNo;
            this.lciContactNo.CustomizationFormText = "ContactNo";
            this.lciContactNo.Location = new System.Drawing.Point(320, 275);
            this.lciContactNo.Name = "lciContactNo";
            this.lciContactNo.Size = new System.Drawing.Size(321, 28);
            this.lciContactNo.Text = "ContactNo";
            this.lciContactNo.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciFlatNumber
            // 
            this.lciFlatNumber.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciFlatNumber.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciFlatNumber.Control = this.txtFlatNumber;
            this.lciFlatNumber.CustomizationFormText = "FlatNumber";
            this.lciFlatNumber.Location = new System.Drawing.Point(320, 28);
            this.lciFlatNumber.Name = "lciFlatNumber";
            this.lciFlatNumber.Size = new System.Drawing.Size(321, 28);
            this.lciFlatNumber.Text = "FlatNumber";
            this.lciFlatNumber.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciPartyId
            // 
            this.lciPartyId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciPartyId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciPartyId.Control = this.ldtPartyId;
            this.lciPartyId.CustomizationFormText = "Party";
            this.lciPartyId.Location = new System.Drawing.Point(320, 0);
            this.lciPartyId.Name = "lciPartyId";
            this.lciPartyId.Size = new System.Drawing.Size(321, 28);
            this.lciPartyId.Text = "Party";
            this.lciPartyId.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciEmirate
            // 
            this.lciEmirate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciEmirate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciEmirate.Control = this.txtEmirate;
            this.lciEmirate.CustomizationFormText = "Emirate";
            this.lciEmirate.Location = new System.Drawing.Point(0, 247);
            this.lciEmirate.Name = "lciEmirate";
            this.lciEmirate.Size = new System.Drawing.Size(159, 28);
            this.lciEmirate.Text = "Emirate";
            this.lciEmirate.TextSize = new System.Drawing.Size(82, 16);
            // 
            // lciState
            // 
            this.lciState.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciState.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciState.Control = this.txtState;
            this.lciState.CustomizationFormText = "State";
            this.lciState.Location = new System.Drawing.Point(159, 247);
            this.lciState.Name = "lciState";
            this.lciState.Size = new System.Drawing.Size(161, 28);
            this.lciState.Text = "State";
            this.lciState.TextSize = new System.Drawing.Size(82, 16);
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
            this.barDockControlTop.Size = new System.Drawing.Size(653, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 345);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(653, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 315);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(653, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 315);
            // 
            // ADDRESS_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(653, 370);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ADDRESS_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ADDRESS";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtOfficeTitle.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFlatNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmirate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtState.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCountry.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContactNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContactPerson.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ldtPartyId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStreet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAddressType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOfficeTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciStreet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCountry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContactPerson)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAddressType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciContactNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciFlatNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPartyId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmirate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciState)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
			 private DevExpress.XtraEditors.TextEdit txtOfficeTitle;
			 private DevExpress.XtraLayout.LayoutControlItem lciOfficeTitle;
			 private DevExpress.XtraEditors.TextEdit txtFlatNumber;
             private DevExpress.XtraLayout.LayoutControlItem lciFlatNumber;
			 private DevExpress.XtraLayout.LayoutControlItem lciStreet;
			 private DevExpress.XtraEditors.TextEdit txtEmirate;
			 private DevExpress.XtraLayout.LayoutControlItem lciEmirate;
			 private DevExpress.XtraEditors.TextEdit txtState;
			 private DevExpress.XtraLayout.LayoutControlItem lciState;
			 private DevExpress.XtraEditors.TextEdit txtCountry;
			 private DevExpress.XtraLayout.LayoutControlItem lciCountry;
			 private DevExpress.XtraEditors.TextEdit txtContactNo;
			 private DevExpress.XtraLayout.LayoutControlItem lciContactNo;
			 private DevExpress.XtraEditors.TextEdit txtContactPerson;
             private DevExpress.XtraLayout.LayoutControlItem lciContactPerson;
			 private DevExpress.XtraLayout.LayoutControlItem lciAddressType;
			 private DevExpress.XtraEditors.LookUpEdit ldtPartyId;
			 private DevExpress.XtraLayout.LayoutControlItem lciPartyId;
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
        private DevExpress.XtraEditors.MemoEdit txtStreet;
        private DevExpress.XtraEditors.ComboBoxEdit cmbAddressType;
		
    }
}
     
