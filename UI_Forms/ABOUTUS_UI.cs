using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace AJM.UI_Forms
{
    partial class ABOUTUS_UI : XtraForm
    {
        public ABOUTUS_UI()
        {
            InitializeComponent();
        }

        public string AssemblyTitle
        {
            get
            {
                var attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    var titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != string.Empty)
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                var attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return string.Empty;
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                var attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return string.Empty;
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                var attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return string.Empty;
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                var attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return string.Empty;
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }

        private void AboutBox_Load(object sender, EventArgs e)
        {
            lblProductName.Text = "Product  : AJM ";
            lblCompanyName.Text = "Company  : Acero Building Systems";
            lblCopyRight.Text = AssemblyCopyright;
            lblAuthor.Text = "Author  :  Raz Muhammad Afridi.";
            lblVersion.Text = "Deployment Version : " + GetVersion();
            var vrs = new Version(Application.ProductVersion);
            textBoxDescription.Text = @" AJM is a Software product developed by Acero Building Systems to digitize Job Tracking information by gathering data from relevant departments and present it in a centralized manner for management
            Incase of Any Issue please contact It Team or developer can be reached at Email : Raz_Afridi@yahoo.com  OR  Contact Numbers : UAE(00971501692718), PAK(00923219361181)";
            textBoxDescription.Text += Environment.NewLine;
            textBoxDescription.Text += Environment.NewLine;
            textBoxDescription.Text += "Current Version : Major:(" + vrs.Major + "),Minor:(" + vrs.Minor + "),Build:(" + vrs.Build + "),Revision:(" + vrs.Revision + ").";
        }
        public static string GetVersion()
        {
            // ClickOnce deployment version (for .NET 7+ ClickOnce)
            // Environment variables are only set when network deployed
            var isDeployed = string.Equals(
                Environment.GetEnvironmentVariable("ClickOnce_IsNetworkDeployed"),
                "true",
                StringComparison.OrdinalIgnoreCase);

            if (isDeployed)
            {
                var v = Environment.GetEnvironmentVariable("ClickOnce_CurrentVersion");
                if (!string.IsNullOrWhiteSpace(v))
                    return v;
            }

            // Fallback when running locally (debug/non-ClickOnce)
            var asm = Assembly.GetExecutingAssembly();
            return asm?.GetName().Version?.ToString() ?? "0.0.0.0";
        }

        private void labelCopyright_Click(object sender, EventArgs e)
        {
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
