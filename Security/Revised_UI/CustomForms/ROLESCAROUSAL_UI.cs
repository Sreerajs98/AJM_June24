using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using Securities.DataAccessLogic;
using Securities.BLL;
using System.IO;
using Securities.Entities;
using Securities.BusinessLogicLayer;

namespace Securities.UI_Forms
{
    public partial class ROLESCAROUSAL_UI : DevExpress.XtraEditors.XtraForm
    {
        public event SelectionNotificationHandler RoleSelectionNotify;

        public ROLESCAROUSAL_UI()
        {
            InitializeComponent();
        }
        private void OnSelection(ROLE rlInfo)
        {
            if (RoleSelectionNotify != null)
            {
                Securities.BLL.AppSession.CurrentRole = rlInfo;
                RoleSelectionNotify(this, null);
            }
            this.Close();
        }

        public void ROLESCAROUSAL_UI_Load(object sender, EventArgs e)
        {
            PopulateRoles();
        }

        private void PopulateRoles()
        {
            int counter = 0;
            List<ROLE_IMAGE> roles = new List<ROLE_IMAGE>();
            USER usr = Securities.BLL.AppSession.CurrentUser;
            if (usr != null)
            {
                List<ROLE> rls = ROLE_BLL.MyBLL.GetLoggedInUserRoles(); 
                //if (rls.Count > 0)
                //{
                foreach (ROLE info in rls)
                {
                    ROLE_IMAGE img = new ROLE_IMAGE();
                    img.ROLEID = info.ID;
                    img.ROLE_NAME = info.NAME;
                    img.ROLE_PHOTO = imageCollection1.Images[counter++];
                    roles.Add(img);
                    if (counter == 5)
                    {
                        counter = 0;
                    }
                }
                this.gridControl1.DataSource = roles;
                //}
                //else
                //{
                //    UtilityClasses.CommonTasks.ShowPopup("You Don't have any Roles Assigned ! Please Contact your Administrator");
                //    Visible = false;
                //}
            }
            else
                this.Close();
        }

        private void lvCarousal_DoubleClick(object sender, EventArgs e)
        {
            ROLE_IMAGE rlimg = lvCarousal.GetFocusedRow() as ROLE_IMAGE;
            if (rlimg != null)
            {
                OnSelection(ROLE_DAL.Singleton_Instance.SelectBy_PK(rlimg.ROLEID));
                this.Close();
            }
        }
    }
}
