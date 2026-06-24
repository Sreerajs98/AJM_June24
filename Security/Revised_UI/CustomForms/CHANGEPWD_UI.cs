using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Securities.BLL;
using Securities.Entities;
using Securities.DataAccessLogic;
using Securities.UtilityClasses;
using AJM.Properties;
using GenericUtils.SearchControls;
using GenericUtils;

namespace Securities.UI_Forms
{
    public partial class CHANGEPWD_UI : XtraForm
    {
        public CHANGEPWD_UI()
        {
            InitializeComponent();       
        }
       
        public void ValidateAndApply_PasswordChange()
        {          
            USER u = AppSession.CurrentUser;
                if (u.PASSWORD == txtCurrentPWD.Text.ToUpper())
                {
                    if (txtNewPWD.Text.ToUpper() == txtConfirmPWD.Text.ToUpper())
                    {
                        u.PASSWORD = SecurityManagement.EncryptString(txtNewPWD.Text.ToUpper());
                        u.CurrentState = RECORDSTATE.Record_Updated;
                        BusinessLogicLayer.USER_BLL.MyBLL.Save(u);
                        u.PASSWORD = txtNewPWD.Text;
                        this.Close();
                    }
                    else
                        CommonTasks.ShowPopup("New Password & Confirm Password not matching. Please Correct this !");
                }            
        }
     

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtCurrentPWD.Text))
            {
                txtCurrentPWD.ErrorText = "Please validate your Existing Password";
                return;
            }
            else
            {
                txtCurrentPWD.ErrorText = "";
                ValidateAndApply_PasswordChange();
            }         
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtPWD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnUpdate_Click(this, null);
            }
        }
    
    }
}
