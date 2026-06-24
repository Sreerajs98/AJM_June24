using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.Entities;
using AJM.UI_Forms;
using AJM.BusinessLogicLayer;
using AJM.Utils;
using GenericUtils.SearchControls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using Securities.BusinessLogicLayer;
using GenericUtils;

namespace AJM.UserControls
{
    public partial class ActivityPlannerUC : DevExpress.XtraEditors.XtraUserControl
    {       
        Departments Dept;
        ISourceInfo InMemSource;

        public event ActivityPlanUpdatesHandler ActivityPlanChanged;

        public ActivityPlannerUC()
        {
            InitializeComponent();
        }

        public void InitActivityPlanner(ISourceInfo Source, Departments dept)
        {
           
            InMemSource = Source;
            Dept = dept;
            gclmnActivity.ColumnEdit = CommonTasks.GetRepItemLookup(ACTIVITY_BLL.MyBLL.DAL.Select_All(), "ACTIVITYNAME", "ID");
            gclmnActivityActionId.ColumnEdit = CommonTasks.GetRepItemLookup(ACTIVITYACTION_BLL.MyBLL.DAL.Select_All(), "ACTIONNAME", "ID");
            ReLoadActivityPlans();
        }
        private void btniAddNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (InMemSource != null)
            {
                if (InMemSource.SourceType == SourceTypes.Phase.ToString() || InMemSource.SourceType == SourceTypes.Building.ToString())
                {
                    CommonTasks.ShowPopup("This Feature has been Moved to Bulk Update Screen !");
                    return;
                }
                ACTIVITYPLAN_UI frm = new ACTIVITYPLAN_UI(InMemSource, Dept);
                frm.ShowDialog();
            }
            else
                CommonTasks.ShowPopup("Please Select a Valid Phase or Building before proceeding.");
            if(ActivityPlanChanged != null)
                 ActivityPlanChanged(this, null);
            else
                CommonTasks.ShowPopup("No Job Found Subscribed for Status Updates Propagation.");
            ReLoadActivityPlans();
        }

        private void ReLoadActivityPlans()
        {
            if (InMemSource != null)
            {
                 var plans = ACTIVITYPLAN_BLL.MyBLL.DAL.Get_SourceActivityPlans(InMemSource.SourceCode);
                 if (plans.Count > 0)
                 {
                     gcDrawingsPlan.DataSource = null;
                     gcDrawingsPlan.DataSource = plans.OrderBy(p=>p.ID);                  
                     
                 }
                 else
                     gcDrawingsPlan.DataSource = null;
            }
        }

        private void gvDrawingsPlan_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType != GridMenuType.Row) return;
            var view = (GridView)sender;


            var loggedInRole = ROLE_BLL.MyBLL.GetLoggedInUserRoles();
            var loggedInRoleCaption = loggedInRole[0].NAME.ToLower();
            if (loggedInRoleCaption.Contains("manager") || loggedInRoleCaption.Contains("administrator"))
            {
                var mitm = new DXMenuItem("Update Activity Plan");
                mitm.Click += mitm_Click;
                e.Menu.Items.Add(mitm);
            }
        }

        void mitm_Click(object sender, EventArgs e)
        {
            var gvDataSource = gvDrawingsPlan.DataSource as List<ACTIVITYPLAN>;
            if (gvDrawingsPlan.FocusedRowHandle >= 0)
            {
                var fr = gvDrawingsPlan.GetFocusedRow() as ACTIVITYPLAN;//  gvDrawingsPlan.FocusedRowHandle);
                if(fr.INITIATINGDEPT ==  Dept.ToString())
                {
                    Departments currDept;
                    Enum.TryParse(fr.INITIATINGDEPT, true, out currDept);

                    var fr2 = new ACTIVITYPLAN_UI(fr, InMemSource, currDept);
                    fr2.ShowDialog();
                    ReLoadActivityPlans();
                }
                else
                {
                    CommonTasks.ShowPopup("You are Authorized for your Own Dept Updates Only");
                }
                
               // MessageBox.Show(fr.ID.ToString());
            }
        }

    }
}
