namespace AJM.UI_Forms
{
    partial class MTRREVISEDVIEWER_UI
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MTRREVISEDVIEWER_UI));
            spreadsheetControl1 = new DevExpress.XtraSpreadsheet.SpreadsheetControl();
            barManager1 = new DevExpress.XtraBars.BarManager(components);
            bar1 = new DevExpress.XtraBars.Bar();
            btnLoadJobs = new DevExpress.XtraBars.BarButtonItem();
            rbgJobsType = new DevExpress.XtraBars.BarEditItem();
            repositoryItemRadioGroup1 = new DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup();
            btniSave = new DevExpress.XtraBars.BarButtonItem();
            btniQuit = new DevExpress.XtraBars.BarButtonItem();
            bar3 = new DevExpress.XtraBars.Bar();
            barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            mtrSaveDialog = new DevExpress.XtraEditors.XtraSaveFileDialog(components);
            ((System.ComponentModel.ISupportInitialize)barManager1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemRadioGroup1).BeginInit();
            SuspendLayout();
            // 
            // spreadsheetControl1
            // 
            spreadsheetControl1.Dock = DockStyle.Fill;
            spreadsheetControl1.Location = new Point(0, 29);
            spreadsheetControl1.Margin = new Padding(3, 2, 3, 2);
            spreadsheetControl1.MenuManager = barManager1;
            spreadsheetControl1.Name = "spreadsheetControl1";
            spreadsheetControl1.Size = new Size(1122, 418);
            spreadsheetControl1.TabIndex = 0;
            spreadsheetControl1.Text = "spreadsheetControl1";
            // 
            // barManager1
            // 
            barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] { bar1, bar3 });
            barManager1.DockControls.Add(barDockControlTop);
            barManager1.DockControls.Add(barDockControlBottom);
            barManager1.DockControls.Add(barDockControlLeft);
            barManager1.DockControls.Add(barDockControlRight);
            barManager1.Form = this;
            barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { btniSave, btnLoadJobs, rbgJobsType, btniQuit });
            barManager1.MaxItemId = 4;
            barManager1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemRadioGroup1 });
            barManager1.StatusBar = bar3;
            // 
            // bar1
            // 
            bar1.BarName = "Tools";
            bar1.DockCol = 0;
            bar1.DockRow = 0;
            bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, btnLoadJobs, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle | DevExpress.XtraBars.BarLinkUserDefines.Width, rbgJobsType, "", false, true, true, 196, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, btniSave, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, btniQuit, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph) });
            bar1.OptionsBar.UseWholeRow = true;
            bar1.Text = "Tools";
            // 
            // btnLoadJobs
            // 
            btnLoadJobs.Caption = "Load Jobs";
            btnLoadJobs.Id = 1;
            btnLoadJobs.ImageOptions.Image = (Image)resources.GetObject("btnLoadJobs.ImageOptions.Image");
            btnLoadJobs.ImageOptions.LargeImage = (Image)resources.GetObject("btnLoadJobs.ImageOptions.LargeImage");
            btnLoadJobs.Name = "btnLoadJobs";
            btnLoadJobs.ItemClick += btnLoadJobs_ItemClick;
            // 
            // rbgJobsType
            // 
            rbgJobsType.Edit = repositoryItemRadioGroup1;
            rbgJobsType.EditValue = "Running";
            rbgJobsType.Id = 2;
            rbgJobsType.Name = "rbgJobsType";
            rbgJobsType.EditValueChanged += rbgJobsType_EditValueChanged;
            // 
            // repositoryItemRadioGroup1
            // 
            repositoryItemRadioGroup1.Columns = 2;
            repositoryItemRadioGroup1.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem("Running", "Running Jobs"), new DevExpress.XtraEditors.Controls.RadioGroupItem("SIC", "SIC Jobs") });
            repositoryItemRadioGroup1.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            repositoryItemRadioGroup1.Name = "repositoryItemRadioGroup1";
            // 
            // btniSave
            // 
            btniSave.Caption = "Save";
            btniSave.Id = 0;
            btniSave.ImageOptions.Image = (Image)resources.GetObject("btniSave.ImageOptions.Image");
            btniSave.ImageOptions.LargeImage = (Image)resources.GetObject("btniSave.ImageOptions.LargeImage");
            btniSave.Name = "btniSave";
            btniSave.ItemClick += btniSave_ItemClick;
            // 
            // btniQuit
            // 
            btniQuit.Caption = "Quit";
            btniQuit.Id = 3;
            btniQuit.ImageOptions.Image = (Image)resources.GetObject("btniQuit.ImageOptions.Image");
            btniQuit.ImageOptions.LargeImage = (Image)resources.GetObject("btniQuit.ImageOptions.LargeImage");
            btniQuit.Name = "btniQuit";
            btniQuit.ItemClick += btniQuit_ItemClick;
            // 
            // bar3
            // 
            bar3.BarName = "Status bar";
            bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            bar3.DockCol = 0;
            bar3.DockRow = 0;
            bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            bar3.OptionsBar.AllowQuickCustomization = false;
            bar3.OptionsBar.DrawDragBorder = false;
            bar3.OptionsBar.UseWholeRow = true;
            bar3.Text = "Status bar";
            // 
            // barDockControlTop
            // 
            barDockControlTop.CausesValidation = false;
            barDockControlTop.Dock = DockStyle.Top;
            barDockControlTop.Location = new Point(0, 0);
            barDockControlTop.Manager = barManager1;
            barDockControlTop.Margin = new Padding(3, 2, 3, 2);
            barDockControlTop.Size = new Size(1122, 29);
            // 
            // barDockControlBottom
            // 
            barDockControlBottom.CausesValidation = false;
            barDockControlBottom.Dock = DockStyle.Bottom;
            barDockControlBottom.Location = new Point(0, 447);
            barDockControlBottom.Manager = barManager1;
            barDockControlBottom.Margin = new Padding(3, 2, 3, 2);
            barDockControlBottom.Size = new Size(1122, 21);
            // 
            // barDockControlLeft
            // 
            barDockControlLeft.CausesValidation = false;
            barDockControlLeft.Dock = DockStyle.Left;
            barDockControlLeft.Location = new Point(0, 29);
            barDockControlLeft.Manager = barManager1;
            barDockControlLeft.Margin = new Padding(3, 2, 3, 2);
            barDockControlLeft.Size = new Size(0, 418);
            // 
            // barDockControlRight
            // 
            barDockControlRight.CausesValidation = false;
            barDockControlRight.Dock = DockStyle.Right;
            barDockControlRight.Location = new Point(1122, 29);
            barDockControlRight.Manager = barManager1;
            barDockControlRight.Margin = new Padding(3, 2, 3, 2);
            barDockControlRight.Size = new Size(0, 418);
            // 
            // mtrSaveDialog
            // 
            mtrSaveDialog.FileName = "Generated MTR Report";
            // 
            // MTRREVISEDVIEWER_UI
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 468);
            Controls.Add(spreadsheetControl1);
            Controls.Add(barDockControlLeft);
            Controls.Add(barDockControlRight);
            Controls.Add(barDockControlBottom);
            Controls.Add(barDockControlTop);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MTRREVISEDVIEWER_UI";
            Text = "MTRVIEWER_UI";
            ((System.ComponentModel.ISupportInitialize)barManager1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemRadioGroup1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DevExpress.XtraSpreadsheet.SpreadsheetControl spreadsheetControl1;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem btniSave;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem btnLoadJobs;
        private DevExpress.XtraEditors.XtraSaveFileDialog mtrSaveDialog;
        private DevExpress.XtraBars.BarEditItem rbgJobsType;
        private DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup repositoryItemRadioGroup1;
        private DevExpress.XtraBars.BarButtonItem btniQuit;
    }
}