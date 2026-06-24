namespace AJM.UI_Forms.CustomForms
{
    partial class PENDINGAPPROVALS_UI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PENDINGAPPROVALS_UI));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.gcApprovalRequests = new DevExpress.XtraGrid.GridControl();
            this.gvbApprovalRequests = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridView();
            this.gridBand5 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnPhaseCode = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnPhaseRev = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnRequestedStatus = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand3 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.gclmnReqDate = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gclmnREQID = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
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
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.tabbedControlGroup1 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcApprovalRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbApprovalRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.gcApprovalRequests);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1252, 674);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // gcApprovalRequests
            // 
            this.gcApprovalRequests.Location = new System.Drawing.Point(31, 74);
            this.gcApprovalRequests.MainView = this.gvbApprovalRequests;
            this.gcApprovalRequests.Name = "gcApprovalRequests";
            this.gcApprovalRequests.Size = new System.Drawing.Size(1190, 569);
            this.gcApprovalRequests.TabIndex = 24;
            this.gcApprovalRequests.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvbApprovalRequests});
            // 
            // gvbApprovalRequests
            // 
            this.gvbApprovalRequests.Bands.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.GridBand[] {
            this.gridBand5,
            this.gridBand3,
            this.gridBand2,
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
            this.gclmnApproverRemarks,
            this.gclmnPhaseCode,
            this.gclmnPhaseRev,
            this.gclmnRequestedStatus});
            this.gvbApprovalRequests.GridControl = this.gcApprovalRequests;
            this.gvbApprovalRequests.GroupCount = 1;
            this.gvbApprovalRequests.Name = "gvbApprovalRequests";
            this.gvbApprovalRequests.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvbApprovalRequests.OptionsBehavior.Editable = false;
            this.gvbApprovalRequests.OptionsBehavior.ReadOnly = true;
            this.gvbApprovalRequests.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast;
            this.gvbApprovalRequests.OptionsView.ShowAutoFilterRow = true;
            this.gvbApprovalRequests.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.gclmnRequestedStatus, DevExpress.Data.ColumnSortOrder.Ascending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.gclmnReqDate, DevExpress.Data.ColumnSortOrder.Descending)});
            this.gvbApprovalRequests.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gvbApprovalRequests_PopupMenuShowing);
            // 
            // gridBand5
            // 
            this.gridBand5.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold);
            this.gridBand5.AppearanceHeader.Options.UseFont = true;
            this.gridBand5.Caption = "Job Info";
            this.gridBand5.Columns.Add(this.gclmnPhaseCode);
            this.gridBand5.Columns.Add(this.gclmnPhaseRev);
            this.gridBand5.Columns.Add(this.gclmnRequestedStatus);
            this.gridBand5.Name = "gridBand5";
            this.gridBand5.VisibleIndex = 0;
            this.gridBand5.Width = 324;
            // 
            // gclmnPhaseCode
            // 
            this.gclmnPhaseCode.Caption = "Phase Code";
            this.gclmnPhaseCode.FieldName = "PHASECODES";
            this.gclmnPhaseCode.Name = "gclmnPhaseCode";
            this.gclmnPhaseCode.Visible = true;
            this.gclmnPhaseCode.Width = 142;
            // 
            // gclmnPhaseRev
            // 
            this.gclmnPhaseRev.AppearanceCell.Options.UseTextOptions = true;
            this.gclmnPhaseRev.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnPhaseRev.AppearanceHeader.Options.UseTextOptions = true;
            this.gclmnPhaseRev.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gclmnPhaseRev.Caption = "Rev";
            this.gclmnPhaseRev.FieldName = "TARGETPHASEREV";
            this.gclmnPhaseRev.Name = "gclmnPhaseRev";
            this.gclmnPhaseRev.Visible = true;
            this.gclmnPhaseRev.Width = 53;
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
            this.gclmnRequestedStatus.Width = 129;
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
            this.gridBand3.Width = 256;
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
            this.gclmnReqDate.Width = 137;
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
            this.gclmnREQID.Width = 119;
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
            this.gridBand2.VisibleIndex = 2;
            this.gridBand2.Width = 681;
            // 
            // gclmnApproverWFRoleId
            // 
            this.gclmnApproverWFRoleId.Caption = "Approver Role";
            this.gclmnApproverWFRoleId.FieldName = "APPROVERWFROLEID";
            this.gclmnApproverWFRoleId.Name = "gclmnApproverWFRoleId";
            this.gclmnApproverWFRoleId.Visible = true;
            this.gclmnApproverWFRoleId.Width = 129;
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
            this.gclmnApprovalOrder.Width = 113;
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
            this.gclmnApprovalStatus.Width = 154;
            // 
            // gclmnApproverId
            // 
            this.gclmnApproverId.Caption = "Approver";
            this.gclmnApproverId.FieldName = "APPROVERID";
            this.gclmnApproverId.Name = "gclmnApproverId";
            this.gclmnApproverId.Visible = true;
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
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.tabbedControlGroup1});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Size = new System.Drawing.Size(1252, 674);
            // 
            // tabbedControlGroup1
            // 
            this.tabbedControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.tabbedControlGroup1.Name = "tabbedControlGroup1";
            this.tabbedControlGroup1.SelectedTabPage = this.layoutControlGroup2;
            this.tabbedControlGroup1.SelectedTabPageIndex = 0;
            this.tabbedControlGroup1.Size = new System.Drawing.Size(1226, 648);
            this.tabbedControlGroup1.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup2});
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.CaptionImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("layoutControlGroup2.CaptionImageOptions.Image")));
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Size = new System.Drawing.Size(1196, 575);
            this.layoutControlGroup2.Text = "My Pending Approvals";
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.gcApprovalRequests;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1196, 575);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // PENDINGAPPROVALS_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1252, 674);
            this.Controls.Add(this.layoutControl1);
            this.Name = "PENDINGAPPROVALS_UI";
            this.Text = "REQUESTWORKFLOW_UI";
            this.Load += new System.EventHandler(this.APPROVALHIERARCHY_UI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcApprovalRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbApprovalRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraGrid.GridControl gcApprovalRequests;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gvbApprovalRequests;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverWFRoleId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalOrder;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovedDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApproverRemarks;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnReqDate;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnREQID;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnRequestingStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnApprovalStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnEmailGroupId;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnPhaseCode;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnPhaseRev;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn gclmnRequestedStatus;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand5;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand3;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand2;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand1;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
    }
}