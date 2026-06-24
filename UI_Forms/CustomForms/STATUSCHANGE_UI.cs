using DevExpress.XtraEditors;
using AJM.BusinessLogicLayer;
using AJM.Entities;
using AJM.Utils;
using Securities.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GenericUtils.SearchControls;
using GenericUtils;

namespace AJM.UI_Forms.CustomForms
{
    public partial class STATUSCHANGE_UI : XtraForm
    {
        ISourceInfo InMemSourceInfo = null;
        private Departments Dept;

        public STATUSCHANGE_UI(ISourceInfo SourceInfo, Departments dept)
        {
            InitializeComponent();
            Dept = dept;
            InMemSourceInfo = SourceInfo;
           
            InitControls();
        }
       
        private void InitControls()
        {           
            dtpStatusChangeDate.EditValue = DateTime.Now;
            ldtSourceStatus.EditValue = null;
            txtRevNo.Text = ACTIVITYPLAN_BLL.MyBLL.GetCurrentBRF_RevNo(InMemSourceInfo.SourceCode, InMemSourceInfo.SourceRev).ToString();
            txtRevNo.ReadOnly = true;
            List<STATUSCONFIG> selectableStatuses = null;
            if (InMemSourceInfo is BUILDING)
            {
                selectableStatuses = STATUSCONFIG_BLL.MyBLL.Select_AllActiveBuildingStatuses(Dept.ToString(), true);
            }
            else
                if (InMemSourceInfo is PHASE)
                    selectableStatuses = STATUSCONFIG_BLL.MyBLL.Select_AllActivePhaseStatuses(Dept.ToString(), true);

            selectableStatuses = selectableStatuses.Where(p => p.ID != InMemSourceInfo.CurrentStatusId).ToList();
            CommonTasks.GetLookupEdit(ldtSourceStatus, selectableStatuses, "STATUSCODE", "ID");
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ldtSourceStatus.EditValue != null)
            {
                int newStateId = int.Parse(ldtSourceStatus.EditValue.ToString());
                WAITPOPUP.Show("Processing ...");
                try
                {
                    int? activityRevNo = int.Parse(txtRevNo.Text);
                    CHANGEHISTORY_BLL.MyBLL.SaveStatusChange(InMemSourceInfo, Dept.ToString(), newStateId, dtpStatusChangeDate.DateTime, activityRevNo, txtStsChngRemarks.Text);
                    WAITPOPUP.Hide();
                }
                catch (Exception ee)
                {
                    WAITPOPUP.Hide();
                }
                this.Close();
            }
            else
            {
                CommonTasks.ShowPopup("Please Select a Valid Status before Proceeding !");
            }
        }

        //private void SetJIEcontrols(int? currentStatusId)
        //{
        //    if (currentStatusId == (int)ActionStatuses.JIE)
        //    {
        //        lciChangeDate.Text = "Status Change Date";
        //        dtpStatusChangeDate.EditValue = DateTime.Now;
        //        txtRevNo.Text = ACTIVITYPLAN_BLL.MyBLL.GetCurrentBRF_RevNo(SrcCode, SrcRev).ToString();
               
        //    }
        //    else
        //    {
        //        lciChangeDate.Text = "Status Change Date";
        //        dtpStatusChangeDate.EditValue = DateTime.Now;
        //        txtRevNo.Text = ACTIVITYPLAN_BLL.MyBLL.GetCurrentBRF_RevNo(SrcCode, SrcRev).ToString();
        //        dtpStatusChangeDate.EditValue = DateTime.Now;
        //    }
        //}

        private void ldtSourceStatus_EditValueChanged(object sender, EventArgs e)
        {
            if(ldtSourceStatus.EditValue != null)
            {
                var stsAct = ldtSourceStatus.GetSelectedDataRow() as STATUSCONFIG;
                if (stsAct != null)
                {
                   // SetJIEcontrols(stsAct.ID);
                    if (stsAct.STATUSCODE == ActionStatuses.FIP.ToString() ||
                         stsAct.STATUSCODE == ActionStatuses.FIC.ToString() ||
                         stsAct.STATUSCODE == ActionStatuses.SIP.ToString() ||
                         stsAct.STATUSCODE == ActionStatuses.SIC.ToString()
                        )
                    {
                        if (InMemSourceInfo is PHASE)
                        {
                            var Phz = InMemSourceInfo as PHASE;
                            if (!(Phz.FINANCESTATUS == (int)FinanceStatuses.SC || Phz.FINANCESTATUS == (int)FinanceStatuses.PC))
                            {
                                CommonTasks.ShowPopup("Phase should be in SC or PC status to achive this status");
                                ldtSourceStatus.EditValue = null;
                            }
                        }
                    }

                }
            }
        }
    }
}
