using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;
using System.Reflection;
using Securities.BLL;
using DevExpress.XtraLayout;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars;

namespace Securities.UI_Forms
{
    public partial class DYNAMIC_SELECTOR_UI : DevExpress.XtraEditors.XtraForm
    {
        public event SelectionNotificationHandler NodeSelectionNotify;

        #region "Constructors"
     
        public DYNAMIC_SELECTOR_UI()
        {
            InitializeComponent();
            treeList1.BeginUpdate();
            treeList1.Columns.Add();
            treeList1.Columns[0].Caption = "Form_ClassName";
            treeList1.Columns[0].VisibleIndex = 0;
            treeList1.Columns[0].OptionsColumn.ReadOnly = true;
            treeList1.Columns[0].OptionsColumn.AllowEdit = false;

            treeList1.Columns.Add();
            treeList1.Columns[1].Caption = "TypeOfControl";
            treeList1.Columns[1].VisibleIndex = 1;
            treeList1.Columns[1].OptionsColumn.ReadOnly = true;
            treeList1.Columns[1].OptionsColumn.AllowEdit = false;
            treeList1.Columns.Add();
            treeList1.EndUpdate();
            PopulateFormNamesTree();
        }
 
        public DYNAMIC_SELECTOR_UI(string formName, string TypeOfControl):this()
        {            
            PopulateFormControlsTree(formName, TypeOfControl);
        }
        
        #endregion

        #region "Private Processor Methods"

        private void PopulateFormNamesTree()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            Module[] mods = asm.GetModules();
            treeList1.BeginUnboundLoad();
            foreach (Module m in mods)
            {
                foreach (Type t2 in m.GetTypes())
                {
                    if (t2.BaseType != null)
                    {
                        if (t2.BaseType.FullName == "DevExpress.XtraEditors.XtraForm" ||
                            t2.BaseType.FullName == "DevExpress.XtraBars.Ribbon.RibbonForm")
                        {
                            treeList1.AppendNode(new string[] { t2.FullName, t2.Name }, null);
                        }
                    }
                }
            }           
            treeList1.EndUnboundLoad();
        }
        
        private void PopulateFormControlsTree(string FormName, string ControlType)
        {
            Assembly asm = Assembly.GetExecutingAssembly();            
            XtraForm frm = Activator.CreateInstance(Type.GetType("PIM."+FormName)) as XtraForm;
            treeList1.BeginUnboundLoad();
            treeList1.ClearNodes();
            TreeListNode node = treeList1.AppendNode(new object[]{frm.Name},null);
            node = treeList1.AppendNode(new object[] { ControlType, ControlType }, node);           
            ProcessControls(frm, node,ControlType);
            treeList1.EndUnboundLoad();
        }

        private void ProcessControls(Control frm, TreeListNode node, string controlType)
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
                                    if (lcitm.Control.GetType().ToString() == controlType)
                                    {
                                        treeList1.AppendNode(new object[] { lcitm.Control.Text, lcitm.Control.Name }, node);
                                    }                                   
                            }
                        }                      
                    }
                }
                else
                    if (typeof(DevExpress.XtraBars.Ribbon.RibbonControl) == c.GetType())
                    {
                        ProcessRibbonControls((c as RibbonControl), node, controlType);
                    }
                    else
                        ProcessControls(c, node, controlType);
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
                            if (lnk.Item.GetType().ToString() == ControlType) //"DevExpress.XtraBars.BarButtonItem")
                            {
                                switch (ControlType)
                                {
                                    case "DevExpress.XtraBars.BarButtonItem":
                                         BarButtonItem btnItm = lnk.Item as BarButtonItem;
                                         treeList1.AppendNode(new object[] { btnItm.Caption.ToString(), btnItm.Name.ToString() }, node);
                                         continue;

                                    case "DevExpress.XtraBars.BarListItem":
                                        BarListItem lstitm = lnk.Item as BarListItem;
                                        treeList1.AppendNode(new object[] { lstitm.Caption.ToString(), lstitm.Name.ToString() }, node);
                                        break;
                                }
                             
                            }
                        }
                    }
                }

            }
        }

        #endregion

        #region "Events"

        private void treeList1_DoubleClick(object sender, EventArgs e)
        {
            if (NodeSelectionNotify != null)
            {
                SelectionEventArgs args = new SelectionEventArgs();
                args.SelectedObject = treeList1.Selection[0].GetDisplayText(1);
                NodeSelectionNotify(this, args);
            }
            this.Close();
        }
        #endregion




    }
}