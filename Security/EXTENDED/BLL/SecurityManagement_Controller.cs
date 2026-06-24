using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using Securities.Entities;
using Securities.DataAccessLogic;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using Securities.UtilityClasses;
using GenericUtils.SearchControls;
using Securities.BusinessLogicLayer;
using GenericUtils;
namespace Securities.BLL
{
    public class SecurityManagement
    {
        #region "DevExpress Buttons Activiation"
    
        private bool IsAdminRole = false;
        List<ROLEPERMISSION> lstRights = new List<ROLEPERMISSION>();
     
        public void InitializeFormAuthorizations(XtraForm frm)
        {
            if (AppSession.CurrentRole.NAME == "Administrator")
            {
                IsAdminRole = true;
                AuthorizeContainerControl(frm);
                return;
            }
            else
            {
                IsAdminRole = false;
                AuthorizeContainerControl(frm);
            }
        }
      
        public void AuthorizeContainerControl(System.Windows.Forms.Control ContainerControl)
        {
            foreach (System.Windows.Forms.Control c in ContainerControl.Controls)
            {
                if (typeof(DevExpress.XtraLayout.LayoutControl) == c.GetType())
                {
                    foreach (BaseLayoutItem itm in ((DevExpress.XtraLayout.LayoutControl)c).Items)
                    {
                        if (itm.GetType() == typeof(LayoutControlGroup))
                        {
                            foreach (LayoutControlItem lcitm in ((LayoutControlGroup)itm).Items)
                            {
                                lcitm.ContentVisible = CheckVisibilityOfControl(lcitm.Control);
                            }
                        }
                        else
                            ((LayoutControlItem)itm).ContentVisible = CheckVisibilityOfControl(((LayoutControlItem)itm).Control);
                    }
                    continue;
                }
            }
        }
      
        private bool CheckVisibilityOfControl(Control c)
        {
            bool IsEnabled = true;
            if (IsAdminRole)
            {
                IsEnabled = true;
                return IsEnabled;
            }
            else
            {
                var rolePermissions = ROLEPERMISSION_BLL.MyBLL.DAL.Select_RolePermissions(AppSession.CurrentRole.ID);
                foreach (ROLEPERMISSION rght in rolePermissions)
                {
                    if (rght.CONTROLNAME == c.Name
                        && rght.FORMNAME == c.FindForm().Name
                       // && rght.APPID == AppLevelInstance.AppID
                        && rght.CONTROLTYPE == c.GetType().ToString()
                        )
                    {
                        IsEnabled = true;
                        break;
                    }
                    //else
                    //    IsEnabled = false;
                }
            }
            return IsEnabled;
        }        
        #endregion

        #region "DevExpress Ribbonbar Activiation"
        
        public static void AuthorizeRibbonAccess(RibbonControl ribbon)
        {            
            if (AppSession.CurrentRole != null)
            {
                if (AppSession.CurrentRole.NAME.ToUpper() == "ADMINISTRATOR")
                {
                    SetRibbonItemsEnable(ribbon, true);
                }
                else
                {
                    SetRibbonItemsEnable(ribbon, false);
                    AuthorizeRibbonItemsByRole(ribbon);
                }
            }
            else
                SetRibbonItemsEnable(ribbon,false);
        }

        public static void AuthorizeRibbonItemsByRole(RibbonControl ribbon)
        {
            var rolePermissions = ROLEPERMISSION_BLL.MyBLL.DAL.Select_RolePermissions(AppSession.CurrentRole.ID);
            if (!(rolePermissions.Count > 0))
            {
                CommonTasks.ShowPopup("Sorry you are not having Any Roles Assigned to you !");
                return;
            }
            foreach (ROLEPERMISSION rght in rolePermissions)
            {
                foreach (RibbonPage page in ribbon.Pages)
                {
                    if (page.Text.ToUpper() == "HOME")
                        continue;
                    foreach (RibbonPageGroup gp in page.Groups)
                    {
                        foreach (BarItemLink lnk in gp.ItemLinks)
                        {
                            if (lnk.Item != null)
                            {
                                if (lnk.Item.GetType().ToString() == rght.CONTROLTYPE) //"DevExpress.XtraBars.BarButtonItem")
                                {
                                    switch (rght.CONTROLTYPE)
                                    {
                                        case "DevExpress.XtraBars.BarButtonItem":
                                            BarButtonItem btnItm = lnk.Item as BarButtonItem;
                                            if (rght.FORMNAME == ribbon.TopLevelControl.Name && btnItm.Name == rght.CONTROLNAME)
                                            {
                                                btnItm.Enabled = true;
                                                goto NextRight;
                                            }
                                            //else
                                            //    btnItm.Enabled = true;
                                            break;

                                        case "DevExpress.XtraBars.BarListItem":
                                            BarListItem lstitm = lnk.Item as BarListItem;
                                            if (rght.FORMNAME == ribbon.TopLevelControl.Name && lstitm.Name == rght.CONTROLNAME)
                                            {
                                                lstitm.Enabled = true;
                                                goto NextRight;
                                            }
                                            //else
                                            //    lstitm.Enabled = false;
                                            break;
                                    }
                                }
                            }
                        }
                    }

                }
            NextRight: continue;
            }
        }
       
        private static void SetRibbonItemsEnable(RibbonControl ribbon,bool state)
        {
            foreach (RibbonPage page in ribbon.Pages)
            {
                if (page.Text.ToUpper() == "HOME")
                    continue;
                else
                {
                    foreach (RibbonPageGroup gp in page.Groups)
                    {
                        foreach (BarItemLink lnk in gp.ItemLinks)
                        {
                            if (lnk.Item != null)
                            {
                                if (lnk.Item.GetType().ToString() == "DevExpress.XtraBars.BarButtonItem")
                                {
                                    (lnk.Item as DevExpress.XtraBars.BarButtonItem).Enabled = state;//.Visibility = BarItemVisibility.Never;

                                }
                                if (lnk.Item.GetType().ToString() == "DevExpress.XtraBars.BarListItem")
                                {
                                    (lnk.Item as DevExpress.XtraBars.BarListItem).Enabled = state;//.Visibility = BarItemVisibility.Never;

                                }
                            }
                        }

                    }
                }
            }
        }
        
        #endregion

        public static string EncryptString(string inpString)
        {
            Encrypter.SecurityKey = "MBS/SECURITY/KEY";
            return Encrypter.EncryptString(inpString);
        }
        public static string DeCryptString(string inpString)
        {
            Encrypter.SecurityKey = "MBS/SECURITY/KEY";
            return Encrypter.DecryptString(inpString);
        }
    
    }
}
