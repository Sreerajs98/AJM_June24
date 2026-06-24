
/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/

namespace  Securities.UI_Forms
{
    partial class APPLICATION_UI
    {
    
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }    
    
        private void InitializeComponent()
        {
            this.lytBasePanel = new DevExpress.XtraLayout.LayoutControl();
            this.txtID = new DevExpress.XtraEditors.TextEdit();
            this.txtNAME = new DevExpress.XtraEditors.TextEdit();
            this.ckbISACTIVE = new DevExpress.XtraEditors.CheckEdit();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.btnQuit = new DevExpress.XtraEditors.SimpleButton();
            this.txtDESCRIPTION = new DevExpress.XtraEditors.MemoEdit();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this.btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            this.btnDelete = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.lytGpBasePanel = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciID = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciNAME = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciDESCRIPTION = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciISACTIVE = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUpdateButton = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).BeginInit();
            this.lytBasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNAME.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbISACTIVE.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDESCRIPTION.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciNAME)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDESCRIPTION)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciISACTIVE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdateButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lytBasePanel
            // 
            this.lytBasePanel.Controls.Add(this.txtID);
            this.lytBasePanel.Controls.Add(this.txtNAME);
            this.lytBasePanel.Controls.Add(this.ckbISACTIVE);
            this.lytBasePanel.Controls.Add(this.btnSearch);
            this.lytBasePanel.Controls.Add(this.btnQuit);
            this.lytBasePanel.Controls.Add(this.txtDESCRIPTION);
            this.lytBasePanel.Controls.Add(this.btnAdd);
            this.lytBasePanel.Controls.Add(this.btnUpdate);
            this.lytBasePanel.Controls.Add(this.btnDelete);
            this.lytBasePanel.Controls.Add(this.btnCancel);
            this.lytBasePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lytBasePanel.Location = new System.Drawing.Point(0, 0);
            this.lytBasePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lytBasePanel.Name = "lytBasePanel";
            this.lytBasePanel.Root = this.lytGpBasePanel;
            this.lytBasePanel.Size = new System.Drawing.Size(667, 337);
            this.lytBasePanel.TabIndex = 0;
            this.lytBasePanel.Text = "layoutControl1";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(94, 12);
            this.txtID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(457, 22);
            this.txtID.StyleController = this.lytBasePanel;
            this.txtID.TabIndex = 53;
            // 
            // txtNAME
            // 
            this.txtNAME.Location = new System.Drawing.Point(94, 38);
            this.txtNAME.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNAME.Name = "txtNAME";
            this.txtNAME.Size = new System.Drawing.Size(561, 22);
            this.txtNAME.StyleController = this.lytBasePanel;
            this.txtNAME.TabIndex = 54;
            // 
            // ckbISACTIVE
            // 
            this.ckbISACTIVE.AutoSizeInLayoutControl = true;
            this.ckbISACTIVE.Location = new System.Drawing.Point(637, 12);
            this.ckbISACTIVE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ckbISACTIVE.Name = "ckbISACTIVE";
            this.ckbISACTIVE.Properties.Caption = "";
            this.ckbISACTIVE.Size = new System.Drawing.Size(18, 19);
            this.ckbISACTIVE.StyleController = this.lytBasePanel;
            this.ckbISACTIVE.TabIndex = 56;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(94, 302);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(277, 23);
            this.btnSearch.StyleController = this.lytBasePanel;
            this.btnSearch.TabIndex = 42;
            this.btnSearch.Text = "Search Item";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Location = new System.Drawing.Point(375, 302);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(280, 23);
            this.btnQuit.StyleController = this.lytBasePanel;
            this.btnQuit.TabIndex = 47;
            this.btnQuit.Text = "Quit";
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // txtDESCRIPTION
            // 
            this.txtDESCRIPTION.Location = new System.Drawing.Point(94, 64);
            this.txtDESCRIPTION.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDESCRIPTION.Name = "txtDESCRIPTION";
            this.txtDESCRIPTION.Size = new System.Drawing.Size(561, 207);
            this.txtDESCRIPTION.StyleController = this.lytBasePanel;
            this.txtDESCRIPTION.TabIndex = 55;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(94, 275);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(132, 23);
            this.btnAdd.StyleController = this.lytBasePanel;
            this.btnAdd.TabIndex = 45;
            this.btnAdd.Text = "Add New";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(230, 275);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(141, 23);
            this.btnUpdate.StyleController = this.lytBasePanel;
            this.btnUpdate.TabIndex = 43;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(375, 275);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(118, 23);
            this.btnDelete.StyleController = this.lytBasePanel;
            this.btnDelete.TabIndex = 46;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(497, 275);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(158, 23);
            this.btnCancel.StyleController = this.lytBasePanel;
            this.btnCancel.TabIndex = 48;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lytGpBasePanel
            // 
            this.lytGpBasePanel.CustomizationFormText = "layoutGroupBasePanel";
            this.lytGpBasePanel.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lytGpBasePanel.GroupBordersVisible = false;
            this.lytGpBasePanel.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciID,
            this.lciNAME,
            this.lciDESCRIPTION,
            this.lciISACTIVE,
            this.layoutControlItem1,
            this.layoutControlItem3,
            this.layoutControlItem4,
            this.layoutControlItem5,
            this.lciUpdateButton,
            this.layoutControlItem6});
            this.lytGpBasePanel.Location = new System.Drawing.Point(0, 0);
            this.lytGpBasePanel.Name = "lytGpBasePanel";
            this.lytGpBasePanel.Size = new System.Drawing.Size(667, 337);
            this.lytGpBasePanel.Text = "lytGpBasePanel";
            this.lytGpBasePanel.TextVisible = false;
            // 
            // lciID
            // 
            this.lciID.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciID.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciID.Control = this.txtID;
            this.lciID.CustomizationFormText = "ID";
            this.lciID.Location = new System.Drawing.Point(0, 0);
            this.lciID.Name = "lciID";
            this.lciID.Size = new System.Drawing.Size(543, 26);
            this.lciID.Text = "ID";
            this.lciID.TextSize = new System.Drawing.Size(79, 16);
            // 
            // lciNAME
            // 
            this.lciNAME.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciNAME.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciNAME.Control = this.txtNAME;
            this.lciNAME.CustomizationFormText = "NAME";
            this.lciNAME.Location = new System.Drawing.Point(0, 26);
            this.lciNAME.Name = "lciNAME";
            this.lciNAME.Size = new System.Drawing.Size(647, 26);
            this.lciNAME.Text = "NAME";
            this.lciNAME.TextSize = new System.Drawing.Size(79, 16);
            // 
            // lciDESCRIPTION
            // 
            this.lciDESCRIPTION.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciDESCRIPTION.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciDESCRIPTION.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lciDESCRIPTION.Control = this.txtDESCRIPTION;
            this.lciDESCRIPTION.CustomizationFormText = "DESCRIPTION";
            this.lciDESCRIPTION.Location = new System.Drawing.Point(0, 52);
            this.lciDESCRIPTION.Name = "lciDESCRIPTION";
            this.lciDESCRIPTION.Size = new System.Drawing.Size(647, 211);
            this.lciDESCRIPTION.Text = "DESCRIPTION";
            this.lciDESCRIPTION.TextSize = new System.Drawing.Size(79, 16);
            // 
            // lciISACTIVE
            // 
            this.lciISACTIVE.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciISACTIVE.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciISACTIVE.Control = this.ckbISACTIVE;
            this.lciISACTIVE.CustomizationFormText = "ISACTIVE";
            this.lciISACTIVE.Location = new System.Drawing.Point(543, 0);
            this.lciISACTIVE.Name = "lciISACTIVE";
            this.lciISACTIVE.Size = new System.Drawing.Size(104, 26);
            this.lciISACTIVE.Text = "ISACTIVE";
            this.lciISACTIVE.TextSize = new System.Drawing.Size(79, 16);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.btnAdd;
            this.layoutControlItem1.CustomizationFormText = " ";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 263);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(218, 27);
            this.layoutControlItem1.Text = " ";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(79, 16);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.btnDelete;
            this.layoutControlItem3.CustomizationFormText = "layoutControlItem3";
            this.layoutControlItem3.Location = new System.Drawing.Point(363, 263);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(122, 27);
            this.layoutControlItem3.Text = "layoutControlItem3";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextToControlDistance = 0;
            this.layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.btnCancel;
            this.layoutControlItem4.CustomizationFormText = "layoutControlItem4";
            this.layoutControlItem4.Location = new System.Drawing.Point(485, 263);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(162, 27);
            this.layoutControlItem4.Text = "layoutControlItem4";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextToControlDistance = 0;
            this.layoutControlItem4.TextVisible = false;
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.btnQuit;
            this.layoutControlItem5.CustomizationFormText = "layoutControlItem5";
            this.layoutControlItem5.Location = new System.Drawing.Point(363, 290);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(284, 27);
            this.layoutControlItem5.Text = "layoutControlItem5";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem5.TextToControlDistance = 0;
            this.layoutControlItem5.TextVisible = false;
            // 
            // lciUpdateButton
            // 
            this.lciUpdateButton.Control = this.btnUpdate;
            this.lciUpdateButton.CustomizationFormText = "layoutControlItem2";
            this.lciUpdateButton.Location = new System.Drawing.Point(218, 263);
            this.lciUpdateButton.Name = "lciUpdateButton";
            this.lciUpdateButton.Size = new System.Drawing.Size(145, 27);
            this.lciUpdateButton.Text = "lciUpdateButton";
            this.lciUpdateButton.TextSize = new System.Drawing.Size(0, 0);
            this.lciUpdateButton.TextToControlDistance = 0;
            this.lciUpdateButton.TextVisible = false;
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.btnSearch;
            this.layoutControlItem6.CustomizationFormText = " ";
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 290);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(363, 27);
            this.layoutControlItem6.Text = " ";
            this.layoutControlItem6.TextSize = new System.Drawing.Size(79, 16);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem1.Location = new System.Drawing.Point(272, 322);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(140, 24);
            this.emptySpaceItem1.Text = "emptySpaceItem1";
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem2.Location = new System.Drawing.Point(0, 417);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(543, 24);
            this.emptySpaceItem2.Text = "emptySpaceItem2";
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // APPLICATION_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(667, 337);
            this.Controls.Add(this.lytBasePanel);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "APPLICATION_UI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "APPLICATION";
            this.Load += new System.EventHandler(this.APPLICATION_UI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lytBasePanel)).EndInit();
            this.lytBasePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNAME.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ckbISACTIVE.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDESCRIPTION.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lytGpBasePanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciNAME)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDESCRIPTION)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciISACTIVE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUpdateButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);

        }                
			 private DevExpress.XtraEditors.TextEdit txtID;
			 private DevExpress.XtraLayout.LayoutControlItem lciID;
			 private DevExpress.XtraEditors.TextEdit txtNAME;
             private DevExpress.XtraLayout.LayoutControlItem lciNAME;
			 private DevExpress.XtraLayout.LayoutControlItem lciDESCRIPTION;
			 private DevExpress.XtraEditors.CheckEdit ckbISACTIVE;
             private DevExpress.XtraLayout.LayoutControlItem lciISACTIVE;
        private DevExpress.XtraEditors.SimpleButton btnQuit;
        private DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        
        private DevExpress.XtraLayout.LayoutControl lytBasePanel;
        private DevExpress.XtraLayout.LayoutControlGroup lytGpBasePanel;
        private DevExpress.XtraEditors.MemoEdit txtDESCRIPTION;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem lciUpdateButton;
		
    }
}

     
