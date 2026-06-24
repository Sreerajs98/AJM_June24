namespace AJM.UserControls
{
    partial class ActivityPlannerUC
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActivityPlannerUC));
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            gcDrawingsPlan = new DevExpress.XtraGrid.GridControl();
            gvDrawingsPlan = new DevExpress.XtraGrid.Views.Grid.GridView();
            gclmnSourceCode = new DevExpress.XtraGrid.Columns.GridColumn();
            gclmnSourceRev = new DevExpress.XtraGrid.Columns.GridColumn();
            gclmnBRFRev = new DevExpress.XtraGrid.Columns.GridColumn();
            gclmnActivity = new DevExpress.XtraGrid.Columns.GridColumn();
            gclmnActivityActionId = new DevExpress.XtraGrid.Columns.GridColumn();
            gclmnActionDate = new DevExpress.XtraGrid.Columns.GridColumn();
            gclmnInitiatingDept = new DevExpress.XtraGrid.Columns.GridColumn();
            gclmnRecipientDept = new DevExpress.XtraGrid.Columns.GridColumn();
            barManager1 = new DevExpress.XtraBars.BarManager(components);
            bar1 = new DevExpress.XtraBars.Bar();
            btniAddNew = new DevExpress.XtraBars.BarButtonItem();
            standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gcDrawingsPlan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvDrawingsPlan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)barManager1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(gcDrawingsPlan);
            layoutControl1.Controls.Add(standaloneBarDockControl1);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 0);
            layoutControl1.Margin = new Padding(3, 2, 3, 2);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.Root = layoutControlGroup1;
            layoutControl1.Size = new Size(877, 458);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // gcDrawingsPlan
            // 
            gcDrawingsPlan.EmbeddedNavigator.Margin = new Padding(3, 2, 3, 2);
            gcDrawingsPlan.Location = new Point(2, 31);
            gcDrawingsPlan.MainView = gvDrawingsPlan;
            gcDrawingsPlan.Margin = new Padding(3, 2, 3, 2);
            gcDrawingsPlan.MenuManager = barManager1;
            gcDrawingsPlan.Name = "gcDrawingsPlan";
            gcDrawingsPlan.Size = new Size(873, 425);
            gcDrawingsPlan.TabIndex = 27;
            gcDrawingsPlan.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvDrawingsPlan });
            // 
            // gvDrawingsPlan
            // 
            gvDrawingsPlan.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gclmnSourceCode, gclmnSourceRev, gclmnBRFRev, gclmnActivity, gclmnActivityActionId, gclmnActionDate, gclmnInitiatingDept, gclmnRecipientDept });
            gvDrawingsPlan.DetailHeight = 284;
            gvDrawingsPlan.GridControl = gcDrawingsPlan;
            gvDrawingsPlan.GroupCount = 1;
            gvDrawingsPlan.Name = "gvDrawingsPlan";
            gvDrawingsPlan.OptionsBehavior.AutoExpandAllGroups = true;
            gvDrawingsPlan.OptionsBehavior.Editable = false;
            gvDrawingsPlan.OptionsBehavior.ReadOnly = true;
            gvDrawingsPlan.OptionsEditForm.PopupEditFormWidth = 686;
            gvDrawingsPlan.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] { new DevExpress.XtraGrid.Columns.GridColumnSortInfo(gclmnBRFRev, DevExpress.Data.ColumnSortOrder.Ascending) });
            gvDrawingsPlan.PopupMenuShowing += gvDrawingsPlan_PopupMenuShowing;
            // 
            // gclmnSourceCode
            // 
            gclmnSourceCode.Caption = "Source Code";
            gclmnSourceCode.FieldName = "SOURCECODE";
            gclmnSourceCode.MinWidth = 17;
            gclmnSourceCode.Name = "gclmnSourceCode";
            gclmnSourceCode.Visible = true;
            gclmnSourceCode.VisibleIndex = 0;
            gclmnSourceCode.Width = 126;
            // 
            // gclmnSourceRev
            // 
            gclmnSourceRev.Caption = "Source Rev";
            gclmnSourceRev.FieldName = "SOURCEREV";
            gclmnSourceRev.MinWidth = 17;
            gclmnSourceRev.Name = "gclmnSourceRev";
            gclmnSourceRev.Width = 100;
            // 
            // gclmnBRFRev
            // 
            gclmnBRFRev.AppearanceCell.Options.UseTextOptions = true;
            gclmnBRFRev.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gclmnBRFRev.AppearanceHeader.Options.UseTextOptions = true;
            gclmnBRFRev.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gclmnBRFRev.Caption = "BRF Revision";
            gclmnBRFRev.FieldName = "BRF_REVNO";
            gclmnBRFRev.MinWidth = 17;
            gclmnBRFRev.Name = "gclmnBRFRev";
            gclmnBRFRev.Visible = true;
            gclmnBRFRev.VisibleIndex = 2;
            gclmnBRFRev.Width = 64;
            // 
            // gclmnActivity
            // 
            gclmnActivity.Caption = "Activity";
            gclmnActivity.FieldName = "ACTIVITYID";
            gclmnActivity.MinWidth = 17;
            gclmnActivity.Name = "gclmnActivity";
            gclmnActivity.Visible = true;
            gclmnActivity.VisibleIndex = 1;
            gclmnActivity.Width = 118;
            // 
            // gclmnActivityActionId
            // 
            gclmnActivityActionId.Caption = "Activity Action";
            gclmnActivityActionId.FieldName = "ACTIVITYACTIONID";
            gclmnActivityActionId.MinWidth = 17;
            gclmnActivityActionId.Name = "gclmnActivityActionId";
            gclmnActivityActionId.Visible = true;
            gclmnActivityActionId.VisibleIndex = 2;
            gclmnActivityActionId.Width = 145;
            // 
            // gclmnActionDate
            // 
            gclmnActionDate.Caption = "Action Date";
            gclmnActionDate.FieldName = "ACTIONDATE";
            gclmnActionDate.MinWidth = 17;
            gclmnActionDate.Name = "gclmnActionDate";
            gclmnActionDate.Visible = true;
            gclmnActionDate.VisibleIndex = 3;
            gclmnActionDate.Width = 111;
            // 
            // gclmnInitiatingDept
            // 
            gclmnInitiatingDept.Caption = "Initiating Dept";
            gclmnInitiatingDept.FieldName = "INITIATINGDEPT";
            gclmnInitiatingDept.MinWidth = 17;
            gclmnInitiatingDept.Name = "gclmnInitiatingDept";
            gclmnInitiatingDept.Visible = true;
            gclmnInitiatingDept.VisibleIndex = 4;
            gclmnInitiatingDept.Width = 115;
            // 
            // gclmnRecipientDept
            // 
            gclmnRecipientDept.Caption = "Recipient Dept";
            gclmnRecipientDept.FieldName = "RECIPIENTDEPT";
            gclmnRecipientDept.MinWidth = 17;
            gclmnRecipientDept.Name = "gclmnRecipientDept";
            gclmnRecipientDept.Width = 141;
            // 
            // barManager1
            // 
            barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] { bar1 });
            barManager1.DockControls.Add(barDockControlTop);
            barManager1.DockControls.Add(barDockControlBottom);
            barManager1.DockControls.Add(barDockControlLeft);
            barManager1.DockControls.Add(barDockControlRight);
            barManager1.DockControls.Add(standaloneBarDockControl1);
            barManager1.Form = this;
            barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { btniAddNew });
            barManager1.MaxItemId = 2;
            // 
            // bar1
            // 
            bar1.BarName = "Custom 2";
            bar1.DockCol = 0;
            bar1.DockRow = 0;
            bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Standalone;
            bar1.FloatLocation = new Point(292, 182);
            bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, btniAddNew, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph) });
            bar1.OptionsBar.UseWholeRow = true;
            bar1.StandaloneBarDockControl = standaloneBarDockControl1;
            bar1.Text = "Custom 2";
            // 
            // btniAddNew
            // 
            btniAddNew.Caption = "Add New";
            btniAddNew.Id = 1;
            btniAddNew.ImageOptions.Image = (Image)resources.GetObject("btniAddNew.ImageOptions.Image");
            btniAddNew.ImageOptions.LargeImage = (Image)resources.GetObject("btniAddNew.ImageOptions.LargeImage");
            btniAddNew.Name = "btniAddNew";
            btniAddNew.ItemClick += btniAddNew_ItemClick;
            // 
            // standaloneBarDockControl1
            // 
            standaloneBarDockControl1.CausesValidation = false;
            standaloneBarDockControl1.Location = new Point(2, 2);
            standaloneBarDockControl1.Manager = barManager1;
            standaloneBarDockControl1.Margin = new Padding(3, 2, 3, 2);
            standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            standaloneBarDockControl1.Size = new Size(873, 29);
            standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // barDockControlTop
            // 
            barDockControlTop.CausesValidation = false;
            barDockControlTop.Dock = DockStyle.Top;
            barDockControlTop.Location = new Point(0, 0);
            barDockControlTop.Manager = barManager1;
            barDockControlTop.Margin = new Padding(3, 2, 3, 2);
            barDockControlTop.Size = new Size(877, 0);
            // 
            // barDockControlBottom
            // 
            barDockControlBottom.CausesValidation = false;
            barDockControlBottom.Dock = DockStyle.Bottom;
            barDockControlBottom.Location = new Point(0, 458);
            barDockControlBottom.Manager = barManager1;
            barDockControlBottom.Margin = new Padding(3, 2, 3, 2);
            barDockControlBottom.Size = new Size(877, 0);
            // 
            // barDockControlLeft
            // 
            barDockControlLeft.CausesValidation = false;
            barDockControlLeft.Dock = DockStyle.Left;
            barDockControlLeft.Location = new Point(0, 0);
            barDockControlLeft.Manager = barManager1;
            barDockControlLeft.Margin = new Padding(3, 2, 3, 2);
            barDockControlLeft.Size = new Size(0, 458);
            // 
            // barDockControlRight
            // 
            barDockControlRight.CausesValidation = false;
            barDockControlRight.Dock = DockStyle.Right;
            barDockControlRight.Location = new Point(877, 0);
            barDockControlRight.Manager = barManager1;
            barDockControlRight.Margin = new Padding(3, 2, 3, 2);
            barDockControlRight.Size = new Size(0, 458);
            // 
            // layoutControlGroup1
            // 
            layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutControlGroup1.GroupBordersVisible = false;
            layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2 });
            layoutControlGroup1.Name = "layoutControlGroup1";
            layoutControlGroup1.OptionsItemText.TextToControlDistance = 4;
            layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            layoutControlGroup1.Size = new Size(877, 458);
            layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = standaloneBarDockControl1;
            layoutControlItem1.Location = new Point(0, 0);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            layoutControlItem1.Size = new Size(873, 29);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = gcDrawingsPlan;
            layoutControlItem2.Location = new Point(0, 29);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            layoutControlItem2.Size = new Size(873, 425);
            layoutControlItem2.TextVisible = false;
            // 
            // ActivityPlannerUC
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl1);
            Controls.Add(barDockControlLeft);
            Controls.Add(barDockControlRight);
            Controls.Add(barDockControlBottom);
            Controls.Add(barDockControlTop);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ActivityPlannerUC";
            Size = new Size(877, 458);
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gcDrawingsPlan).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvDrawingsPlan).EndInit();
            ((System.ComponentModel.ISupportInitialize)barManager1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.GridControl gcDrawingsPlan;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDrawingsPlan;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnSourceCode;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnBRFRev;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnActivity;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnActivityActionId;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnInitiatingDept;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnSourceRev;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem btniAddNew;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnActionDate;
        private DevExpress.XtraGrid.Columns.GridColumn gclmnRecipientDept;
    }
}
