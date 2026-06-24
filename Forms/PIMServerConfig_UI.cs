using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Newtonsoft.Json.Linq;
using System.IO;

namespace AJM.Forms
{
    public partial class PIMServerConfig_UI : DevExpress.XtraEditors.XtraForm
    {
        JObject jsonServerSettingsObj;

        string filePath = @"\\127.0.0.1\PIM_Data\ServerSettings.json";

        public PIMServerConfig_UI()
        {
            InitializeComponent();
            jsonServerSettingsObj = JObject.Parse(File.ReadAllText(filePath));
        }

        private void PIMServerConfig_UI_Load(object sender, EventArgs e)
        {
            txtInstance.Text = jsonServerSettingsObj["Server"].ToString();
            txtDatabase.Text = jsonServerSettingsObj["Database"].ToString();
            txtUserName.Text = jsonServerSettingsObj["UserName"].ToString();
            txtPwd.Text     = jsonServerSettingsObj["Password"].ToString();
            txtStorage.Text = jsonServerSettingsObj["FileStorage"].ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            jsonServerSettingsObj["Server"] = txtInstance.Text;
            jsonServerSettingsObj["Database"] = txtDatabase.Text;
            jsonServerSettingsObj["UserName"] = txtUserName.Text;
            jsonServerSettingsObj["Password"] = txtPwd.Text;
            jsonServerSettingsObj["FileStorage"] = txtStorage.Text;
            string updatedJson = jsonServerSettingsObj.ToString();

            // Write the updated JSON back to the file
            File.WriteAllText(filePath, updatedJson);
            MessageBox.Show("Settings Updated Successfully");
        }
    }
}