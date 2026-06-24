
using AJM.UI_Forms;
using AJM.UI_Forms.CustomForms;
using AJM.Utils;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using Microsoft.Data.SqlClient;
using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AJM
{
    internal static class Program
    {
        //public static void test()
        //{
        //    try
        //    {
        //        string cs = ConfigurationManager
        //            .ConnectionStrings["Auth_ConString"]
        //            .ConnectionString;

        //        using (SqlConnection con = new SqlConnection(cs))
        //        {
        //            con.Open();
        //            MessageBox.Show("Connection Successful");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.ToString());
        //        System.IO.File.WriteAllText(
        //            System.IO.Path.Combine(
        //                System.IO.Path.GetTempPath(),
        //                "sql_error.txt"),
        //            ex.ToString());
        //    }
        //}

        [STAThread]
        static void Main()
        {
            //   test();
            // AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            // {
            //     File.WriteAllText(
            //         @"C:\Temp\AJM_CrashLog.txt",
            //         e.ExceptionObject.ToString());
            // };

            // Application.ThreadException += (s, e) =>
            // {
            //     File.WriteAllText(
            //         @"C:\Temp\AJM_UIException.txt",
            //         e.Exception.ToString());
            // };

            // Enable legacy code pages (needed for some CSV/Excel/old data)
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SkinManager.EnableFormSkins();

            // Set default DevExpress theme
            UserLookAndFeel.Default.SetSkinStyle("DevExpress Style");// "Office 2019 Black");
            //UserLookAndFeel.Default.SetSkinStyle("Office 2019 Black");

            // defaultLookAndFeel1.LookAndFeel.SkinName = AJM.Properties.Settings.Default["Theme_Name"].ToString();

            // Application.Run(new BULKACTIVITYPLAN_BDG_UI(Departments.ENG, SourceTypes.Building));

            Application.Run(new AJM_MAIN_UI());

           // Application.Run(new INQPIVOTFORM_UI());
        }
    }
}



//using AJM.UI_Forms;
//using AJM.Utils;
//using System;
//using System.Text;
//using System.Windows.Forms;
//using Utils;

//namespace AJM
//{
//    static class Program
//    {
//        /// <summary>
//        /// The main entry point for the application.
//        /// </summary>
//        [STAThread]
//        static void Main()
//        {
//            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);


//            //  DevExpress.ExpressApp.FrameworkSettings.DefaultSettingsCompatibilityMode = DevExpress.ExpressApp.FrameworkSettingsCompatibilityMode.v20_1;           
//            Application.EnableVisualStyles();
//            Application.SetCompatibleTextRenderingDefault(false);

//           // var bdg = PIM.BusinessLogicLayer.BUILDING_BLL.MyBLL.DAL.SelectBy_PK(1);

//           // Application.Run(new PHASE_UI("MN-A0002-01"));

//           // var p = PIM.BusinessLogicLayer.PHASE_BLL.MyBLL.DAL.SelectBy_PK(1);
//           // Application.Run(new STATUSCHANGE_UI(p));

//            // var p = PIM.BusinessLogicLayer.BUILDING_BLL.MyBLL.DAL.SelectBy_PK(1);
//            // Application.Run(new ACTIVITYPLAN_UI(p, Departments.ENG));

//            // Application.Run(new ACTIONSTATUS_UI());
//            // Application.Run(new ATTACHMENT_UI(PIM_SourceTypes.Quote , "HZ-22-0001",0));
//            // Application.Run(new WORKFLOWDETAIL_UI(1));
//            // Application.Run(new ACTIONSTATUS_UI());

//            //Application.Run(new PHASE_UI("PK-A0001-01"));
//            // EmailSender.Send_AceroTest_Email();           

//            //Application.Run(new AJM.UI_Forms.CustomForms.InquirySchedule_UI());
//            //int i = 2;
//    //        var p = BusinessLogicLayer.PHASE_BLL.MyBLL.DAL.SelectBy_PK(1976);
//           // var k = BusinessLogicLayer.BUILDING_BLL.MyBLL.DAL.SelectBy_PK(1448);
//    //        var j = AJM.BusinessLogicLayer.ACTIVITYPLAN_BLL.MyBLL.DAL.SelectBy_PK(58694);
//     //       Application.Run(new ACTIVITYPLAN_UI(j, p, Departments.SHP));

//           // string str = EmailTemplateHelper.TestEmailTemp();

//           // EmailSender.Send_RazTest_Email();+
//           // int i = 2;
//           // Console.Read();
//           // EmailTemplateHelper.TestEmailTemp();
//           // Console.ReadLine();

//           // Application.Run(new MTRREVISEDVIEWER_UI());

//           // Application.Run(new JOB_UI());

//           // Application.Run(new ACTIVITYPLAN_UI());
//           Application.Run(new AJM_MAIN_UI());
//        }
//    }
//}
