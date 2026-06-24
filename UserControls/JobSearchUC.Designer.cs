namespace AJM.UserControls
{
    partial class JobSearchUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gcJobSearch = new DevExpress.XtraGrid.GridControl();
            this.gvJobSearch = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.JobSearchUClayoutControl1ConvertedLayout = new DevExpress.XtraLayout.LayoutControl();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.gcJobSearchitem = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.gcJobSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvJobSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.JobSearchUClayoutControl1ConvertedLayout)).BeginInit();
            this.JobSearchUClayoutControl1ConvertedLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcJobSearchitem)).BeginInit();
            this.SuspendLayout();
            // 
            // gcJobSearch
            // 
            this.gcJobSearch.Location = new System.Drawing.Point(9, 32);
            this.gcJobSearch.MainView = this.gvJobSearch;
            this.gcJobSearch.Name = "gcJobSearch";
            this.gcJobSearch.Size = new System.Drawing.Size(189, 434);
            this.gcJobSearch.TabIndex = 0;
            this.gcJobSearch.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvJobSearch});
            this.gcJobSearch.DoubleClick += new System.EventHandler(this.gcJobSearch_DoubleClick);
            // 
            // gvJobSearch
            // 
            this.gvJobSearch.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gvJobSearch.GridControl = this.gcJobSearch;
            this.gvJobSearch.Name = "gvJobSearch";
            this.gvJobSearch.OptionsBehavior.Editable = false;
            this.gvJobSearch.OptionsBehavior.ReadOnly = true;
            this.gvJobSearch.OptionsDetail.ShowDetailTabs = false;
            this.gvJobSearch.OptionsDetail.SmartDetailExpand = false;
            this.gvJobSearch.OptionsView.ShowAutoFilterRow = true;
            this.gvJobSearch.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Job Code";
            this.gridColumn1.FieldName = "JOBCODE";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // JobSearchUClayoutControl1ConvertedLayout
            // 
            this.JobSearchUClayoutControl1ConvertedLayout.Controls.Add(this.gcJobSearch);
            this.JobSearchUClayoutControl1ConvertedLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JobSearchUClayoutControl1ConvertedLayout.Location = new System.Drawing.Point(0, 0);
            this.JobSearchUClayoutControl1ConvertedLayout.Name = "JobSearchUClayoutControl1ConvertedLayout";
            this.JobSearchUClayoutControl1ConvertedLayout.Root = this.layoutControlGroup1;
            this.JobSearchUClayoutControl1ConvertedLayout.Size = new System.Drawing.Size(207, 475);
            this.JobSearchUClayoutControl1ConvertedLayout.TabIndex = 19;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup2});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(1, 1, 1, 1);
            this.layoutControlGroup1.Size = new System.Drawing.Size(207, 475);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.gcJobSearchitem});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Padding = new DevExpress.XtraLayout.Utils.Padding(1, 1, 1, 1);
            this.layoutControlGroup2.Size = new System.Drawing.Size(205, 473);
            this.layoutControlGroup2.Text = "Jobs List";
            // 
            // gcJobSearchitem
            // 
            this.gcJobSearchitem.Control = this.gcJobSearch;
            this.gcJobSearchitem.Location = new System.Drawing.Point(0, 0);
            this.gcJobSearchitem.Name = "gcJobSearchitem";
            this.gcJobSearchitem.Size = new System.Drawing.Size(195, 440);
            this.gcJobSearchitem.TextSize = new System.Drawing.Size(0, 0);
            this.gcJobSearchitem.TextVisible = false;
            // 
            // JobSearchUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.JobSearchUClayoutControl1ConvertedLayout);
            this.Name = "JobSearchUC";
            this.Size = new System.Drawing.Size(207, 475);
            ((System.ComponentModel.ISupportInitialize)(this.gcJobSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvJobSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.JobSearchUClayoutControl1ConvertedLayout)).EndInit();
            this.JobSearchUClayoutControl1ConvertedLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcJobSearchitem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcJobSearch;
        private DevExpress.XtraGrid.Views.Grid.GridView gvJobSearch;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraLayout.LayoutControl JobSearchUClayoutControl1ConvertedLayout;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.LayoutControlItem gcJobSearchitem;
    }
}
