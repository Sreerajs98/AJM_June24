namespace AJM
{
    partial class XtraForm1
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
            spreadsheetControl1 = new DevExpress.XtraSpreadsheet.SpreadsheetControl();
            SuspendLayout();
            // 
            // spreadsheetControl1
            // 
            spreadsheetControl1.Location = new Point(43, 115);
            spreadsheetControl1.Name = "spreadsheetControl1";
            spreadsheetControl1.Size = new Size(400, 200);
            spreadsheetControl1.TabIndex = 0;
            spreadsheetControl1.Text = "spreadsheetControl1";
            // 
            // XtraForm1
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(670, 466);
            Controls.Add(spreadsheetControl1);
            Name = "XtraForm1";
            Text = "XtraForm1";
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraSpreadsheet.SpreadsheetControl spreadsheetControl1;
    }
}