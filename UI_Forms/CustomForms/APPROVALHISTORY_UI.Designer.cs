namespace AJM.UI_Forms.CustomForms
{
    partial class APPROVALHISTORY_UI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(APPROVALHISTORY_UI));
            this.gcReqApprovalHistory = new DevExpress.XtraGrid.GridControl();
            this.gvReqApprovalHistory = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridView();
            this.gridBand5 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gridBand3 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnReqDate = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnREQID = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnRequestedStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand2 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnApproverWFRoleId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovalOrder = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovalStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApproverId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovedDate = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApproverRemarks = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand1 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnEmailGroupId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnRequestingStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.btniRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.btniClose = new DevExpress.XtraBars.BarButtonItem();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            ((System.ComponentModel.ISupportInitialize)(this.gcReqApprovalHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvReqApprovalHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // gcReqApprovalHistory
            // 
            this.gcReqApprovalHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcReqApprovalHistory.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gcReqApprovalHistory.Location = new System.Drawing.Point(0, 30);
            this.gcReqApprovalHistory.MainView = this.gvReqApprovalHistory;
            this.gcReqApprovalHistory.Name = "gcReqApprovalHistory";
            this.gcReqApprovalHistory.Size = new System.Drawing.Size(1017, 482);
            this.gcReqApprovalHistory.TabIndex = 25;
            this.gcReqApprovalHistory.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvReqApprovalHistory});
            // 
            // gvReqApprovalHistory
            // 
            this.gvReqApprovalHistory.BandPanelRowHeight = 35;
            this.gvReqApprovalHistory.Bands.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.GridBand[] {
            this.gridBand5,
            this.gridBand3,
            this.gridBand2,
            this.gridBand1});
            this.gvReqApprovalHistory.ColumnPanelRowHeight = 35;
            this.gvReqApprovalHistory.Columns.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn[] {
            this.gclmnREQID,
            this.gclmnApprovalOrder,
            this.gclmnApproverWFRoleId,
            this.gclmnReqDate,
            this.gclmnRequestingStatus,
            this.gclmnApprovalStatus,
            this.gclmnApprovedDate,
            this.gclmnEmailGroupId,
            this.gclmnApproverId,
            this.gclmnApproverRemarks,
            this.gclmnRequestedStatus});
            this.gvReqApprovalHistory.GridControl = this.gcReqApprovalHistory;
            this.gvReqApprovalHistory.GroupRowHeight = 35;
            this.gvReqApprovalHistory.Name = "gvReqApprovalHistory";
            this.gvReqApprovalHistory.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvReqApprovalHistory.OptionsBehavior.Editable = false;
            this.gvReqApprovalHistory.OptionsBehavior.ReadOnly = true;
            this.gvReqApprovalHistory.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast;
            this.gvReqApprovalHistory.OptionsView.ShowAutoFilterRow = true;
            this.gvReqApprovalHistory.OptionsView.ShowGroupPanel = false;
            this.gvReqApprovalHistory.RowHeight = 35;
            // 
            // gridBand5
            // 
            this.gridBand5.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand5.AppearanceHeader.Options.UseFont = true;
            this.gridBand5.Caption = "Job Info";
            this.gridBand5.Name = "gridBand5";
            this.gridBand5.Visible = false;
            this.gridBand5.VisibleIndex = -1;
            this.gridBand5.Width = 129;
            // 
            // gridBand3
            // 
            this.gridBand3.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand3.AppearanceHeader.Options.UseFont = true;
            this.gridBand3.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand3.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand3.Caption = "Request Info";
            this.gridBand3.Columns.Add(this.gclmnReqDate);
            this.gridBand3.Columns.Add(this.gclmnREQID);
            this.gridBand3.Columns.Add(this.gclmnRequestedStatus);
            this.gridBand3.Name = "gridBand3";
            this.gridBand3.VisibleIndex = 0;
            this.gridBand3.Width = 329;
            // 
            // gclmnReqDate
            // 
            this.gclmnReqDate.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnReqDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnReqDate.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnReqDate.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnReqDate.Caption = "Request Date";
            this.gclmnReqDate.FieldName = "REQUESTDATE";
            this.gclmnReqDate.Name = "gclmnReqDate";
            this.gclmnReqDate.Visible = true;
            this.gclmnReqDate.Width = 115;
            // 
            // gclmnREQID
            // 
            this.gclmnREQID.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnREQID.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnREQID.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnREQID.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnREQID.Caption = "Request Number";
            this.gclmnREQID.FieldName = "REQID";
            this.gclmnREQID.Name = "gclmnREQID";
            this.gclmnREQID.Visible = true;
            this.gclmnREQID.Width = 100;
            // 
            // gclmnRequestedStatus
            // 
            this.gclmnRequestedStatus.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnRequestedStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnRequestedStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnRequestedStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnRequestedStatus.Caption = "Requested Status";
            this.gclmnRequestedStatus.FieldName = "REQUESTEDPHASESTATUS";
            this.gclmnRequestedStatus.Name = "gclmnRequestedStatus";
            this.gclmnRequestedStatus.Visible = true;
            this.gclmnRequestedStatus.Width = 114;
            // 
            // gridBand2
            // 
            this.gridBand2.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand2.AppearanceHeader.Options.UseFont = true;
            this.gridBand2.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand2.Caption = "Workflow Info";
            this.gridBand2.Columns.Add(this.gclmnApproverWFRoleId);
            this.gridBand2.Columns.Add(this.gclmnApprovalOrder);
            this.gridBand2.Columns.Add(this.gclmnApprovalStatus);
            this.gridBand2.Columns.Add(this.gclmnApproverId);
            this.gridBand2.Columns.Add(this.gclmnApprovedDate);
            this.gridBand2.Columns.Add(this.gclmnApproverRemarks);
            this.gridBand2.Name = "gridBand2";
            this.gridBand2.VisibleIndex = 1;
            this.gridBand2.Width = 483;
            // 
            // gclmnApproverWFRoleId
            // 
            this.gclmnApproverWFRoleId.Caption = "Approver Role";
            this.gclmnApproverWFRoleId.FieldName = "APPROVERWFROLEID";
            this.gclmnApproverWFRoleId.Name = "gclmnApproverWFRoleId";
            this.gclmnApproverWFRoleId.Visible = true;
            this.gclmnApproverWFRoleId.Width = 90;
            // 
            // gclmnApprovalOrder
            // 
            this.gclmnApprovalOrder.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnApprovalOrder.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalOrder.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnApprovalOrder.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalOrder.Caption = "Approval Order";
            this.gclmnApprovalOrder.FieldName = "APPROVALORDER";
            this.gclmnApprovalOrder.Name = "gclmnApprovalOrder";
            this.gclmnApprovalOrder.Visible = true;
            this.gclmnApprovalOrder.Width = 79;
            // 
            // gclmnApprovalStatus
            // 
            this.gclmnApprovalStatus.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnApprovalStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnApprovalStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnApprovalStatus.Caption = "Approval Status";
            this.gclmnApprovalStatus.FieldName = "APPROVALSTATUS";
            this.gclmnApprovalStatus.Name = "gclmnApprovalStatus";
            this.gclmnApprovalStatus.Visible = true;
            this.gclmnApprovalStatus.Width = 108;
            // 
            // gclmnApproverId
            // 
            this.gclmnApproverId.Caption = "Approver";
            this.gclmnApproverId.FieldName = "APPROVERID";
            this.gclmnApproverId.Name = "gclmnApproverId";
            this.gclmnApproverId.Visible = true;
            this.gclmnApproverId.Width = 52;
            // 
            // gclmnApprovedDate
            // 
            this.gclmnApprovedDate.Caption = "Approval Date";
            this.gclmnApprovedDate.FieldName = "APPROVEDDATE";
            this.gclmnApprovedDate.Name = "gclmnApprovedDate";
            this.gclmnApprovedDate.Visible = true;
            this.gclmnApprovedDate.Width = 64;
            // 
            // gclmnApproverRemarks
            // 
            this.gclmnApproverRemarks.Caption = "Approver Remarks";
            this.gclmnApproverRemarks.FieldName = "APPROVERREMARKS";
            this.gclmnApproverRemarks.Name = "gclmnApproverRemarks";
            this.gclmnApproverRemarks.Visible = true;
            this.gclmnApproverRemarks.Width = 90;
            // 
            // gridBand1
            // 
            this.gridBand1.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand1.AppearanceHeader.Options.UseFont = true;
            this.gridBand1.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand1.Caption = "Notification Info";
            this.gridBand1.Columns.Add(this.gclmnEmailGroupId);
            this.gridBand1.Name = "gridBand1";
            this.gridBand1.Visible = false;
            this.gridBand1.VisibleIndex = -1;
            this.gridBand1.Width = 134;
            // 
            // gclmnEmailGroupId
            // 
            this.gclmnEmailGroupId.Caption = "EmailGroup";
            this.gclmnEmailGroupId.FieldName = "EMAILGROUPID";
            this.gclmnEmailGroupId.Name = "gclmnEmailGroupId";
            this.gclmnEmailGroupId.Visible = true;
            this.gclmnEmailGroupId.Width = 134;
            // 
            // gclmnRequestingStatus
            // 
            this.gclmnRequestingStatus.Caption = "Requesting Status";
            this.gclmnRequestingStatus.FieldName = "REQUESTSTATUS";
            this.gclmnRequestingStatus.Name = "gclmnRequestingStatus";
            this.gclmnRequestingStatus.Width = 167;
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
            this.btniRefresh,
            this.btniClose});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 2;
            this.barManager1.StatusBar = this.bar3;
            // 
            // bar2
            // 
            this.bar2.BarName = "Main menu";
            this.bar2.DockCol = 0;
            this.bar2.DockRow = 0;
            this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar2.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btniRefresh, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btniClose, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar2.OptionsBar.MultiLine = true;
            this.bar2.OptionsBar.UseWholeRow = true;
            this.bar2.Text = "Main menu";
            // 
            // btniRefresh
            // 
            this.btniRefresh.Caption = "Refresh";
            this.btniRefresh.Id = 0;
            this.btniRefresh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btniRefresh.ImageOptions.Image")));
            this.btniRefresh.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btniRefresh.ImageOptions.LargeImage")));
            this.btniRefresh.Name = "btniRefresh";
            this.btniRefresh.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniRefresh_ItemClick);
            // 
            // btniClose
            // 
            this.btniClose.Caption = "Close";
            this.btniClose.Id = 1;
            this.btniClose.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btniClose.ImageOptions.Image")));
            this.btniClose.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btniClose.ImageOptions.LargeImage")));
            this.btniClose.Name = "btniClose";
            this.btniClose.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniClose_ItemClick);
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
            this.barDockControlTop.Size = new System.Drawing.Size(1017, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 512);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(1017, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 482);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1017, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 482);
            // 
            // APPROVALHISTORY_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 537);
            this.Controls.Add(this.gcReqApprovalHistory);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "APPROVALHISTORY_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "APPROVALHISTORY_UI";
            ((System.ComponentModel.ISupportInitialize)(this.gcReqApprovalHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvReqApprovalHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcReqApprovalHistory;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gvReqApprovalHistory;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand5;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand3;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnReqDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnREQID;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnRequestedStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand2;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverWFRoleId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalOrder;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovedDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverRemarks;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand1;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnEmailGroupId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnRequestingStatus;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar2;
        private DevExpress.XtraBars.BarButtonItem btniRefresh;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem btniClose;
    }
}