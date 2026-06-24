/*------------------------------------  
  Author Name: Raz Muhammad Afridi. 
  Framework : ORM-2017-V5
------------------------------------*/

namespace  AJM.UI_Forms
{
    partial class JOBNORESERVATION_UI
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
            this.txtJobNumber = new DevExpress.XtraEditors.TextEdit();
            this.dtpReservationDate = new DevExpress.XtraEditors.DateEdit();
            this.txtReservedBy = new DevExpress.XtraEditors.TextEdit();
            this.ckbIsConvertedToJob = new DevExpress.XtraEditors.CheckEdit();
            this.txtConvertedToJobBy = new DevExpress.XtraEditors.TextEdit();
            this.dtpConversionDate = new DevExpress.XtraEditors.DateEdit();
            this.txtPrefixChar = new DevExpress.XtraEditors.TextEdit();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciJobNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciReservationDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciReservedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciIsConvertedToJob = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciConvertedToJobBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciConversionDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciRemarks = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciPrefixChar = new DevExpress.XtraLayout.LayoutControlItem();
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
            this.txtRemarks = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReservationDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReservationDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReservedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsConvertedToJob.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtConvertedToJobBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpConversionDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpConversionDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrefixChar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciReservationDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciReservedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsConvertedToJob)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciConvertedToJobBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciConversionDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPrefixChar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.txtId);
            this.lytBasePanel.Controls.Add(this.txtJobNumber);
            this.lytBasePanel.Controls.Add(this.dtpReservationDate);
            this.lytBasePanel.Controls.Add(this.txtReservedBy);
            this.lytBasePanel.Controls.Add(this.ckbIsConvertedToJob);
            this.lytBasePanel.Controls.Add(this.txtConvertedToJobBy);
            this.lytBasePanel.Controls.Add(this.dtpConversionDate);
            this.lytBasePanel.Controls.Add(this.txtPrefixChar);
            this.lytBasePanel.Controls.Add(this.txtRemarks);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 30);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(877, 434);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(744, 16);
            this.txtId.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtId.MaximumSize = new System.Drawing.Size(117, 0);
            this.txtId.MinimumSize = new System.Drawing.Size(117, 0);
            this.txtId.Name = "txtId";
            this.txtId.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.txtId.Properties.Appearance.Options.UseFont = true;
            this.txtId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtId.Size = new System.Drawing.Size(117, 24);
            this.txtId.StyleController = this.lytBasePanel;
            this.txtId.TabIndex = 4;
            // 
            // txtJobNumber
            // 
            this.txtJobNumber.Location = new System.Drawing.Point(248, 16);
            this.txtJobNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtJobNumber.Name = "txtJobNumber";
            this.txtJobNumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtJobNumber.Properties.Appearance.Options.UseFont = true;
            this.txtJobNumber.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtJobNumber.Properties.Mask.EditMask = "[0-9]{4}";
            this.txtJobNumber.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.txtJobNumber.Properties.MaxLength = 4;
            this.txtJobNumber.Size = new System.Drawing.Size(193, 24);
            this.txtJobNumber.StyleController = this.lytBasePanel;
            this.txtJobNumber.TabIndex = 5;
            // 
            // dtpReservationDate
            // 
            this.dtpReservationDate.EditValue = new System.DateTime(2024, 2, 20, 0, 0, 0, 0);
            this.dtpReservationDate.Location = new System.Drawing.Point(686, 46);
            this.dtpReservationDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpReservationDate.MaximumSize = new System.Drawing.Size(175, 0);
            this.dtpReservationDate.Name = "dtpReservationDate";
            this.dtpReservationDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpReservationDate.Properties.Appearance.Options.UseFont = true;
            this.dtpReservationDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpReservationDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpReservationDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpReservationDate.Size = new System.Drawing.Size(175, 24);
            this.dtpReservationDate.StyleController = this.lytBasePanel;
            this.dtpReservationDate.TabIndex = 6;
            // 
            // txtReservedBy
            // 
            this.txtReservedBy.Location = new System.Drawing.Point(143, 46);
            this.txtReservedBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtReservedBy.Name = "txtReservedBy";
            this.txtReservedBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtReservedBy.Properties.Appearance.Options.UseFont = true;
            this.txtReservedBy.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtReservedBy.Size = new System.Drawing.Size(410, 24);
            this.txtReservedBy.StyleController = this.lytBasePanel;
            this.txtReservedBy.TabIndex = 7;
            // 
            // ckbIsConvertedToJob
            // 
            this.ckbIsConvertedToJob.AutoSizeInLayoutControl = true;
            this.ckbIsConvertedToJob.Location = new System.Drawing.Point(143, 394);
            this.ckbIsConvertedToJob.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbIsConvertedToJob.Name = "ckbIsConvertedToJob";
            this.ckbIsConvertedToJob.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.ckbIsConvertedToJob.Properties.Appearance.Options.UseFont = true;
            this.ckbIsConvertedToJob.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.ckbIsConvertedToJob.Properties.Caption = "";
            this.ckbIsConvertedToJob.Size = new System.Drawing.Size(21, 21);
            this.ckbIsConvertedToJob.StyleController = this.lytBasePanel;
            this.ckbIsConvertedToJob.TabIndex = 8;
            // 
            // txtConvertedToJobBy
            // 
            this.txtConvertedToJobBy.Location = new System.Drawing.Point(297, 394);
            this.txtConvertedToJobBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtConvertedToJobBy.Name = "txtConvertedToJobBy";
            this.txtConvertedToJobBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtConvertedToJobBy.Properties.Appearance.Options.UseFont = true;
            this.txtConvertedToJobBy.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtConvertedToJobBy.Size = new System.Drawing.Size(256, 24);
            this.txtConvertedToJobBy.StyleController = this.lytBasePanel;
            this.txtConvertedToJobBy.TabIndex = 9;
            // 
            // dtpConversionDate
            // 
            this.dtpConversionDate.EditValue = new System.DateTime(2024, 2, 20, 0, 0, 0, 0);
            this.dtpConversionDate.Location = new System.Drawing.Point(686, 394);
            this.dtpConversionDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpConversionDate.MaximumSize = new System.Drawing.Size(175, 0);
            this.dtpConversionDate.Name = "dtpConversionDate";
            this.dtpConversionDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpConversionDate.Properties.Appearance.Options.UseFont = true;
            this.dtpConversionDate.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtpConversionDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpConversionDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpConversionDate.Size = new System.Drawing.Size(175, 24);
            this.dtpConversionDate.StyleController = this.lytBasePanel;
            this.dtpConversionDate.TabIndex = 10;
            // 
            // txtPrefixChar
            // 
            this.txtPrefixChar.EditValue = "A";
            this.txtPrefixChar.Location = new System.Drawing.Point(143, 16);
            this.txtPrefixChar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPrefixChar.MaximumSize = new System.Drawing.Size(20, 0);
            this.txtPrefixChar.Name = "txtPrefixChar";
            this.txtPrefixChar.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtPrefixChar.Properties.Appearance.Options.UseFont = true;
            this.txtPrefixChar.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtPrefixChar.Properties.MaxLength = 1;
            this.txtPrefixChar.Size = new System.Drawing.Size(20, 24);
            this.txtPrefixChar.StyleController = this.lytBasePanel;
            this.txtPrefixChar.TabIndex = 12;
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciRemarks,
            this.lciConvertedToJobBy,
            this.lciConversionDate,
            this.lciIsConvertedToJob,
            this.lciJobNumber,
            this.lciReservedBy,
            this.lciPrefixChar,
            this.lciReservationDate,
            this.lciId,
            this.emptySpaceItem3});
            this.lytGpBasePanel.Name = "lytGpBasePanel";
            this.lytGpBasePanel.Size = new System.Drawing.Size(877, 434);
            this.lytGpBasePanel.TextVisible = false;
            // 
            // lciId
            // 
            this.lciId.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciId.AppearanceItemCaption.Options.UseFont = true;
            this.lciId.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciId.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciId.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciId.Control = this.txtId;
            this.lciId.CustomizationFormText = "Id";
            this.lciId.Location = new System.Drawing.Point(709, 0);
            this.lciId.Name = "lciId";
            this.lciId.Size = new System.Drawing.Size(142, 30);
            this.lciId.Text = "Id";
            this.lciId.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciId.TextSize = new System.Drawing.Size(14, 18);
            this.lciId.TextToControlDistance = 5;
            // 
            // lciJobNumber
            // 
            this.lciJobNumber.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciJobNumber.AppearanceItemCaption.Options.UseFont = true;
            this.lciJobNumber.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciJobNumber.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciJobNumber.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciJobNumber.Control = this.txtJobNumber;
            this.lciJobNumber.CustomizationFormText = "JobNumber";
            this.lciJobNumber.Location = new System.Drawing.Point(153, 0);
            this.lciJobNumber.Name = "lciJobNumber";
            this.lciJobNumber.Size = new System.Drawing.Size(278, 30);
            this.lciJobNumber.Text = "JobNumber";
            this.lciJobNumber.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciJobNumber.TextSize = new System.Drawing.Size(74, 18);
            this.lciJobNumber.TextToControlDistance = 5;
            // 
            // lciReservationDate
            // 
            this.lciReservationDate.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciReservationDate.AppearanceItemCaption.Options.UseFont = true;
            this.lciReservationDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciReservationDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciReservationDate.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciReservationDate.Control = this.dtpReservationDate;
            this.lciReservationDate.CustomizationFormText = "ReservationDate";
            this.lciReservationDate.Location = new System.Drawing.Point(543, 30);
            this.lciReservationDate.Name = "lciReservationDate";
            this.lciReservationDate.Size = new System.Drawing.Size(308, 30);
            this.lciReservationDate.Text = "ReservationDate";
            this.lciReservationDate.TextSize = new System.Drawing.Size(124, 18);
            // 
            // lciReservedBy
            // 
            this.lciReservedBy.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciReservedBy.AppearanceItemCaption.Options.UseFont = true;
            this.lciReservedBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciReservedBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciReservedBy.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciReservedBy.Control = this.txtReservedBy;
            this.lciReservedBy.CustomizationFormText = "ReservedBy";
            this.lciReservedBy.Location = new System.Drawing.Point(0, 30);
            this.lciReservedBy.Name = "lciReservedBy";
            this.lciReservedBy.Size = new System.Drawing.Size(543, 30);
            this.lciReservedBy.Text = "ReservedBy";
            this.lciReservedBy.TextSize = new System.Drawing.Size(124, 18);
            // 
            // lciIsConvertedToJob
            // 
            this.lciIsConvertedToJob.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciIsConvertedToJob.AppearanceItemCaption.Options.UseFont = true;
            this.lciIsConvertedToJob.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciIsConvertedToJob.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciIsConvertedToJob.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciIsConvertedToJob.Control = this.ckbIsConvertedToJob;
            this.lciIsConvertedToJob.CustomizationFormText = "IsConvertedToJob";
            this.lciIsConvertedToJob.Location = new System.Drawing.Point(0, 378);
            this.lciIsConvertedToJob.Name = "lciIsConvertedToJob";
            this.lciIsConvertedToJob.Size = new System.Drawing.Size(154, 30);
            this.lciIsConvertedToJob.Text = "IsConvertedToJob";
            this.lciIsConvertedToJob.TextSize = new System.Drawing.Size(124, 18);
            // 
            // lciConvertedToJobBy
            // 
            this.lciConvertedToJobBy.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciConvertedToJobBy.AppearanceItemCaption.Options.UseFont = true;
            this.lciConvertedToJobBy.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciConvertedToJobBy.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciConvertedToJobBy.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciConvertedToJobBy.Control = this.txtConvertedToJobBy;
            this.lciConvertedToJobBy.CustomizationFormText = "ConvertedToJobBy";
            this.lciConvertedToJobBy.Location = new System.Drawing.Point(154, 378);
            this.lciConvertedToJobBy.Name = "lciConvertedToJobBy";
            this.lciConvertedToJobBy.Size = new System.Drawing.Size(389, 30);
            this.lciConvertedToJobBy.Text = "ConvertedToJobBy";
            this.lciConvertedToJobBy.TextSize = new System.Drawing.Size(124, 18);
            // 
            // lciConversionDate
            // 
            this.lciConversionDate.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciConversionDate.AppearanceItemCaption.Options.UseFont = true;
            this.lciConversionDate.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciConversionDate.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciConversionDate.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciConversionDate.Control = this.dtpConversionDate;
            this.lciConversionDate.CustomizationFormText = "ConversionDate";
            this.lciConversionDate.Location = new System.Drawing.Point(543, 378);
            this.lciConversionDate.Name = "lciConversionDate";
            this.lciConversionDate.Size = new System.Drawing.Size(308, 30);
            this.lciConversionDate.Text = "ConversionDate";
            this.lciConversionDate.TextSize = new System.Drawing.Size(124, 18);
            // 
            // lciRemarks
            // 
            this.lciRemarks.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciRemarks.AppearanceItemCaption.Options.UseFont = true;
            this.lciRemarks.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciRemarks.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciRemarks.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lciRemarks.Control = this.txtRemarks;
            this.lciRemarks.CustomizationFormText = "Remarks";
            this.lciRemarks.Location = new System.Drawing.Point(0, 60);
            this.lciRemarks.Name = "lciRemarks";
            this.lciRemarks.Size = new System.Drawing.Size(851, 318);
            this.lciRemarks.Text = "Remarks";
            this.lciRemarks.TextSize = new System.Drawing.Size(124, 18);
            // 
            // lciPrefixChar
            // 
            this.lciPrefixChar.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lciPrefixChar.AppearanceItemCaption.Options.UseFont = true;
            this.lciPrefixChar.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciPrefixChar.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciPrefixChar.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lciPrefixChar.Control = this.txtPrefixChar;
            this.lciPrefixChar.CustomizationFormText = "PrefixChar";
            this.lciPrefixChar.Location = new System.Drawing.Point(0, 0);
            this.lciPrefixChar.Name = "lciPrefixChar";
            this.lciPrefixChar.Size = new System.Drawing.Size(153, 30);
            this.lciPrefixChar.Text = "PrefixChar";
            this.lciPrefixChar.TextSize = new System.Drawing.Size(124, 18);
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
            this.barDockControlTop.Size = new System.Drawing.Size(877, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 464);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(877, 25);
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
            this.barDockControlRight.Location = new System.Drawing.Point(877, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 434);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(431, 0);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(278, 30);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(143, 76);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtRemarks.Properties.Appearance.Options.UseFont = true;
            this.txtRemarks.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtRemarks.Size = new System.Drawing.Size(718, 312);
            this.txtRemarks.StyleController = this.lytBasePanel;
            this.txtRemarks.TabIndex = 11;
            // 
            // JOBNORESERVATION_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(877, 489);
            this.Controls.Add(this.lytBasePanel);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "JOBNORESERVATION_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "JOBNORESERVATION";
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJobNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReservationDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpReservationDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReservedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbIsConvertedToJob.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtConvertedToJobBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpConversionDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpConversionDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrefixChar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciJobNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciReservationDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciReservedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIsConvertedToJob)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciConvertedToJobBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciConversionDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciPrefixChar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }                
			 private DevExpress.XtraEditors.TextEdit txtId;
			 private DevExpress.XtraLayout.LayoutControlItem lciId;
			 private DevExpress.XtraEditors.TextEdit txtJobNumber;
			 private DevExpress.XtraLayout.LayoutControlItem lciJobNumber;
			 private DevExpress.XtraEditors.DateEdit dtpReservationDate;
			 private DevExpress.XtraLayout.LayoutControlItem lciReservationDate;
			 private DevExpress.XtraEditors.TextEdit txtReservedBy;
			 private DevExpress.XtraLayout.LayoutControlItem lciReservedBy;
			 private DevExpress.XtraEditors.CheckEdit ckbIsConvertedToJob;
			 private DevExpress.XtraLayout.LayoutControlItem lciIsConvertedToJob;
			 private DevExpress.XtraEditors.TextEdit txtConvertedToJobBy;
			 private DevExpress.XtraLayout.LayoutControlItem lciConvertedToJobBy;
			 private DevExpress.XtraEditors.DateEdit dtpConversionDate;
             private DevExpress.XtraLayout.LayoutControlItem lciConversionDate;
			 private DevExpress.XtraLayout.LayoutControlItem lciRemarks;
			 private DevExpress.XtraEditors.TextEdit txtPrefixChar;
			 private DevExpress.XtraLayout.LayoutControlItem lciPrefixChar;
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
        private DevExpress.XtraEditors.MemoEdit txtRemarks;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
		
    }
}
     
