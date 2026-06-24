using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Spreadsheet;
using UtilityClasses;

namespace AJM.UI_Forms.CustomForms
{
    public partial class WorkBooksMerger_UI : DevExpress.XtraEditors.XtraForm
    {
        public WorkBooksMerger_UI()
        {
            InitializeComponent();
        }

        private void btniAddFiles_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DialogResult r = xtraOpenFileDialog1.ShowDialog();

            List<ExcelFile> fileNames = new List<ExcelFile>();
            if(r != System.Windows.Forms.DialogResult.Cancel)
            {
                foreach( string str in xtraOpenFileDialog1.FileNames)
                {
                    fileNames.Add(new ExcelFile{ FILENAME = str });                  
                }
                gridControl1.DataSource = fileNames;
            }  
        }

        private void btneSaveMergedFileTo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            DialogResult r = saveFileDialog1.ShowDialog();
            if(r != DialogResult.Cancel)
            {
                btneSaveMergedFileTo.Text = saveFileDialog1.FileName;
            }
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            var files = gridView1.DataSource as List<ExcelFile>;
            if (files.Count > 0)
            {
                List<Workbook> bks = new List<Workbook>();
                WAITPOPUP.Show("Processing...");
                try
                {
                    foreach (ExcelFile v in files)
                    {
                        if (System.IO.File.Exists(v.FILENAME))
                        {
                            Workbook bk = new Workbook();
                            bk.LoadDocument(v.FILENAME, DocumentFormat.Xlsx);
                            bks.Add(bk);
                        }
                    }

                    if (bks.Count > 0)
                    {
                        var result = new Workbook().Merge(WorkbookMergeOptions.Default, bks.ToArray());
                        result.Workbook.SaveDocument(saveFileDialog1.FileName + ".xlsx", DocumentFormat.Xlsx);
                    }
                    WAITPOPUP.Hide();
                }
                catch(Exception ee)
                {
                    WAITPOPUP.Hide();
                    CommonTasks.ShowPopup(ee.Message);
                }

            }
        }

        public class ExcelFile
        {
            public string FILENAME { get; set; }
        }
    }
}