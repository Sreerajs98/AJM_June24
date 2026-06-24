using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.Entities;
using DevExpress.Spreadsheet;
using System.Threading.Tasks;
using AJM.BusinessLogicLayer;
using AJM.Entities.Queries;
using GenericUtils.SearchControls;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class MTRREVISEDVIEWER_UI : DevExpress.XtraEditors.XtraForm
    {
        private IWorkbook wbk;

        public MTRREVISEDVIEWER_UI()
        {
            InitializeComponent();
            spreadsheetControl1.LoadDocument(@"DEPENDENCIES\Templates\MTRREVISED_PRMV2.xlsm");
            wbk = spreadsheetControl1.Document;

        }
        public void PopulateSpreadsheet(List<MTRREVISED> MTREntities)
        {
            MTREntities = MTREntities.OrderBy(x => x.JOBCODEONLY).ToList();

            //var wkbook = spreadsheetControl1.Document;
            var ws = wbk.Worksheets["Input"]; // wbk.Worksheets[0];
            if (ws.Rows.LastUsedIndex > 1)
                ws.Rows.Remove(2, ws.Rows.LastUsedIndex - 1);

            //  WAITPOPUP.Show("Populating MTR data Please Wait !");

            spreadsheetControl1.BeginUpdate();

            for (int row = 2; row <= (MTREntities.Count() + 1); row++)
            {
                MTRREVISED mtrEntity = MTREntities[row - 2];
                ws.Cells[row, 0].Value = mtrEntity.AREAPREFIX;
                ws.Cells[row, 1].Value = mtrEntity.JOBCODEONLY;
                ws.Cells[row, 2].Value = mtrEntity.HOQCODE;
                ws.Cells[row, 3].Value = mtrEntity.PROJECTENGINEER;
                ws.Cells[row, 4].Value = mtrEntity.SALESENGINEER;
                ws.Cells[row, 5].Value = mtrEntity.CUSTOMER;
                ws.Cells[row, 6].Value = mtrEntity.JOBENTEREDDATE;
                ws.Cells[row, 7].Value = mtrEntity.BUILDINGNUMBER;
                ws.Cells[row, 8].Value = mtrEntity.PHASENUMBER;
                ws.Cells[row, 9].Value = mtrEntity.INITIALESTWT;
                ws.Cells[row, 10].Value = mtrEntity.FINALESTWT;
                ws.Cells[row, 11].Value = mtrEntity.BOMWEIGHT;
                ws.Cells[row, 12].Value = mtrEntity.SBOOTHERS;
                ws.Cells[row, 13].Value = mtrEntity.SBOSHEETPR;
                ws.Cells[row, 14].Value = mtrEntity.SBOSHEETETA;

                ws.Cells[row, 15].Value = mtrEntity.PHASESTATUS;
                ws.Cells[row, 16].Value = mtrEntity.JOBORDERTYPE;
                ws.Cells[row, 17].Value = mtrEntity.FINANCESTATUS;
                ws.Cells[row, 18].Value = mtrEntity.APPENGGGP;
                ws.Cells[row, 19].Value = mtrEntity.APPDRGSCHEDDT;
                ws.Cells[row, 20].Value = mtrEntity.APPDRGRELEASEDT;

                ws.Cells[row, 21].Value = mtrEntity.DATEAPPDWGGIVENTOSALES;
                ws.Cells[row, 22].Value = mtrEntity.RADRECDDT;
                ws.Cells[row, 23].Value = mtrEntity.BRF_REV;
                ws.Cells[row, 24].Value = mtrEntity.BRF_DATE;
                ws.Cells[row, 25].Value = mtrEntity.STEELCOLOR;
                ws.Cells[row, 26].Value = mtrEntity.SHEETCOLOR;
                ws.Cells[row, 27].Value = mtrEntity.DTLENGGGRP;
                ws.Cells[row, 28].Value = mtrEntity.SHOPDRGSCHEDDT; // APPDWG_SALESRELDATE;
                ws.Cells[row, 29].Value = mtrEntity.SHOPDRGSTARTDT; // APPDWG_SALESRETDATE;
                ws.Cells[row, 30].Value = mtrEntity.ERECDRGSCHEDDT;
                ws.Cells[row, 31].Value = mtrEntity.ERECDRGRELEASEDT;
                ws.Cells[row, 32].Value = mtrEntity.ERECDRGGIVENTOSALESDATE;

                ws.Cells[row, 33].Value = mtrEntity.PANALTYNOTES;
                ws.Cells[row, 34].Value = mtrEntity.INSPECTIONNOTES;
                ws.Cells[row, 35].Value = mtrEntity.SPECIALPAINTNOTES; // payment Term.
                ws.Cells[row, 36].Value = mtrEntity.DELIVERYWEEKS;
                ws.Cells[row, 37].Value = mtrEntity.CONTRACTLAPSEDATE;
                ws.Cells[row, 38].Value = mtrEntity.PAYMENTTERM;
                ws.Cells[row, 39].Value = mtrEntity.PAYRECVDPERCENTAGE;
                ws.Cells[row, 40].Value = mtrEntity.LC_RECEIVEDDATE;

                ws.Cells[row, 41].Value = mtrEntity.LC_AMENDEDDATE;
                ws.Cells[row, 42].Value = mtrEntity.LDSASPERLC;
                ws.Cells[row, 43].Value = mtrEntity.PC_REQUESTEDDATE;
                ws.Cells[row, 44].Value = mtrEntity.PC_GIVENDATE;

                ws.Cells[row, 45].Value = mtrEntity.SC_REQUESTEDDATE;
                ws.Cells[row, 46].Value = mtrEntity.SC_GIVENDATE;
                ws.Cells[row, 47].Value = mtrEntity.FABSTARTDATE;
                ws.Cells[row, 48].Value = mtrEntity.FABSCHEDDATE;
                ws.Cells[row, 49].Value = mtrEntity.FABRELEASEDATE;

                ws.Cells[row, 50].Value = mtrEntity.SHPSTARTDATE;
                ws.Cells[row, 51].Value = mtrEntity.SHPSCHEDDATE;
                ws.Cells[row, 52].Value = mtrEntity.SHPRELEASEDATE;
                ws.Cells[row, 53].Value = mtrEntity.FREIGHTMODE;
                ws.Cells[row, 54].Value = mtrEntity.JOBCODE;
            }

            // System.Threading.Thread.Sleep(5000);
            //  WAITPOPUP.Hide();


            spreadsheetControl1.EndUpdate();
            ws.GetUsedRange().AutoFitColumns();

            // ws.Range["APFX"][1].Value = "PK";
            ///////////////////////////////////////////////////////////
            //ws.Range["A2"][1, 0].Value = "PK";
            //ws.Range["A2"][2, 0].Value = "TZ";

            //ws.Range["A2"][1, 1].Value = "PK-A0001";
            //ws.Range["A2"][2, 1].Value = "TZ-A0001";
            ///////////////////////////////////////////////////////////
            //ws.Rows[2][0].Value = "PK";
            //ws.Rows[3][0].Value = "TZ";

            //ws.Rows[2][1].Value = "PK-A0001";
            //ws.Rows[3][1].Value = "TZ-A0001";
            /////////////////////////////////////////////////////////////

        }

        //public void btnLoadJobs_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        //{
        //    WAITPOPUP.Show("Populating Data Please bear with Us...");
        //    try
        //    {
        //        List<MTRREVISED> MTREntities = new List<MTRREVISED>();
        //        if (rbgJobsType.EditValue == "Running")
        //        {
        //            CommonTasks.ShowPopup("Running Jobs");
        //            MTREntities = Query_BLL.MTRREVISEDDAL.GetMtrRevised_RunningJobsOnly();
        //        }
        //        else
        //            if (rbgJobsType.EditValue == "SIC")
        //            {
        //                MTREntities = Query_BLL.MTRREVISEDDAL.GetMtrRevised_CompletedJobsOnly();
        //            } //List<JOB> jbs = JOB_BLL.MyBLL.DAL.SelectAllActiveJobs();

        //        PopulateSpreadsheet(MTREntities);
        //    }
        //    catch (Exception ee)
        //    {
        //        CommonTasks.ShowPopup(ee.Message);
        //    }
        //    WAITPOPUP.Hide();
        //}

        public async void btnLoadJobs_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            WAITPOPUP.Show("Populating Data Please bear with Us...");

            try
            {
                // Let UI paint the popup
                await Task.Yield();

                var jobType = Convert.ToString(rbgJobsType.EditValue);

                // Run DB call on background thread
                List<MTRREVISED> mtrEntities = await Task.Run(() =>
                {
                    if (jobType == "Running")
                        return Query_BLL.MTRREVISEDDAL.GetMtrRevised_RunningJobsOnly();
                    else if (jobType == "SIC")
                        return Query_BLL.MTRREVISEDDAL.GetMtrRevised_CompletedJobsOnly();

                    return new List<MTRREVISED>();
                });

                // UI work must stay on UI thread
                PopulateSpreadsheet(mtrEntities);
            }
            catch (Exception ex)
            {
                CommonTasks.ShowPopup(ex.Message);
            }
            finally
            {
                WAITPOPUP.Hide();
            }
        }


        private void btniSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //DialogResult dr = mtrSaveDialog.ShowDialog();
            //if (dr == DialogResult.OK)
            //    spreadsheetControl1.SaveDocument(mtrSaveDialog.FileName + ".xlsm", DocumentFormat.Xlsm);
            //    //spreadsheetControl1.SaveDocument(mtrSaveDialog.FileName + ".xlsx", DocumentFormat.Xlsx);


            DialogResult dr = mtrSaveDialog.ShowDialog();
            if (dr != DialogResult.OK)
                return;

            var workbook = spreadsheetControl1.Document;
            bool AreSheetNamesValid = SetSheetsVisibility(workbook, WorksheetVisibilityType.Visible);

            if (AreSheetNamesValid)
            {
                workbook.SaveDocument(
                    mtrSaveDialog.FileName + ".xlsm",
                    DevExpress.Spreadsheet.DocumentFormat.Xlsm
                );
                SetSheetsVisibility(workbook, WorksheetVisibilityType.Hidden);
                CommonTasks.ShowPopup("Please Open the Saved Excel Workbook and Click on Create button from Jobs Sheet for Formating it.", MessageBoxIcon.Information);
            }
            else
            {
                CommonTasks.ShowPopup("Sorry Sheet Names are Invalid - Only Jobs or InHouse jobs are valid");
            }
        }

        private static bool SetSheetsVisibility(IWorkbook workbook, WorksheetVisibilityType showType)
        {
            bool isValid = true;

            if (workbook.Worksheets["InHouse jobs"] != null)
            {
                workbook.Worksheets["InHouse jobs"].VisibilityType = showType;
            }
            else
            {
                //CommonTasks.ShowPopup("Worksheet named InHouseJobs Not Found");
                isValid = false;
                return isValid;

            }
            if (workbook.Worksheets["Jobs"] != null)
                workbook.Worksheets["Jobs"].VisibilityType = showType;
            else
            {
                // CommonTasks.ShowPopup("Worksheet named Jobs Not Found");
                isValid = false;
                return isValid;
            }

            return isValid;
        }

        private void btniQuit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }
        private void rbgJobsType_EditValueChanged(object sender, EventArgs e)
        {
            // Get the workbook from your SpreadsheetControl
            var wbk = spreadsheetControl1.Document;

            // Get the sheet named "Input"
            var ws = wbk.Worksheets["Input"];
            if (ws != null)
            {
                // Check if there are rows beyond the first used row
                if (ws.Rows.LastUsedIndex > 1)
                {
                    // Remove all rows from row 2 to the last used row
                    ws.Rows.Remove(2, ws.Rows.LastUsedIndex - 1);
                }
            }
        }

    }
}