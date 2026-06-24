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

namespace AJM.UserControls
{
    public partial class BuildingSearchUC :   DevExpress.XtraEditors.XtraUserControl
    {
        public event BuildingSearchHandler SearchSelection;

        private BUILDING Building = null;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BUILDING SelectedBuilding
        {

            get
            {
                return Building;
            }
            set
            {
                Building = value;
            }
        }

        public BuildingSearchUC()
        {
            InitializeComponent();
        }

        public void RefreshSelectedBuilding()
        {
            if (SelectedBuilding != null)
            {
                SelectedBuilding = BUILDING_BLL.MyBLL.DAL.SelectCurrentBuilding(SelectedBuilding.BUILDINGCODE);
            }
            UpdateSelectedPhaseDisplay();
        }

        public void InitBuildingSearchUC(List<BUILDING> buildingList)
        {
            gcBuildingsSearch.DataSource = buildingList;
            RefreshSelectedBuilding();
        }

        public void InitBuildingSearchUC()
        {
            gcBuildingsSearch.DataSource = BUILDING_BLL.MyBLL.DAL.SelectAllActiveBuildings();
            RefreshSelectedBuilding();          
        }      
        
        private void gcBuildingSearch_DoubleClick(object sender, EventArgs e)
        {
            BUILDING bdg = gvPhaseSearch.GetFocusedRow() as BUILDING;
            if (bdg != null)
            {
                this.SelectedBuilding = bdg;
                BuildingSearchEvents args = new BuildingSearchEvents();
                args.SelectedBuilding = bdg;
                SearchSelection(this, args);             
            }
            UpdateSelectedPhaseDisplay();
        }  
        private void UpdateSelectedPhaseDisplay()
        {
            if(this.Building != null)
            {
                lblBuildingCode.Text = "[" + Building.BUILDINGCODE + "]";
                lblRevision.Text = "[" + Building.BUILDINGREVISION + "]";
                lblBuildingStatus.Text = "[" + STATUSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(Building.BUILDINGSTATUS).STATUSCODE + "]";
               // lblFinanceStatus.Text = "[" + STATUSACTIONSCONFIG_BLL.MyBLL.DAL.SelectBy_PK(Building.FINANCESTATUS).STATUSCODE + "]";
            }
            else
            {
                lblBuildingCode.Text = "[ ]";
                lblRevision.Text = "[ ]";
                lblBuildingStatus.Text = "[ ]";
             //   lblFinanceStatus.Text = "[ ]";
            }
        }
    }
}
