namespace Securities.UI_Forms
{
    partial class SecurityAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SecurityAdmin));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btniAPPLICATION = new DevExpress.XtraBars.BarButtonItem();
            this.btniUSER = new DevExpress.XtraBars.BarButtonItem();
            this.btniAppUser = new DevExpress.XtraBars.BarButtonItem();
            this.btniRights = new DevExpress.XtraBars.BarButtonItem();
            this.btniRoles = new DevExpress.XtraBars.BarButtonItem();
            this.btniRoleRights = new DevExpress.XtraBars.BarButtonItem();
            this.btniUserRole = new DevExpress.XtraBars.BarButtonItem();
            this.btniLogin = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ApplicationButtonText = null;
            // 
            // 
            // 
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.ExpandCollapseItem.Name = "";
            this.ribbon.ExpandCollapseItem.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithoutText;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.btniAPPLICATION,
            this.btniUSER,
            this.btniAppUser,
            this.btniRights,
            this.btniRoles,
            this.btniRoleRights,
            this.btniUserRole,
            this.btniLogin});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 9;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbon.SelectedPage = this.ribbonPage1;
            this.ribbon.Size = new System.Drawing.Size(758, 144);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            // 
            // btniAPPLICATION
            // 
            this.btniAPPLICATION.Caption = "Application";
            this.btniAPPLICATION.Id = 1;
            this.btniAPPLICATION.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("btniAPPLICATION.LargeGlyph")));
            this.btniAPPLICATION.LargeWidth = 85;
            this.btniAPPLICATION.Name = "btniAPPLICATION";
            this.btniAPPLICATION.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniAPPLICATION_ItemClick);
            // 
            // btniUSER
            // 
            this.btniUSER.Caption = "USER";
            this.btniUSER.Id = 2;
            this.btniUSER.LargeGlyph = global::AJM.Properties.Resources.Users001_02;
            this.btniUSER.LargeWidth = 85;
            this.btniUSER.Name = "btniUSER";
            this.btniUSER.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniUSER_ItemClick);
            // 
            // btniAppUser
            // 
            this.btniAppUser.Caption = "ApplicationUser";
            this.btniAppUser.Id = 3;
            this.btniAppUser.LargeGlyph = global::AJM.Properties.Resources.checklist001_02;
            this.btniAppUser.LargeWidth = 85;
            this.btniAppUser.Name = "btniAppUser";
            this.btniAppUser.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniAppUser_ItemClick);
            // 
            // btniRights
            // 
            this.btniRights.Caption = "RightsInfo";
            this.btniRights.Id = 4;
            this.btniRights.LargeGlyph = global::AJM.Properties.Resources.lock003_021;
            this.btniRights.LargeWidth = 85;
            this.btniRights.Name = "btniRights";
            this.btniRights.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniRights_ItemClick);
            // 
            // btniRoles
            // 
            this.btniRoles.Caption = "Roles";
            this.btniRoles.Id = 5;
            this.btniRoles.LargeGlyph = global::AJM.Properties.Resources.Keys_001_02;
            this.btniRoles.LargeWidth = 85;
            this.btniRoles.Name = "btniRoles";
            this.btniRoles.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniRoles_ItemClick);
            // 
            // btniRoleRights
            // 
            this.btniRoleRights.Caption = "RoleRights";
            this.btniRoleRights.Id = 6;
            this.btniRoleRights.LargeGlyph = global::AJM.Properties.Resources.lock002_02;
            this.btniRoleRights.LargeWidth = 85;
            this.btniRoleRights.Name = "btniRoleRights";
            this.btniRoleRights.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniRoleRights_ItemClick);
            // 
            // btniUserRole
            // 
            this.btniUserRole.Caption = "UserRole";
            this.btniUserRole.Id = 7;
            this.btniUserRole.LargeGlyph = global::AJM.Properties.Resources.user_role_001;
            this.btniUserRole.LargeWidth = 85;
            this.btniUserRole.Name = "btniUserRole";
            this.btniUserRole.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniUserRole_ItemClick);
            // 
            // btniLogin
            // 
            this.btniLogin.Caption = "barButtonItem1";
            this.btniLogin.Id = 8;
            this.btniLogin.Name = "btniLogin";
            this.btniLogin.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btniLogin_ItemClick);
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "ribbonPage1";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.btniAPPLICATION);
            this.ribbonPageGroup1.ItemLinks.Add(this.btniUSER);
            this.ribbonPageGroup1.ItemLinks.Add(this.btniAppUser);
            this.ribbonPageGroup1.ItemLinks.Add(this.btniRoles);
            this.ribbonPageGroup1.ItemLinks.Add(this.btniRights);
            this.ribbonPageGroup1.ItemLinks.Add(this.btniRoleRights);
            this.ribbonPageGroup1.ItemLinks.Add(this.btniUserRole);
            this.ribbonPageGroup1.ItemLinks.Add(this.btniLogin);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "ribbonPageGroup1";
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 424);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(758, 25);
            // 
            // SecurityAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(758, 449);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.IsMdiContainer = true;
            this.Name = "SecurityAdmin";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "Security Administration";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem btniAPPLICATION;
        private DevExpress.XtraBars.BarButtonItem btniUSER;
        private DevExpress.XtraBars.BarButtonItem btniAppUser;
        private DevExpress.XtraBars.BarButtonItem btniRights;
        private DevExpress.XtraBars.BarButtonItem btniRoles;
        private DevExpress.XtraBars.BarButtonItem btniRoleRights;
        private DevExpress.XtraBars.BarButtonItem btniUserRole;
        private DevExpress.XtraBars.BarButtonItem btniLogin;
    }
}