using System;
using System.Windows.Forms;
using AJM.BusinessLogicLayer;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPrinting; // Added for Print Preview customization

namespace AJM.UI_Forms.CustomForms
{
    public partial class INQPIVOTFORM_UI : DevExpress.XtraEditors.XtraForm
    {
        public INQPIVOTFORM_UI()
        {
            InitializeComponent();
            cmbEmpType.EditValue = "SalesManager";

            dtpStartDate.EditValue = DateTime.Now.AddDays(-180);
            dtpEndDate.EditValue = DateTime.Now;

            // --- PREVIOUS ALIGNMENT FIX ---
            // Fix Alignment: Center the text strictly in the Data cells
            fieldCount.Appearance.Cell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            fieldCount.Appearance.Cell.Options.UseTextOptions = true;

            // --- NEW ALIGNMENT FIXES ---

            // 1. Center standard column/row headers (the employee names like "SalesManager")
            pivotGridControl1.Appearance.FieldValue.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            pivotGridControl1.Appearance.FieldValue.Options.UseTextOptions = true;

            // 2. Center the "Grand Total" header text specifically
            pivotGridControl1.Appearance.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            pivotGridControl1.Appearance.FieldValueGrandTotal.Options.UseTextOptions = true;

            // 3. Center the numeric cell values inside the Grand Total column
            pivotGridControl1.Appearance.GrandTotalCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            pivotGridControl1.Appearance.GrandTotalCell.Options.UseTextOptions = true;

            // 4. Center the main field caption (e.g., the word "Employee:")
            fieldEmployee.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            fieldEmployee.Appearance.Header.Options.UseTextOptions = true;

            // 5. Override the global center alignment to keep Country names left-aligned (Near)
            fieldCountry.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            fieldCountry.Appearance.Value.Options.UseTextOptions = true;

            // --- EVENT WIRING ---
            // Wire up the Double Click event for the Drill-Down
            pivotGridControl1.CellDoubleClick += PivotGridControl1_CellDoubleClick;
        }

        private void btnPopulate_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? startDate = dtpStartDate.EditValue as DateTime?;
                DateTime? endDate = dtpEndDate.EditValue as DateTime?;

                // Safety check for Employee Type
                string empType = cmbEmpType.EditValue?.ToString();
                if (string.IsNullOrWhiteSpace(empType))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Please select an Employee Type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Cursor.Current = Cursors.WaitCursor;

                var reportData = Query_BLL.QUOTEPIVOT.GetQUOTEPIVOT(startDate, endDate, empType);

                pivotGridControl1.DataSource = reportData;
                pivotGridControl1.RefreshData();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Error loading report:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // 3. The Double-Click Drill-Down Handler
        private void PivotGridControl1_CellDoubleClick(object sender, PivotCellEventArgs e)
        {
            // Ensure they clicked a data cell (the numbers), not a header
            if (e.DataField != null)
            {
                // DevExpress automatically fetches the specific records for the cell clicked
                var drillDownData = e.CreateDrillDownDataSource();

                // Open the detail popup form
                using (var detailForm = new INQPIVOTDRILLDOWN_UI(drillDownData))
                {
                    detailForm.ShowDialog(this);
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            // Create a printing system and a link to pass the grid's visual data into a customizable document
            using (var printingSystem = new PrintingSystem())
            using (var link = new PrintableComponentLink(printingSystem))
            {
                // Bind the pivot grid to the component link
                link.Component = pivotGridControl1;

                // Set the page orientation to Landscape
                link.Landscape = true;

                // You must call CreateDocument BEFORE modifying Document properties like fitting to pages
                link.CreateDocument();

                // Force the document content to scale down and fit on 1 page wide
                link.PrintingSystem.Document.AutoFitToPagesWidth = 1;

                // Show the customized preview
                link.ShowPreviewDialog();
            }
        }
    }
}