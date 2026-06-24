namespace AJM.UserControls
{
    partial class PhaseSearchUC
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
            this.gcPhaseSearch = new DevExpress.XtraGrid.GridControl();
            this.gvPhaseSearch = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PhaseSearchlayoutControl1ConvertedLayout = new DevExpress.XtraLayout.LayoutControl();
            this.lblStsChngDate = new DevExpress.XtraEditors.LabelControl();
            this.lblRevision = new DevExpress.XtraEditors.LabelControl();
            this.lblPhaseCode = new DevExpress.XtraEditors.LabelControl();
            this.lblFinanceStatus = new DevExpress.XtraEditors.LabelControl();
            this.lblPhaseStatus = new DevExpress.XtraEditors.LabelControl();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.gcPhaseSearchitem = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup3 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.gcPhaseSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPhaseSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PhaseSearchlayoutControl1ConvertedLayout)).BeginInit();
            this.PhaseSearchlayoutControl1ConvertedLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPhaseSearchitem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            this.SuspendLayout();
            // 
            // gcPhaseSearch
            // 
            this.gcPhaseSearch.Location = new System.Drawing.Point(7, 183);
            this.gcPhaseSearch.MainView = this.gvPhaseSearch;
            this.gcPhaseSearch.Name = "gcPhaseSearch";
            this.gcPhaseSearch.Size = new System.Drawing.Size(264, 581);
            this.gcPhaseSearch.TabIndex = 18;
            this.gcPhaseSearch.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPhaseSearch});
            this.gcPhaseSearch.DoubleClick += new System.EventHandler(this.gcPhaseSearch_DoubleClick);
            // 
            // gvPhaseSearch
            // 
            this.gvPhaseSearch.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gvPhaseSearch.GridControl = this.gcPhaseSearch;
            this.gvPhaseSearch.Name = "gvPhaseSearch";
            this.gvPhaseSearch.OptionsBehavior.Editable = false;
            this.gvPhaseSearch.OptionsBehavior.ReadOnly = true;
            this.gvPhaseSearch.OptionsDetail.ShowDetailTabs = false;
            this.gvPhaseSearch.OptionsDetail.SmartDetailExpand = false;
            this.gvPhaseSearch.OptionsView.ShowAutoFilterRow = true;
            this.gvPhaseSearch.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Phase Code";
            this.gridColumn1.FieldName = "PHASECODE";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // PhaseSearchlayoutControl1ConvertedLayout
            // 
            this.PhaseSearchlayoutControl1ConvertedLayout.Controls.Add(this.lblStsChngDate);
            this.PhaseSearchlayoutControl1ConvertedLayout.Controls.Add(this.lblRevision);
            this.PhaseSearchlayoutControl1ConvertedLayout.Controls.Add(this.lblPhaseCode);
            this.PhaseSearchlayoutControl1ConvertedLayout.Controls.Add(this.lblFinanceStatus);
            this.PhaseSearchlayoutControl1ConvertedLayout.Controls.Add(this.lblPhaseStatus);
            this.PhaseSearchlayoutControl1ConvertedLayout.Controls.Add(this.gcPhaseSearch);
            this.PhaseSearchlayoutControl1ConvertedLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PhaseSearchlayoutControl1ConvertedLayout.Location = new System.Drawing.Point(0, 0);
            this.PhaseSearchlayoutControl1ConvertedLayout.Name = "PhaseSearchlayoutControl1ConvertedLayout";
            this.PhaseSearchlayoutControl1ConvertedLayout.Root = this.layoutControlGroup1;
            this.PhaseSearchlayoutControl1ConvertedLayout.Size = new System.Drawing.Size(278, 771);
            this.PhaseSearchlayoutControl1ConvertedLayout.TabIndex = 19;
            // 
            // lblStsChngDate
            // 
            this.lblStsChngDate.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.lblStsChngDate.Appearance.Options.UseFont = true;
            this.lblStsChngDate.Location = new System.Drawing.Point(125, 124);
            this.lblStsChngDate.Name = "lblStsChngDate";
            this.lblStsChngDate.Size = new System.Drawing.Size(140, 16);
            this.lblStsChngDate.StyleController = this.PhaseSearchlayoutControl1ConvertedLayout;
            this.lblStsChngDate.TabIndex = 25;
            // 
            // lblRevision
            // 
            this.lblRevision.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.lblRevision.Appearance.Options.UseFont = true;
            this.lblRevision.Location = new System.Drawing.Point(125, 58);
            this.lblRevision.Name = "lblRevision";
            this.lblRevision.Size = new System.Drawing.Size(140, 16);
            this.lblRevision.StyleController = this.PhaseSearchlayoutControl1ConvertedLayout;
            this.lblRevision.TabIndex = 24;
            // 
            // lblPhaseCode
            // 
            this.lblPhaseCode.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.lblPhaseCode.Appearance.Options.UseFont = true;
            this.lblPhaseCode.Location = new System.Drawing.Point(125, 36);
            this.lblPhaseCode.Name = "lblPhaseCode";
            this.lblPhaseCode.Size = new System.Drawing.Size(140, 16);
            this.lblPhaseCode.StyleController = this.PhaseSearchlayoutControl1ConvertedLayout;
            this.lblPhaseCode.TabIndex = 23;
            // 
            // lblFinanceStatus
            // 
            this.lblFinanceStatus.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.lblFinanceStatus.Appearance.Options.UseFont = true;
            this.lblFinanceStatus.Location = new System.Drawing.Point(125, 102);
            this.lblFinanceStatus.Name = "lblFinanceStatus";
            this.lblFinanceStatus.Size = new System.Drawing.Size(140, 16);
            this.lblFinanceStatus.StyleController = this.PhaseSearchlayoutControl1ConvertedLayout;
            this.lblFinanceStatus.TabIndex = 22;
            // 
            // lblPhaseStatus
            // 
            this.lblPhaseStatus.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.lblPhaseStatus.Appearance.Options.UseFont = true;
            this.lblPhaseStatus.Location = new System.Drawing.Point(125, 80);
            this.lblPhaseStatus.Name = "lblPhaseStatus";
            this.lblPhaseStatus.Size = new System.Drawing.Size(140, 16);
            this.lblPhaseStatus.StyleController = this.PhaseSearchlayoutControl1ConvertedLayout;
            this.lblPhaseStatus.TabIndex = 21;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup2,
            this.layoutControlGroup3});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup1.Size = new System.Drawing.Size(278, 771);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.gcPhaseSearchitem});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 153);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup2.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup2.Size = new System.Drawing.Size(278, 618);
            this.layoutControlGroup2.Text = "Jobs Phase List";
            // 
            // gcPhaseSearchitem
            // 
            this.gcPhaseSearchitem.Control = this.gcPhaseSearch;
            this.gcPhaseSearchitem.Location = new System.Drawing.Point(0, 0);
            this.gcPhaseSearchitem.Name = "gcPhaseSearchitem";
            this.gcPhaseSearchitem.Size = new System.Drawing.Size(270, 587);
            this.gcPhaseSearchitem.TextSize = new System.Drawing.Size(0, 0);
            this.gcPhaseSearchitem.TextVisible = false;
            // 
            // layoutControlGroup3
            // 
            this.layoutControlGroup3.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem3,
            this.layoutControlItem4,
            this.layoutControlItem2,
            this.layoutControlItem1,
            this.layoutControlItem5});
            this.layoutControlGroup3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup3.Name = "layoutControlGroup3";
            this.layoutControlGroup3.OptionsItemText.TextToControlDistance = 4;
            this.layoutControlGroup3.Padding = new DevExpress.XtraLayout.Utils.Padding(6, 6, 6, 6);
            this.layoutControlGroup3.Size = new System.Drawing.Size(278, 153);
            this.layoutControlGroup3.Text = "Currently Selected Phase";
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.lblPhaseStatus;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 44);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(258, 22);
            this.layoutControlItem3.Text = "Phase Status ";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(108, 16);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.lblFinanceStatus;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 66);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(258, 22);
            this.layoutControlItem4.Text = "Finance Status";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(108, 16);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.lblPhaseCode;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(258, 22);
            this.layoutControlItem2.Text = "Phase Code";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(108, 16);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.lblRevision;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 22);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(258, 22);
            this.layoutControlItem1.Text = "Revision No ";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(108, 16);
            this.layoutControlItem1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.lblStsChngDate;
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 88);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(258, 22);
            this.layoutControlItem5.Text = "FinStsChange Date";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(108, 16);
            // 
            // PhaseSearchUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PhaseSearchlayoutControl1ConvertedLayout);
            this.Name = "PhaseSearchUC";
            this.Size = new System.Drawing.Size(278, 771);
            ((System.ComponentModel.ISupportInitialize)(this.gcPhaseSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPhaseSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PhaseSearchlayoutControl1ConvertedLayout)).EndInit();
            this.PhaseSearchlayoutControl1ConvertedLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPhaseSearchitem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcPhaseSearch;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPhaseSearch;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraLayout.LayoutControl PhaseSearchlayoutControl1ConvertedLayout;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.LayoutControlItem gcPhaseSearchitem;
        private DevExpress.XtraEditors.LabelControl lblRevision;
        private DevExpress.XtraEditors.LabelControl lblPhaseCode;
        private DevExpress.XtraEditors.LabelControl lblFinanceStatus;
        private DevExpress.XtraEditors.LabelControl lblPhaseStatus;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.LabelControl lblStsChngDate;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
    }
}
