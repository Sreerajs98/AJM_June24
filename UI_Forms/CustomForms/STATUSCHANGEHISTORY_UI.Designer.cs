namespace AJM.UI_Forms.CustomForms
{
    partial class STATUSCHANGEHISTORY_UI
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
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.gcStatusChangeHistory = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gvStatusChangeHistory = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.gclmnPriorState = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnNewState = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gclmnSource = new DevExpress.XtraGrid.Columns.GridColumn();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcStatusChangeHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvStatusChangeHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.gcStatusChangeHistory);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1073, 478);
            this.xtraTabPage1.Text = "Status Change History";
            // 
            // gcStatusChangeHistory
            // 
            this.gcStatusChangeHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcStatusChangeHistory.Location = new System.Drawing.Point(0, 0);
            this.gcStatusChangeHistory.MainView = this.gvStatusChangeHistory;
            this.gcStatusChangeHistory.Name = "gcStatusChangeHistory";
            this.gcStatusChangeHistory.Size = new System.Drawing.Size(1073, 478);
            this.gcStatusChangeHistory.TabIndex = 0;
            this.gcStatusChangeHistory.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvStatusChangeHistory});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.gcStatusChangeHistory;
            this.gridView1.Name = "gridView1";
            // 
            // gvStatusChangeHistory
            // 
            this.gvStatusChangeHistory.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gclmnPriorState,
            this.gclmnNewState,
            this.gridColumn3,
            this.gridColumn4,
            this.gclmnSource});
            this.gvStatusChangeHistory.GridControl = this.gcStatusChangeHistory;
            this.gvStatusChangeHistory.Name = "gvStatusChangeHistory";
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.PaintStyleName = "PropertyView";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(1075, 502);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1});
            // 
            // gclmnPriorState
            // 
            this.gclmnPriorState.Caption = "Prior State";
            this.gclmnPriorState.FieldName = "PRIORSTATEID";
            this.gclmnPriorState.Name = "gclmnPriorState";
            this.gclmnPriorState.Visible = true;
            this.gclmnPriorState.VisibleIndex = 0;
            // 
            // gclmnNewState
            // 
            this.gclmnNewState.Caption = "New State";
            this.gclmnNewState.FieldName = "NEWSTATEID";
            this.gclmnNewState.Name = "gclmnNewState";
            this.gclmnNewState.Visible = true;
            this.gclmnNewState.VisibleIndex = 1;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "State Change Date";
            this.gridColumn3.FieldName = "STATECHANGEDATE";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Remarks";
            this.gridColumn4.FieldName = "REMARKS";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            // 
            // gclmnSource
            // 
            this.gclmnSource.Caption = "Source";
            this.gclmnSource.FieldName = "SOURCECODE";
            this.gclmnSource.Name = "gclmnSource";
            this.gclmnSource.Visible = true;
            this.gclmnSource.VisibleIndex = 4;
            // 
            // STATUSCHANGEHISTORY_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1075, 502);
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "STATUSCHANGEHISTORY_UI";
            this.Text = "STATUSCHANGEHISTORY_UI";
            this.Load += new System.EventHandler(this.STATUSCHANGEHISTORY_UI_Load);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcStatusChangeHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvStatusChangeHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraGrid.GridControl gcStatusChangeHistory;
        private DevExpress.XtraGrid.Views.Grid.GridView gvStatusChangeHistory;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnPriorState;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnNewState;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnSource;

    }
}