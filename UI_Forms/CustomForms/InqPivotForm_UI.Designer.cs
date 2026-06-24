namespace AJM.UI_Forms.CustomForms
{
    partial class INQPIVOTFORM_UI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private DevExpress.XtraEditors.DateEdit dtpStartDate;
        private DevExpress.XtraEditors.DateEdit dtpEndDate;
        private DevExpress.XtraEditors.ComboBoxEdit cmbEmpType;
        private DevExpress.XtraEditors.SimpleButton btnPopulate;
        private DevExpress.XtraPivotGrid.PivotGridControl pivotGridControl1;

        // Pivot Grid Fields
        private DevExpress.XtraPivotGrid.PivotGridField fieldCountry;
        private DevExpress.XtraPivotGrid.PivotGridField fieldEmployee;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCount;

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
            dtpStartDate = new DevExpress.XtraEditors.DateEdit();
            dtpEndDate = new DevExpress.XtraEditors.DateEdit();
            cmbEmpType = new DevExpress.XtraEditors.ComboBoxEdit();
            btnPopulate = new DevExpress.XtraEditors.SimpleButton();
            pivotGridControl1 = new DevExpress.XtraPivotGrid.PivotGridControl();
            fieldCountry = new DevExpress.XtraPivotGrid.PivotGridField();
            fieldEmployee = new DevExpress.XtraPivotGrid.PivotGridField();
            fieldCount = new DevExpress.XtraPivotGrid.PivotGridField();
            btnExport = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)dtpStartDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpStartDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpEndDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtpEndDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbEmpType.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pivotGridControl1).BeginInit();
            SuspendLayout();
            // 
            // dtpStartDate
            // 
            dtpStartDate.EditValue = new DateTime(2026, 6, 15, 0, 0, 0, 0);
            dtpStartDate.Location = new Point(12, 12);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtpStartDate.Properties.CalendarView = DevExpress.XtraEditors.Repository.CalendarView.Classic;
            dtpStartDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            dtpStartDate.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.False;
            dtpStartDate.Size = new Size(150, 20);
            dtpStartDate.TabIndex = 0;
            // 
            // dtpEndDate
            // 
            dtpEndDate.EditValue = new DateTime(2026, 6, 15, 0, 0, 0, 0);
            dtpEndDate.Location = new Point(175, 12);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtpEndDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            dtpEndDate.Size = new Size(150, 20);
            dtpEndDate.TabIndex = 1;
            // 
            // cmbEmpType
            // 
            cmbEmpType.Location = new Point(340, 12);
            cmbEmpType.Name = "cmbEmpType";
            cmbEmpType.Properties.Items.AddRange(new object[] { "SalesManager", "SaleEngineer", "EstimationEngineer", "PMDEngineer" });
            cmbEmpType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbEmpType.Size = new Size(150, 20);
            cmbEmpType.TabIndex = 2;
            // 
            // btnPopulate
            // 
            btnPopulate.Location = new Point(505, 10);
            btnPopulate.Name = "btnPopulate";
            btnPopulate.Size = new Size(100, 24);
            btnPopulate.TabIndex = 3;
            btnPopulate.Text = "Populate";
            btnPopulate.Click += btnPopulate_Click;
            // 
            // pivotGridControl1
            // 
            pivotGridControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pivotGridControl1.Fields.AddRange(new DevExpress.XtraPivotGrid.PivotGridField[] { fieldCountry, fieldEmployee, fieldCount });
            pivotGridControl1.Location = new Point(12, 45);
            pivotGridControl1.Name = "pivotGridControl1";
            pivotGridControl1.OptionsView.ShowColumnGrandTotalHeader = false;
            pivotGridControl1.Size = new Size(720, 369);
            pivotGridControl1.TabIndex = 4;
            // 
            // fieldCountry
            // 
            fieldCountry.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            fieldCountry.AreaIndex = 0;
            fieldCountry.Caption = "Country Names:";
            fieldCountry.FieldName = "COUNTRYNAME";
            fieldCountry.Name = "fieldCountry";
            fieldCountry.Width = 150;
            // 
            // fieldEmployee
            // 
            fieldEmployee.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            fieldEmployee.AreaIndex = 0;
            fieldEmployee.Caption = "Employee:";
            fieldEmployee.FieldName = "EMPLOYEENAME";
            fieldEmployee.Name = "fieldEmployee";
            // 
            // fieldCount
            // 
            fieldCount.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            fieldCount.AreaIndex = 0;
            fieldCount.Caption = "Count of Quotation Number";
            fieldCount.FieldName = "INQUIRYID";
            fieldCount.Name = "fieldCount";
            fieldCount.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Count;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(611, 10);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(100, 24);
            btnExport.TabIndex = 5;
            btnExport.Text = "Export";
            btnExport.Click += btnExport_Click;
            // 
            // INQPIVOTFORM_UI
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 426);
            Controls.Add(btnExport);
            Controls.Add(pivotGridControl1);
            Controls.Add(btnPopulate);
            Controls.Add(cmbEmpType);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Name = "INQPIVOTFORM_UI";
            Text = "Quotation Matrix Report";
            ((System.ComponentModel.ISupportInitialize)dtpStartDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpStartDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpEndDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtpEndDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbEmpType.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pivotGridControl1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnExport;
    }
}