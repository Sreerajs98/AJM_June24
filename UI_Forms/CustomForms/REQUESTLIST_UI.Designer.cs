namespace AJM.UI_Forms.CustomForms
{
    partial class REQUESTLIST_UI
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
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtpApprovalReqs = new DevExpress.XtraTab.XtraTabPage();
            this.gcApprovalRequests = new DevExpress.XtraGrid.GridControl();
            this.gvbApprovalRequests = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridView();
            this.gridBand2 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnApproverWFRoleId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApproverId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovalOrder = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovedDate = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApproverRemarks = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand3 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnReqDate = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnREQID = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand4 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnRequestingStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnApprovalStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand1 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnEmailGroupId = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtpApprovalReqs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcApprovalRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbApprovalRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.PaintStyleName = "PropertyView";
            this.xtraTabControl1.SelectedTabPage = this.xtpApprovalReqs;
            this.xtraTabControl1.Size = new System.Drawing.Size(1332, 681);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtpApprovalReqs});
            // 
            // xtpApprovalReqs
            // 
            this.xtpApprovalReqs.Controls.Add(this.gcApprovalRequests);
            this.xtpApprovalReqs.Controls.Add(this.standaloneBarDockControl1);
            this.xtpApprovalReqs.Name = "xtpApprovalReqs";
            this.xtpApprovalReqs.Size = new System.Drawing.Size(1330, 657);
            this.xtpApprovalReqs.Text = "Approval Requests";
            // 
            // gcApprovalRequests
            // 
            this.gcApprovalRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcApprovalRequests.Location = new System.Drawing.Point(0, 38);
            this.gcApprovalRequests.MainView = this.gvbApprovalRequests;
            this.gcApprovalRequests.Name = "gcApprovalRequests";
            this.gcApprovalRequests.Size = new System.Drawing.Size(1330, 619);
            this.gcApprovalRequests.TabIndex = 1;
            this.gcApprovalRequests.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvbApprovalRequests});
            this.gcApprovalRequests.DoubleClick += new System.EventHandler(this.gcApprovalRequests_DoubleClick);
            // 
            // gvbApprovalRequests
            // 
            this.gvbApprovalRequests.Bands.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.GridBand[] {
            this.gridBand2,
            this.gridBand3,
            this.gridBand4,
            this.gridBand1});
            this.gvbApprovalRequests.Columns.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn[] {
            this.gclmnREQID,
            this.gclmnApprovalOrder,
            this.gclmnApproverWFRoleId,
            this.gclmnReqDate,
            this.gclmnRequestingStatus,
            this.gclmnApprovalStatus,
            this.gclmnApprovedDate,
            this.gclmnEmailGroupId,
            this.gclmnApproverId,
            this.gclmnApproverRemarks});
            this.gvbApprovalRequests.GridControl = this.gcApprovalRequests;
            this.gvbApprovalRequests.GroupCount = 1;
            this.gvbApprovalRequests.Name = "gvbApprovalRequests";
            this.gvbApprovalRequests.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvbApprovalRequests.OptionsBehavior.Editable = false;
            this.gvbApprovalRequests.OptionsBehavior.ReadOnly = true;
            this.gvbApprovalRequests.OptionsView.ShowAutoFilterRow = true;
            this.gvbApprovalRequests.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.gclmnReqDate, DevExpress.Data.ColumnSortOrder.Ascending)});
            // 
            // gridBand2
            // 
            this.gridBand2.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand2.AppearanceHeader.Options.UseFont = true;
            this.gridBand2.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand2.Caption = "Approver Info";
            this.gridBand2.Columns.Add(this.gclmnApproverWFRoleId);
            this.gridBand2.Columns.Add(this.gclmnApproverId);
            this.gridBand2.Columns.Add(this.gclmnApprovalOrder);
            this.gridBand2.Columns.Add(this.gclmnApprovedDate);
            this.gridBand2.Columns.Add(this.gclmnApproverRemarks);
            this.gridBand2.Name = "gridBand2";
            this.gridBand2.VisibleIndex = 0;
            this.gridBand2.Width = 477;
            // 
            // gclmnApproverWFRoleId
            // 
            this.gclmnApproverWFRoleId.Caption = "Approver Role";
            this.gclmnApproverWFRoleId.FieldName = "APPROVERWFROLEID";
            this.gclmnApproverWFRoleId.Name = "gclmnApproverWFRoleId";
            this.gclmnApproverWFRoleId.Visible = true;
            this.gclmnApproverWFRoleId.Width = 93;
            // 
            // gclmnApproverId
            // 
            this.gclmnApproverId.Caption = "Approver";
            this.gclmnApproverId.FieldName = "APPROVERID";
            this.gclmnApproverId.Name = "gclmnApproverId";
            this.gclmnApproverId.Visible = true;
            // 
            // gclmnApprovalOrder
            // 
            this.gclmnApprovalOrder.Caption = "Approval Order";
            this.gclmnApprovalOrder.FieldName = "APPROVALORDER";
            this.gclmnApprovalOrder.Name = "gclmnApprovalOrder";
            this.gclmnApprovalOrder.Visible = true;
            this.gclmnApprovalOrder.Width = 99;
            // 
            // gclmnApprovedDate
            // 
            this.gclmnApprovedDate.Caption = "Approval Date";
            this.gclmnApprovedDate.FieldName = "APPROVEDDATE";
            this.gclmnApprovedDate.Name = "gclmnApprovedDate";
            this.gclmnApprovedDate.Visible = true;
            this.gclmnApprovedDate.Width = 92;
            // 
            // gclmnApproverRemarks
            // 
            this.gclmnApproverRemarks.Caption = "Approver Remarks";
            this.gclmnApproverRemarks.FieldName = "APPROVERREMARKS";
            this.gclmnApproverRemarks.Name = "gclmnApproverRemarks";
            this.gclmnApproverRemarks.Visible = true;
            this.gclmnApproverRemarks.Width = 118;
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
            this.gridBand3.Name = "gridBand3";
            this.gridBand3.VisibleIndex = 1;
            this.gridBand3.Width = 195;
            // 
            // gclmnReqDate
            // 
            this.gclmnReqDate.Caption = "Request Date";
            this.gclmnReqDate.FieldName = "REQUESTDATE";
            this.gclmnReqDate.Name = "gclmnReqDate";
            this.gclmnReqDate.Visible = true;
            this.gclmnReqDate.Width = 88;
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
            this.gclmnREQID.Width = 107;
            // 
            // gridBand4
            // 
            this.gridBand4.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand4.AppearanceHeader.Options.UseFont = true;
            this.gridBand4.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand4.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand4.Caption = "Status Info";
            this.gridBand4.Columns.Add(this.gclmnRequestingStatus);
            this.gridBand4.Columns.Add(this.gclmnApprovalStatus);
            this.gridBand4.Name = "gridBand4";
            this.gridBand4.VisibleIndex = 2;
            this.gridBand4.Width = 217;
            // 
            // gclmnRequestingStatus
            // 
            this.gclmnRequestingStatus.Caption = "Requesting Status";
            this.gclmnRequestingStatus.FieldName = "REQUESTINGSTATUS";
            this.gclmnRequestingStatus.Name = "gclmnRequestingStatus";
            this.gclmnRequestingStatus.Visible = true;
            this.gclmnRequestingStatus.Width = 115;
            // 
            // gclmnApprovalStatus
            // 
            this.gclmnApprovalStatus.Caption = "Approval Status";
            this.gclmnApprovalStatus.FieldName = "APPROVALSTATUS";
            this.gclmnApprovalStatus.Name = "gclmnApprovalStatus";
            this.gclmnApprovalStatus.Visible = true;
            this.gclmnApprovalStatus.Width = 102;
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
            this.gridBand1.VisibleIndex = 3;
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
            // standaloneBarDockControl1
            // 
            this.standaloneBarDockControl1.AutoSize = true;
            this.standaloneBarDockControl1.CausesValidation = false;
            this.standaloneBarDockControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.standaloneBarDockControl1.Location = new System.Drawing.Point(0, 0);
            this.standaloneBarDockControl1.Manager = this.barManager1;
            this.standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            this.standaloneBarDockControl1.Size = new System.Drawing.Size(1330, 38);
            this.standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar1,
            this.bar3});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.DockControls.Add(this.standaloneBarDockControl1);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonItem1});
            this.barManager1.MaxItemId = 1;
            this.barManager1.StatusBar = this.bar3;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Standalone;
            this.bar1.FloatLocation = new System.Drawing.Point(390, 249);
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonItem1)});
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.StandaloneBarDockControl = this.standaloneBarDockControl1;
            this.bar1.Text = "Tools";
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "TEST";
            this.barButtonItem1.Id = 0;
            this.barButtonItem1.Name = "barButtonItem1";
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
            this.barDockControlTop.Size = new System.Drawing.Size(1332, 0);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 681);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(1332, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 0);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 681);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1332, 0);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 681);
            // 
            // REQUESTLIST_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1332, 706);
            this.Controls.Add(this.xtraTabControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "REQUESTLIST_UI";
            this.Text = "REQUESTLIST_UI";
            this.Load += new System.EventHandler(this.REQUESTLIST_UI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtpApprovalReqs.ResumeLayout(false);
            this.xtpApprovalReqs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcApprovalRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbApprovalRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtpApprovalReqs;
        private DevExpress.XtraGrid.GridControl gcApprovalRequests;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gvbApprovalRequests;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverWFRoleId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalOrder;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovedDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverRemarks;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnRequestingStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnReqDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnREQID;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnEmailGroupId;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand2;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand3;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand4;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand1;
    }
}