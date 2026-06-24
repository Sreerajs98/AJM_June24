using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AJM.BusinessLogicLayer;
using GenericUtils;
using AJM.Entities;
using AJM.Extended.Interfaces;

namespace AJM.UserControls
{
    public partial class PhaseSearchUC : DevExpress.XtraEditors.XtraUserControl
    {
        public event PhaseSearchHandler SearchSelection;       

        public PhaseSearchUC()
        {
            InitializeComponent();
            EventsBroadCaster.PhaseStatusChanged +=  EventsBroadCaster_PhaseStatusChanged;
        }       
        void EventsBroadCaster_PhaseStatusChanged(PhaseStatusChangeEventArgs e)
        {
            InitPhaseSearchUC();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PHASE SelectedPhase { get; set; }
        
        public void RefreshSelectedPhase()
        {
            if (SelectedPhase != null)
            {
                SelectedPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(SelectedPhase.PHASECODE);
            }
            UpdateSelectedPhaseDisplay();
        }
        
        public void InitPhaseSearchUC()
        {
            gcPhaseSearch.DataSource = PHASE_BLL.MyBLL.DAL.SelectAllActivePhases();
            RefreshSelectedPhase();
        }

        public void InitPhaseSearchUC(List<PHASE> PhasesList)
        {
            gcPhaseSearch.DataSource = PhasesList;
            RefreshSelectedPhase();
        }                
        private void gcPhaseSearch_DoubleClick(object sender, EventArgs e)
        {
            PHASE ph = gvPhaseSearch.GetFocusedRow() as PHASE;
            if (ph != null)
            {
                this.SelectedPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(ph.PHASECODE,ph.PHASEREVISION);             
                PhaseSearchEvents args = new PhaseSearchEvents();
                args.SelectedPhase = ph;                
                SearchSelection(this, args);             
            }
            UpdateSelectedPhaseDisplay();
        }  
        private void UpdateSelectedPhaseDisplay()
        {
            if(SelectedPhase != null)
            {
                this.SelectedPhase = PHASE_BLL.MyBLL.DAL.SelectCurrentPhase(SelectedPhase.PHASECODE, SelectedPhase.PHASEREVISION);             
                lblPhaseCode.Text = "[" + SelectedPhase.PHASECODE + "]";
                lblRevision.Text = "[" + SelectedPhase.PHASEREVISION + "]";
                lblPhaseStatus.Text = "[" + STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(SelectedPhase.PHASESTATUS).STATUSCODE + "]";
                var currentStatus = STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(SelectedPhase.FINANCESTATUS);
                if (currentStatus != null)
                {
                    lblFinanceStatus.Text = "[" + currentStatus.STATUSCODE + "]";                   
                    lblStsChngDate.Text = SelectedPhase.FINANCESTATUSCHANGE != null
                                             ? "[" + SelectedPhase.FINANCESTATUSCHANGE.Value.ToString("dd-MM-yyyy") + "]"
                                             : "[]";
                }
                else
                {
                    lblFinanceStatus.Text = "[ ]";
                    lblStsChngDate.Text = "[ ]";
                }
            }
            else
            {
                lblPhaseCode.Text = "[ ]";
                lblRevision.Text = "[ ]";
                lblPhaseStatus.Text = "[ ]";
                lblFinanceStatus.Text = "[ ]";
                lblStsChngDate.Text = "[ ]";
            }
        }
    }
}
