using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.BusinessLogicLayer;
using GenericUtils.SearchControls;
using GenericUtils;

namespace AJM.UI_Forms.CustomForms
{
    public partial class STATUSCHANGEHISTORY_UI : DevExpress.XtraEditors.XtraForm
    {
        public STATUSCHANGEHISTORY_UI()
        {
            InitializeComponent();
            gclmnNewState.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.DAL.Select_All(), "STATUSCODE", "ID");
            gclmnPriorState.ColumnEdit = CommonTasks.GetRepItemLookup(STATUSCONFIG_BLL.MyBLL.DAL.Select_All(), "STATUSCODE", "ID");
        }

        private void STATUSCHANGEHISTORY_UI_Load(object sender, EventArgs e)
        {
            gcStatusChangeHistory.DataSource = CHANGEHISTORY_BLL.MyBLL.DAL.Select_All();
        }
    }
}