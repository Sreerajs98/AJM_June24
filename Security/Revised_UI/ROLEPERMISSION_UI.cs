/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using GenericUtils.SearchControls;
using AJM.Properties;
using Securities.Entities;
using Securities.UtilityClasses;
using Securities.BusinessLogicLayer;
using Securities.BLL;
using DevExpress.XtraLayout;
using DevExpress.XtraTreeList.Nodes;
using System.Reflection;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraTreeList;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace Securities.UI_Forms
{
    public partial class ROLEPERMISSION_UI : XtraForm
    {
        int? RoleId = null;        
        List<string> ControlTypes = new List<string> { "DevExpress.XtraBars.BarButtonItem", "DevExpress.XtraEditors.SimpleButton", "DevExpress.XtraBars.BarListItem" };
       
        public ROLEPERMISSION_UI()
        {
            InitializeComponent();
            InitControls();      
        }

        public ROLEPERMISSION_UI(int? roleId)
        {
            InitializeComponent();
            RoleId = roleId;
            ldtRole.EditValue = roleId;
            InitControls();
            PopulateFormControlsTree("AJM_MAIN_UI");
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtRole, ROLE_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");		

            tlAllPermissions.BeginUpdate();
            tlAllPermissions.Columns.Add();
            tlAllPermissions.Columns[0].Caption = "FORM_CLASSNAME";
            tlAllPermissions.Columns[0].VisibleIndex = 0;
            tlAllPermissions.Columns[0].OptionsColumn.ReadOnly = true;
            tlAllPermissions.Columns[0].OptionsColumn.AllowEdit = false;

            tlAllPermissions.Columns.Add();
            tlAllPermissions.Columns[1].Caption = "TYPEOFCONTROL";
            tlAllPermissions.Columns[1].VisibleIndex = 1;
            tlAllPermissions.Columns[1].OptionsColumn.ReadOnly = true;
            tlAllPermissions.Columns[1].OptionsColumn.AllowEdit = false;
            tlAllPermissions.Columns.Add();
            tlAllPermissions.EndUpdate();

            tlAssignedPermissions.BeginUpdate();
            tlAssignedPermissions.Columns.Add();
            tlAssignedPermissions.Columns[0].Caption = "FORMNAME";
            tlAssignedPermissions.Columns[0].VisibleIndex = 0;
            tlAssignedPermissions.Columns[0].OptionsColumn.ReadOnly = true;
            tlAssignedPermissions.Columns[0].OptionsColumn.AllowEdit = false;

            tlAssignedPermissions.Columns.Add();
            tlAssignedPermissions.Columns[1].Caption = "CONTROLTYPE";
            tlAssignedPermissions.Columns[1].VisibleIndex = 1;
            tlAssignedPermissions.Columns[1].OptionsColumn.ReadOnly = true;
            tlAssignedPermissions.Columns[1].OptionsColumn.AllowEdit = false;

            tlAssignedPermissions.Columns.Add();
            tlAssignedPermissions.Columns[2].Caption = "CONTROLNAME";
            tlAssignedPermissions.Columns[2].VisibleIndex = 2;
            tlAssignedPermissions.Columns[2].OptionsColumn.ReadOnly = true;
            tlAssignedPermissions.Columns[2].OptionsColumn.AllowEdit = false;    
            tlAssignedPermissions.EndUpdate();

            var assignedRights = ROLEPERMISSION_BLL.MyBLL.DAL.Select_RolePermissions(RoleId);
            foreach(ROLEPERMISSION prm in assignedRights)
            {
                tlAssignedPermissions.Nodes.Add(new object[] { prm.FORMNAME, prm.CONTROLTYPE, prm.CONTROLNAME });
            }
        }
      
        //private ROLEPERMISSION GetCurrentRolePermission()
        //{
        //    ROLEPERMISSION rec = new ROLEPERMISSION();
		
        //    rec.FORMNAME = txtFormname.Text;
        //    //rec.CONTROLNAME = txtControlname.Text;
        //    //rec.CONTROLTYPE = cmbControltype.Text;
        //    //if (!(string.IsNullOrEmpty(txtRoleid.Text)))
        //    //    rec.ROLEID = int.Parse(txtRoleid.Text);
        //    rec.REMARKS = txtRemarks.Text;
        //    rec.CREATEDBY = txtCreatedBy.Text;
        //    rec.UPDATEDBY = txtUpdatedBy.Text;
        //    if(dtpCreatedDate.EditValue != null)
        //        rec.CREATEDDATE = dtpCreatedDate.DateTime;
        //        else
        //        rec.CREATEDDATE = null;
        //    if(dtpUpdatedDate.EditValue != null)
        //        rec.UPDATEDDATE = dtpUpdatedDate.DateTime;
        //        else
        //        rec.UPDATEDDATE = null;
        //    return rec;
        //}

        //private void DisplayRolePermission(ROLEPERMISSION rec)
        //{
			
        //    txtFormname.Text = rec.FORMNAME;
        //    //txtControlname.Text = rec.CONTROLNAME;
        //    //cmbControltype.Text = rec.CONTROLTYPE;
        //    //if(rec.ROLEID != null)
        //    //    txtRoleid.Text = rec.ROLEID.ToString();
        //    txtRemarks.Text = rec.REMARKS;
        //    txtCreatedBy.Text = rec.CREATEDBY;
        //    txtUpdatedBy.Text = rec.UPDATEDBY;
        //    dtpCreatedDate.EditValue = rec.CREATEDDATE;
        //    dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
        //}
        
        #endregion
                     
        private void btnQuit_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }
       
        #region "Controls Custom Coded Events "

        private void txtFormname_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            DYNAMIC_SELECTOR_UI frm = new DYNAMIC_SELECTOR_UI();
            frm.NodeSelectionNotify += new SelectionNotificationHandler(frm_FormSelected);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
        }

        void frm_FormSelected(object sender, SelectionEventArgs e)
        {
            if (!(string.IsNullOrEmpty(e.SelectedObject.ToString())))
            {
                txtFormname.Text = e.SelectedObject.ToString();

                PopulateFormControlsTree(txtFormname.Text);
            }
        }
       
        private void btnAssignPermission_Click(object sender, EventArgs e)
        {
            AssignPermission();
        }

        private void tlAllPermissions_DoubleClick(object sender, EventArgs e)
        {
            AssignPermission();
        }

        private void tlAssignedPermissions_DoubleClick(object sender, EventArgs e)
        {
            RevokePermission();
        }
        private void btnRemovePermission_Click(object sender, EventArgs e)
        {
            RevokePermission();
        }

        #endregion

        #region " Helper Methods"

        private void RevokePermission()
        {
            ROLEPERMISSION prm = GetFocusedPermission(tlAssignedPermissions, true);
            if (prm == null) return;
            else
            {
                var foundNode = tlAssignedPermissions.Nodes.Where(n => n.GetDisplayText(0) == prm.FORMNAME && n.GetDisplayText(1) == prm.CONTROLTYPE && n.GetDisplayText(2) == prm.CONTROLNAME).FirstOrDefault();
                if (foundNode != null)
                {
                    int RowsAffected = ROLEPERMISSION_BLL.MyBLL.RevokeRolePermission(prm);
                    if (RowsAffected > 0)
                        tlAssignedPermissions.Nodes.Remove(foundNode);
                    else
                        CommonTasks.ShowPopup("Failed to Revoke Permission !");                  
                }
                else
                {
                    CommonTasks.ShowPopup("Node Not Found !");
                }
            }
        }

        private void AssignPermission()
        {
            ROLEPERMISSION prm = GetFocusedPermission(tlAllPermissions , false);
            if (prm == null) return;
            else
            {
                var foundNode = tlAssignedPermissions.Nodes.Where(n => n.GetDisplayText(0) == prm.FORMNAME && n.GetDisplayText(1) == prm.CONTROLTYPE && n.GetDisplayText(2) == prm.CONTROLNAME).FirstOrDefault();
                if (foundNode == null)
                {                    
                    int RowsAffected = ROLEPERMISSION_BLL.MyBLL.AssignRolePermission(prm);
                    if(RowsAffected > 0)
                        tlAssignedPermissions.Nodes.Add(new object[] { prm.FORMNAME, prm.CONTROLTYPE, prm.CONTROLNAME });
                    else
                        CommonTasks.ShowPopup("Failed to Assign Permission !");
                }
                else
                {
                    CommonTasks.ShowPopup("Already Added !");
                }
            }
        }
    
        private ROLEPERMISSION GetFocusedPermission(TreeList tl , bool removal)
        {
            if (tl.FocusedNode != null)
            {
                if (tl.FocusedNode.Level > 1 && !removal)
                {
                    ROLEPERMISSION prm = new ROLEPERMISSION();
                    prm.FORMNAME = tl.FocusedNode.ParentNode.ParentNode.GetDisplayText(0);
                    prm.CONTROLTYPE = tl.FocusedNode.ParentNode.GetDisplayText(0);
                    prm.CONTROLNAME = tl.FocusedNode.GetDisplayText(1);
                    prm.ROLEID = int.Parse(ldtRole.EditValue.ToString());
                    return prm;
                }
                else
                {
                    if (removal)
                    {
                        ROLEPERMISSION prm = new ROLEPERMISSION();
                        prm.FORMNAME = tl.FocusedNode.GetDisplayText(0);
                        prm.CONTROLTYPE = tl.FocusedNode.GetDisplayText(1);
                        prm.CONTROLNAME = tl.FocusedNode.GetDisplayText(2);
                        prm.ROLEID = int.Parse(ldtRole.EditValue.ToString());
                        return prm;
                    }
                }
            }
            CommonTasks.ShowPopup("Please Select a Valid Node !");
            return null;

        }

        private void PopulateFormControlsTree(string FormName)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            XtraForm frm = Activator.CreateInstance(Type.GetType("AJM.UI_Forms." + FormName)) as XtraForm;
            tlAllPermissions.ClearNodes();
            tlAllPermissions.BeginUnboundLoad();
            TreeListNode node = tlAllPermissions.AppendNode(new object[] { frm.Name }, null);
            foreach (string ControlType in ControlTypes)
            {
                TreeListNode node2 = tlAllPermissions.AppendNode(new object[] { ControlType, ControlType }, node);
                ProcessControls(frm, node2, ControlType);
            }
            tlAllPermissions.EndUnboundLoad();

        }

        private void ProcessControls(Control frm, TreeListNode node, string ControlType)
        {
            foreach (System.Windows.Forms.Control c in frm.Controls)
            {
                if (typeof(DevExpress.XtraLayout.LayoutControl) == c.GetType())
                {
                    foreach (BaseLayoutItem itm in ((DevExpress.XtraLayout.LayoutControl)c).Items)
                    {
                        if (itm.GetType() == typeof(LayoutControlGroup))
                        {
                            foreach (LayoutControlItem lcitm in ((LayoutControlGroup)itm).Items)
                            {
                                if (lcitm.Control == null)
                                    continue;
                                else
                                    if (lcitm.Control.GetType().ToString() == ControlType)
                                    {
                                        tlAllPermissions.AppendNode(new object[] { lcitm.Control.Text, lcitm.Control.Name }, node);
                                    }
                            }
                        }
                    }
                }
                else
                    if (typeof(DevExpress.XtraBars.BarDockControl) == c.GetType())
                    {
                        ProcessControls(c as BarDockControl, node, ControlType);
                    }
                    else
                        if (typeof(DevExpress.XtraBars.Ribbon.RibbonControl) == c.GetType())
                        {
                            ProcessRibbonControls((c as RibbonControl), node, ControlType);
                        }
                        else
                            ProcessControls(c, node, ControlType);
            }
            return;
        }

        private void ProcessRibbonControls(RibbonControl ribbon, TreeListNode node, string ControlType)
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
                            //string ControlType = lnk.Item.GetType().ToString();
                            if (ControlTypes.Contains(ControlType))
                            {
                                if (lnk.Item.GetType().ToString() == ControlType)
                                {
                                    switch (ControlType)
                                    {
                                        case "DevExpress.XtraBars.BarButtonItem":
                                            BarButtonItem btnItm = lnk.Item as BarButtonItem;
                                            tlAllPermissions.AppendNode(new object[] { btnItm.Caption.ToString(), btnItm.Name.ToString() }, node);
                                            continue;

                                        case "DevExpress.XtraBars.BarListItem":
                                            BarListItem lstitm = lnk.Item as BarListItem;
                                            tlAllPermissions.AppendNode(new object[] { lstitm.Caption.ToString(), lstitm.Name.ToString() }, node);
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }      

        #endregion

    }
}





