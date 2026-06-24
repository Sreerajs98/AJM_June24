namespace Securities.UI_Forms
{
    partial class ROLESCAROUSAL_UI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ROLESCAROUSAL_UI));
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.lvCarousal = new DevExpress.XtraGrid.Views.Layout.LayoutView();
            this.lvClmnROLENAME = new DevExpress.XtraGrid.Columns.LayoutViewColumn();
            this.layoutViewField_layoutViewColumn1 = new DevExpress.XtraGrid.Views.Layout.LayoutViewField();
            this.lvclmnROLEIMAGE = new DevExpress.XtraGrid.Columns.LayoutViewColumn();
            this.repositoryItemPictureEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit();
            this.layoutViewField_layoutViewColumn2 = new DevExpress.XtraGrid.Views.Layout.LayoutViewField();
            this.layoutViewCard1 = new DevExpress.XtraGrid.Views.Layout.LayoutViewCard();
            this.imageCollection1 = new DevExpress.Utils.ImageCollection(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lvCarousal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewField_layoutViewColumn1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemPictureEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewField_layoutViewColumn2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewCard1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageCollection1)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.lvCarousal;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemPictureEdit1});
            this.gridControl1.Size = new System.Drawing.Size(644, 421);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.lvCarousal});
            // 
            // lvCarousal
            // 
            this.lvCarousal.Appearance.ViewBackground.Options.UseBackColor = true;
            this.lvCarousal.CardHorzInterval = 11;
            this.lvCarousal.Columns.AddRange(new DevExpress.XtraGrid.Columns.LayoutViewColumn[] {
            this.lvClmnROLENAME,
            this.lvclmnROLEIMAGE});
            this.lvCarousal.GridControl = this.gridControl1;
            this.lvCarousal.Name = "lvCarousal";
            this.lvCarousal.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.lvCarousal.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.lvCarousal.OptionsBehavior.Editable = false;
            this.lvCarousal.OptionsBehavior.ScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never;
            this.lvCarousal.OptionsCarouselMode.FrameCount = 300;
            this.lvCarousal.OptionsCarouselMode.PitchAngle = 8F;
            this.lvCarousal.OptionsCarouselMode.Radius = 250;
            this.lvCarousal.OptionsCarouselMode.RollAngle = 135F;
            this.lvCarousal.OptionsFilter.AllowColumnMRUFilterList = false;
            this.lvCarousal.OptionsFilter.AllowFilterEditor = false;
            this.lvCarousal.OptionsFilter.AllowMRUFilterList = false;
            this.lvCarousal.OptionsView.AnimationType = DevExpress.XtraGrid.Views.Base.GridAnimationType.AnimateAllContent;
            this.lvCarousal.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.lvCarousal.OptionsView.ShowHeaderPanel = false;
            this.lvCarousal.OptionsView.ShowViewCaption = true;
            this.lvCarousal.OptionsView.ViewMode = DevExpress.XtraGrid.Views.Layout.LayoutViewMode.Carousel;
            this.lvCarousal.TemplateCard = this.layoutViewCard1;
            this.lvCarousal.ViewCaption = "Role Selection Manager";
            this.lvCarousal.DoubleClick += new System.EventHandler(this.lvCarousal_DoubleClick);
            // 
            // lvClmnROLENAME
            // 
            this.lvClmnROLENAME.Caption = "Role";
            this.lvClmnROLENAME.FieldName = "ROLE_NAME";
            this.lvClmnROLENAME.LayoutViewField = this.layoutViewField_layoutViewColumn1;
            this.lvClmnROLENAME.Name = "lvClmnROLENAME";
            // 
            // layoutViewField_layoutViewColumn1
            // 
            this.layoutViewField_layoutViewColumn1.EditorPreferredWidth = 137;
            this.layoutViewField_layoutViewColumn1.Location = new System.Drawing.Point(0, 0);
            this.layoutViewField_layoutViewColumn1.Name = "layoutViewField_layoutViewColumn1";
            this.layoutViewField_layoutViewColumn1.Size = new System.Drawing.Size(180, 20);
            this.layoutViewField_layoutViewColumn1.TextSize = new System.Drawing.Size(34, 13);
            this.layoutViewField_layoutViewColumn1.TextToControlDistance = 5;
            // 
            // lvclmnROLEIMAGE
            // 
            this.lvclmnROLEIMAGE.AppearanceCell.Options.UseTextOptions = true;
            this.lvclmnROLEIMAGE.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lvclmnROLEIMAGE.AppearanceHeader.Options.UseTextOptions = true;
            this.lvclmnROLEIMAGE.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lvclmnROLEIMAGE.Caption = "Image";
            this.lvclmnROLEIMAGE.ColumnEdit = this.repositoryItemPictureEdit1;
            this.lvclmnROLEIMAGE.FieldName = "ROLE_PHOTO";
            this.lvclmnROLEIMAGE.LayoutViewField = this.layoutViewField_layoutViewColumn2;
            this.lvclmnROLEIMAGE.Name = "lvclmnROLEIMAGE";
            // 
            // repositoryItemPictureEdit1
            // 
            this.repositoryItemPictureEdit1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.repositoryItemPictureEdit1.Name = "repositoryItemPictureEdit1";
            // 
            // layoutViewField_layoutViewColumn2
            // 
            this.layoutViewField_layoutViewColumn2.EditorPreferredWidth = 137;
            this.layoutViewField_layoutViewColumn2.Location = new System.Drawing.Point(0, 20);
            this.layoutViewField_layoutViewColumn2.Name = "layoutViewField_layoutViewColumn2";
            this.layoutViewField_layoutViewColumn2.Size = new System.Drawing.Size(180, 26);
            this.layoutViewField_layoutViewColumn2.TextSize = new System.Drawing.Size(34, 13);
            this.layoutViewField_layoutViewColumn2.TextToControlDistance = 5;
            // 
            // layoutViewCard1
            // 
            this.layoutViewCard1.CustomizationFormText = "TemplateCard";
            this.layoutViewCard1.ExpandButtonLocation = DevExpress.Utils.GroupElementLocation.AfterText;
            this.layoutViewCard1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutViewField_layoutViewColumn1,
            this.layoutViewField_layoutViewColumn2});
            this.layoutViewCard1.Name = "layoutViewCard1";
            this.layoutViewCard1.OptionsItemText.TextToControlDistance = 5;
            this.layoutViewCard1.Text = "TemplateCard";
            // 
            // imageCollection1
            // 
            this.imageCollection1.ImageSize = new System.Drawing.Size(128, 128);
            this.imageCollection1.ImageStream = ((DevExpress.Utils.ImageCollectionStreamer)(resources.GetObject("imageCollection1.ImageStream")));
            this.imageCollection1.Images.SetKeyName(0, "UsersGroup006.png");
            this.imageCollection1.Images.SetKeyName(1, "people.png");
            this.imageCollection1.Images.SetKeyName(2, "UsersGroup001.png");
            this.imageCollection1.Images.SetKeyName(3, "UsersGroup002.png");
            this.imageCollection1.Images.SetKeyName(4, "UsersGroup003.png");
            this.imageCollection1.Images.SetKeyName(5, "UsersGroup005.png");
            // 
            // ROLESCAROUSAL_UI
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(644, 421);
            this.Controls.Add(this.gridControl1);
            this.Name = "ROLESCAROUSAL_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ROLESCAROUSAL_UI";
            this.Load += new System.EventHandler(this.ROLESCAROUSAL_UI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lvCarousal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewField_layoutViewColumn1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemPictureEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewField_layoutViewColumn2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewCard1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageCollection1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Layout.LayoutView lvCarousal;
        private DevExpress.XtraGrid.Columns.LayoutViewColumn lvClmnROLENAME;
        private DevExpress.XtraGrid.Columns.LayoutViewColumn lvclmnROLEIMAGE;
        private DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit repositoryItemPictureEdit1;
        private DevExpress.Utils.ImageCollection imageCollection1;
        private DevExpress.XtraGrid.Views.Layout.LayoutViewField layoutViewField_layoutViewColumn1;
        private DevExpress.XtraGrid.Views.Layout.LayoutViewField layoutViewField_layoutViewColumn2;
        private DevExpress.XtraGrid.Views.Layout.LayoutViewCard layoutViewCard1;
    }
}