namespace SplashScreenThreaded
{
    partial class SplashScreenForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SplashScreenForm));
            label1 = new DevExpress.XtraEditors.LabelControl();
            progressBar1 = new DevExpress.XtraEditors.MarqueeProgressBarControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)progressBar1.Properties).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Appearance.BackColor = Color.Transparent;
            label1.Appearance.Font = new Font("Calibri", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Appearance.ForeColor = Color.White;
            label1.Appearance.Options.UseBackColor = true;
            label1.Appearance.Options.UseFont = true;
            label1.Appearance.Options.UseForeColor = true;
            label1.Location = new Point(76, 240);
            label1.Name = "label1";
            label1.Size = new Size(118, 14);
            label1.TabIndex = 3;
            label1.Text = "Initializing Application...";
            label1.UseWaitCursor = true;
            label1.Click += label1_Click;
            // 
            // progressBar1
            // 
            progressBar1.EditValue = 0;
            progressBar1.Location = new Point(76, 259);
            progressBar1.Name = "progressBar1";
            progressBar1.Properties.StartColor = SystemColors.Info;
            progressBar1.Size = new Size(163, 15);
            progressBar1.TabIndex = 4;
            progressBar1.UseWaitCursor = true;
            progressBar1.EditValueChanged += progressBar1_EditValueChanged;
            // 
            // labelControl1
            // 
            labelControl1.Appearance.BackColor = Color.Transparent;
            labelControl1.Appearance.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelControl1.Appearance.ForeColor = Color.WhiteSmoke;
            labelControl1.Appearance.Options.UseBackColor = true;
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseForeColor = true;
            labelControl1.Location = new Point(12, 12);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(227, 16);
            labelControl1.TabIndex = 5;
            labelControl1.Text = "Acero Jobs Management System";
            labelControl1.UseWaitCursor = true;
            // 
            // labelControl2
            // 
            labelControl2.Appearance.BackColor = Color.Transparent;
            labelControl2.Appearance.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelControl2.Appearance.ForeColor = Color.WhiteSmoke;
            labelControl2.Appearance.Options.UseBackColor = true;
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Appearance.Options.UseForeColor = true;
            labelControl2.Location = new Point(76, 211);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(57, 25);
            labelControl2.TabIndex = 6;
            labelControl2.Text = "A J M";
            labelControl2.UseWaitCursor = true;
            labelControl2.Click += labelControl2_Click;
            // 
            // SplashScreenForm
            // 
            Appearance.BackColor = SystemColors.ButtonHighlight;
            Appearance.Options.UseBackColor = true;
            AutoScaleMode = AutoScaleMode.None;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackgroundImageLayoutStore = ImageLayout.Stretch;
            BackgroundImageStore = (Image)resources.GetObject("$this.BackgroundImageStore");
            ClientSize = new Size(446, 286);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(progressBar1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "SplashScreenForm";
            Opacity = 0.75D;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SplashForm";
            TopMost = true;
            UseWaitCursor = true;
            FormClosing += SplashForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)progressBar1.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.MarqueeProgressBarControl progressBar1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
    }
}