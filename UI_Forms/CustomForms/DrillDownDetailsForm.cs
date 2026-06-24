using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraPivotGrid;

namespace AJM.UI_Forms.CustomForms
{
    public partial class INQPIVOTDRILLDOWN_UI : XtraForm
    {
        public INQPIVOTDRILLDOWN_UI(PivotDrillDownDataSource dataSource)
        {
            InitializeComponent();

            // 1. Bind the Drill-Down Data injected from the Main Form
            gridControl1.DataSource = dataSource;

            // 2. Force the grid to read the properties so we can manipulate columns
            gridView1.PopulateColumns();

            // 3. Hide redundant data (The user already clicked on the Country and Employee in the matrix!)
            if (gridView1.Columns["COUNTRYNAME"] != null)
                gridView1.Columns["COUNTRYNAME"].Visible = false;

            if (gridView1.Columns["EMPLOYEENAME"] != null)
                gridView1.Columns["EMPLOYEENAME"].Visible = false;

            // 4. Optional: Format the Date columns so they don't show midnight time (00:00:00)
            if (gridView1.Columns["QUOTERECEIVEDDATE"] != null)
            {
                gridView1.Columns["QUOTERECEIVEDDATE"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                gridView1.Columns["QUOTERECEIVEDDATE"].DisplayFormat.FormatString = "dd-MMM-yyyy";
            }

            // 5. Auto-size columns to fit the text perfectly
            gridView1.BestFitColumns();
        }
    }
}