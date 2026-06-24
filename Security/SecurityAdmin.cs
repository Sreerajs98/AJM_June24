using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using GenericUtils;
using GenericUtils.SearchControls;
using Securities.BLL;

namespace Securities.UI_Forms
{
    public partial class SecurityAdmin : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public SecurityAdmin()
        {
            InitializeComponent();            
        }
        private bool isFormAvailable(string formName)
        {
            bool isAvailble = false;
            foreach (XtraForm frm in this.MdiChildren)
            {
                if (frm.Name == formName)
                {
                    frm.Select();
                    isAvailble = true;                   
                }
            }
            return isAvailble;
        }
        private void btniAPPLICATION_ItemClick(object sender, ItemClickEventArgs e)
        {
            WAITPOPUP.Show("Loading...");
            if (!isFormAvailable("APP_UI"))
            {
                XtraForm frm = new APP_UI();                                     
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;           
                frm.Show();                
            }
            WAITPOPUP.Hide();
        }

        private void btniUSER_ItemClick(object sender, ItemClickEventArgs e)
        {
            WAITPOPUP.Show("Loading...");
            if (!isFormAvailable("USER_UI"))
            {
                XtraForm frm = new USER_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            WAITPOPUP.Hide();
        }

        private void btniAppUser_ItemClick(object sender, ItemClickEventArgs e)
        {
            WAITPOPUP.Show("Loading...");
            if (!isFormAvailable("APPUSER_UI"))
            {
                APPUSER_UI frm = new APPUSER_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            WAITPOPUP.Hide();
        }

        private void btniRoles_ItemClick(object sender, ItemClickEventArgs e)
        {

            WAITPOPUP.Show("Loading...");
            if (!isFormAvailable("ROLE_UI"))
            {
                ROLE_UI frm = new ROLE_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            WAITPOPUP.Hide();
        }

        private void btniRights_ItemClick(object sender, ItemClickEventArgs e)
        {
            WAITPOPUP.Show("Loading...");
            if (!isFormAvailable("ROLEPERMISSION_UI"))
            {
                ROLEPERMISSION_UI frm = new ROLEPERMISSION_UI();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            WAITPOPUP.Hide();
        }

        private void btniRoleRights_ItemClick(object sender, ItemClickEventArgs e)
        {
            //WAITPOPUP.Show("Loading...");
            //if (!isFormAvailable("ROLERIGHT_UI"))
            //{
            //    ROLERIGHT_UI frm = new ROLERIGHT_UI();
            //    frm.MdiParent = this;
            //    frm.WindowState = FormWindowState.Maximized;
            //    frm.StartPosition = FormStartPosition.CenterScreen;
            //    frm.Show();
            //}
            //WAITPOPUP.Hide();
        }

        private void btniUserRole_ItemClick(object sender, ItemClickEventArgs e)
        {
            //WAITPOPUP.Show("Loading...");
            //if (!isFormAvailable("USERROLE_UI"))
            //{
            //    USERROLE_UI frm = new USERROLE_UI();
            //    frm.MdiParent = this;
            //    frm.WindowState = FormWindowState.Maximized;
            //    frm.StartPosition = FormStartPosition.CenterScreen;
            //    frm.Show();
            //}
            //WAITPOPUP.Hide();
        }

        private void btniLogin_ItemClick(object sender, ItemClickEventArgs e)
        {
            WAITPOPUP.Show("Loading...");
            if (!isFormAvailable("LOGIN_UI"))
            {
                LOGIN_UI frm = new LOGIN_UI();               
                frm.StartPosition = FormStartPosition.CenterScreen;                
                frm.Show();
             
            }
            WAITPOPUP.Hide();
        }
    }
}