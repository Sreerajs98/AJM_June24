using AJM.BusinessLogicLayer;
using DevExpress.Drawing.Printing;
using DevExpress.Spreadsheet;
using DevExpress.XtraSpreadsheet;
using GenericUtils;
using System.Text;

namespace AJM.UI_Forms.CustomForms
{
    public partial class InquirySchedule_UI : DevExpress.XtraEditors.XtraForm
    {
        public InquirySchedule_UI()
        {
            InitializeComponent();
            spreadsheetControl1.Options.Import.Csv.Encoding = Encoding.UTF8;
        }
        private void btniEnqSchedules_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            WAITPOPUP.Show("Populating Sheet....");
            try
            {
                Worksheet ws = spreadsheetControl1.ActiveWorksheet;

                var data = Query_BLL.ENQUIRYSCHEDULE.GetENQUIRYSCHEDULE();

                spreadsheetControl1.BeginUpdate();
                ws.GetUsedRange().Clear();

                // Column Headers
                int row = 0;

                ws[row, 0].Value = "DESIGNENGINEER";
                ws[row, 1].Value = "HOQCODE";
                ws[row, 2].Value = "COUNTRYCODE";
                ws[row, 3].Value = "NUMBEROFBUILDINGS";
                ws[row, 4].Value = "QUOTEREVISION";
                ws[row, 5].Value = "SALESMANAGER";
                ws[row, 6].Value = "SALESENGINEER";
                ws[row, 7].Value = "QUOTERECEIVEDDATE";
                ws[row, 8].Value = "NOOFDAYS";
                ws[row, 9].Value = "QUOTESCHEDULEDDATE";
                ws[row, 10].Value = "PROGRESSSTATUS";
                ws[row, 11].Value = "ESTIMATIONNOTES";
                ws[row, 12].Value = "CONVERTEDTOJOBCODE";

                // Rows Data Population
                for (row = 1; row <= (data.Count()); row++)
                {
                    int srcIndex = row - 1;

                    ws[row, 0].Value = data[srcIndex].DESIGNENGINEER;
                    ws[row, 1].Value = data[srcIndex].HOQCODE;
                    ws[row, 2].Value = data[srcIndex].COUNTRYCODE;
                    ws[row, 3].Value = data[srcIndex].NUMBEROFBUILDINGS;
                    ws[row, 4].Value = data[srcIndex].QUOTEREVISION;
                    ws[row, 5].Value = data[srcIndex].SALESMANAGER;
                    ws[row, 6].Value = data[srcIndex].SALESENGINEER;
                    ws[row, 7].Value = data[srcIndex].QUOTERECEIVEDDATE;
                    ws[row, 8].Value = data[srcIndex].NOOFDAYS;
                    ws[row, 9].Value = data[srcIndex].QUOTESCHEDULEDDATE;
                    ws[row, 10].Value = data[srcIndex].PROGRESSSTATUS;
                    ws[row, 11].Value = data[srcIndex].ESTIMATIONNOTES;
                    ws[row, 12].Value = data[srcIndex].CONVERTEDTOJOBCODE;
                }

                // Define the range for the table
                int lastRow = data.Count();  // Total rows including the header
                var range = ws.Range.FromLTRB(0, 0, 12, lastRow);  // Defining the table range from header row to data rows

                // Create the table and apply a style
                var table = ws.Tables.Add(range, true);  // true enables filtering on the table
                table.Name = "InquriesData";
                table.Style = ws.Workbook.TableStyles["TableStyleLight1"]; // Applying a predefined style
                table.ShowHeaders = true;

                FormatColumns(table);

                ws.GetUsedRange().AutoFitColumns();
                ws.Rows.AutoFit(0, ws.Rows.LastUsedIndex);

                ConfigureA3Printing(spreadsheetControl1);
                spreadsheetControl1.EndUpdate();
                //  ws.GetUsedRange().AutoFitColumns();  // Autofit columns for better visibility
            }
            catch (Exception ex)
            {
                CommonTasks.ShowPopup(ex.Message, MessageBoxIcon.Error);

            }
            finally
            {
                WAITPOPUP.Hide();
            }          
          
        }



        private static void FormatColumns(Table table)
        {
            DevExpress.Spreadsheet.CellRange rev = table.Columns[4].DataRange;
            var format = rev.BeginUpdateFormatting();
            format.Alignment.Horizontal = SpreadsheetHorizontalAlignment.Center;
            rev.EndUpdateFormatting(format);

            DevExpress.Spreadsheet.CellRange dtReceived = table.Columns[7].DataRange;
            format = dtReceived.BeginUpdateFormatting();
            format.NumberFormat = "dd/mmm/yyyy"; // Excel-style format
            format.Alignment.Horizontal = SpreadsheetHorizontalAlignment.Center;
            dtReceived.EndUpdateFormatting(format);

            DevExpress.Spreadsheet.CellRange noOfDays = table.Columns[8].DataRange;
            format = noOfDays.BeginUpdateFormatting();
            format.Alignment.Horizontal = SpreadsheetHorizontalAlignment.Center;
            noOfDays.EndUpdateFormatting(format);

            DevExpress.Spreadsheet.CellRange dtScheduled = table.Columns[9].DataRange;
            format = dtScheduled.BeginUpdateFormatting();
            format.NumberFormat = "dd/mmm/yyyy";
            format.Alignment.Horizontal = SpreadsheetHorizontalAlignment.Center;
            dtScheduled.EndUpdateFormatting(format);
        }


        private void ConfigureA3Printing(SpreadsheetControl spreadsheetControl)
        {
            IWorkbook workbook = spreadsheetControl.Document;
            Worksheet worksheet = workbook.Worksheets[0];
            WorksheetView view = worksheet.ActiveView;

            // Paper size (DevExpress enum)
            view.PaperKind = DXPaperKind.A3;

            // Orientation
            view.Orientation = PageOrientation.Landscape;

            // Margins (in inches)
            view.Margins.Left = 0.5f;
            view.Margins.Right = 0.5f;
            view.Margins.Top = 0.5f;
            view.Margins.Bottom = 0.5f;
            view.Margins.Header = 0.3f;
            view.Margins.Footer = 0.3f;

            // Optional layout options
            // view.CenterHorizontally = true;
            // view.CenterVertically = true;
            // view.FitToPage = true;
            // view.FitToWidth = 1;
            // view.FitToHeight = 0;

            // spreadsheetControl.ShowPrintPreview();
        }
    }
}