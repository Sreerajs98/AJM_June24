/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using GenericUtils.SearchControls;
using AJM.Properties;
using AJM.Entities;
using AJM.UtilityClasses;
using AJM.BusinessLogicLayer;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class PAYMENTTERM_UI : XtraForm
    {            
        int? InMemId = null;
        string InMemJobCode = null;
        int? InMemJobRev = null;
        decimal? ProjectValue = null;

        public PAYMENTTERM_UI(string JobCode , int? JobRev , decimal? ProjVal)
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
            InMemJobCode = JobCode;
            InMemJobRev = JobRev;
            ProjectValue = ProjVal;
            btnAdd_Click(null, null);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtPaymentModeId, PAYMENTMODE_BLL.MyBLL.DAL.Select_All(), "NAME", "ID");
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {			
			txtMileStone.Text = "";
			ldtPaymentModeId.EditValue = null;
			txtDescription.Text = "";			
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
			txtPaymentPercentage.Text = "";
			txtPaymentValue.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {
			txtMileStone.Properties.ReadOnly = state;
			ldtPaymentModeId.Properties.ReadOnly = state;
			txtDescription.Properties.ReadOnly = state;			
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;
			txtPaymentPercentage.Properties.ReadOnly = state;
			txtPaymentValue.Properties.ReadOnly = state;
        }      
        private void SetButtonsActiviation(string btnName, bool IsEnabled)
        {
            btnCancel.Enabled = IsEnabled;
            switch (btnName)
            {
                case "btnAdd": btnUpdate.Enabled = !IsEnabled;
                    btnDelete.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    break;

                case "btnUpdate": btnAdd.Enabled = !IsEnabled;
                    btnDelete.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    break;
                case "btnDelete": btnAdd.Enabled = !IsEnabled;
                    btnUpdate.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    break;
                case "btnCancel": btnAdd.Enabled = !IsEnabled;
                    btnUpdate.Enabled = !IsEnabled;
                    btnSearch.Enabled = !IsEnabled;
                    btnDelete.Enabled = !IsEnabled;
                    btnAdd.Caption = "Add New";
                    btnUpdate.Caption = "Update";
                    btnDelete.Caption = "Delete";
                    break;
            }
        }
        private PAYMENTTERM GetCurrentPaymentterm()
        {
            PAYMENTTERM rec = new PAYMENTTERM();
            rec.ID = InMemId;
            rec.JOBCODE = InMemJobCode;
			rec.MILESTONE = txtMileStone.Text;
            if (ldtPaymentModeId.EditValue != null)
                rec.PAYMENTMODEID = int.Parse(ldtPaymentModeId.EditValue.ToString());
            else
                rec.PAYMENTMODEID = null;
			rec.DESCRIPTION = txtDescription.Text;	
			rec.ISACTIVE = ckbIsActive.Checked;
			if (!(string.IsNullOrEmpty(txtPaymentPercentage.Text)))
				rec.PAYMENTPERCENTAGE = decimal.Parse(txtPaymentPercentage.Text);
			if (!(string.IsNullOrEmpty(txtPaymentValue.Text)))
				rec.PAYMENTVALUE = decimal.Parse(txtPaymentValue.Text);
            rec.CREATEDBY = txtCreatedBy.Text;
            rec.UPDATEDBY = txtUpdatedBy.Text;
            if (dtpCreatedDate.EditValue != null)
                rec.CREATEDDATE = dtpCreatedDate.DateTime;
            else
                rec.CREATEDDATE = null;
            if (dtpUpdatedDate.EditValue != null)
                rec.UPDATEDDATE = dtpUpdatedDate.DateTime;
            else
                rec.UPDATEDDATE = null;
            return rec;
        }
     
        private void DisplayPaymentterm(PAYMENTTERM rec)
        {
            InMemId = rec.ID;
            InMemJobCode = rec.JOBCODE;			
			txtMileStone.Text = rec.MILESTONE;

            if (rec.PAYMENTMODEID != null)
                ldtPaymentModeId.EditValue = rec.PAYMENTMODEID;
            else
                ldtPaymentModeId.EditValue = null;

			txtDescription.Text = rec.DESCRIPTION;			
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
			if(rec.PAYMENTPERCENTAGE != null)
				txtPaymentPercentage.Text = rec.PAYMENTPERCENTAGE.ToString();
			if(rec.PAYMENTVALUE != null)
				txtPaymentValue.Text = rec.PAYMENTVALUE.ToString();
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.PAYMENTTERM_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PAYMENTTERM rec = e.SelectedObject as PAYMENTTERM;
            DisplayPaymentterm(rec);
            SetControlsReadOnly(true);           
        }

        #endregion 
        
        private void btnAdd_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnAdd.Caption == "Add New")
            {
                this.ClearControls();
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnAdd.Name,true);
                this.btnAdd.Caption = "Save Item";

                if(!string.IsNullOrEmpty(InMemJobCode))
                {
                    PAYMENTTERM t = new PAYMENTTERM();
                    t.JOBCODE = InMemJobCode;
                    t.JOBREVISION = InMemJobRev;
                    t.PAYMENTPERCENTAGE = 0;
                    t.PAYMENTVALUE = 0;
                    t.ISACTIVE = true;
                    t.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    t.CREATEDDATE = DateTime.Now;
                    t.UPDATEDBY = null;                  
                    t.UPDATEDDATE = null;
                    DisplayPaymentterm(t);
                }
            }
            else
            {
                PAYMENTTERM rec = GetCurrentPaymentterm();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PAYMENTTERM_BLL.MyBLL.Save(rec);
                DisplayPaymentterm(rec);
                this.SetControlsReadOnly(true);
                this.SetButtonsActiviation(btnAdd.Name, false);
                this.btnAdd.Caption = "Add New";
            }
        }
        private void btnUpdate_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnUpdate.Caption == "Update")
            {
                this.btnUpdate.Caption = "Apply Changes";
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnUpdate.Name, true);
            }
            else
            {
                 PAYMENTTERM rec = GetCurrentPaymentterm();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PAYMENTTERM_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDelete_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnDelete.Caption == "Delete")            
            {   
                this.btnDelete.Caption = "Confirm Delete";                
                this.SetButtonsActiviation(btnDelete.Name, true);               
            }
            else
            {
                PAYMENTTERM rec = GetCurrentPaymentterm();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PAYMENTTERM_BLL.MyBLL.Save(rec);                   
                    this.btnDelete.Caption = "Delete";
                    this.ClearControls();
                    this.SetButtonsActiviation(btnDelete.Name, false);
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Delete ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnUpdate.Caption == "Apply Changes" || btnDelete.Caption == "Confirm Delete")
            {
				if(InMemId != null)
                    DisplayPaymentterm(PAYMENTTERM_BLL.MyBLL.DAL.SelectBy_PK(InMemId));
            }
            else
                this.ClearControls();
            this.SetControlsReadOnly(true);
            this.SetButtonsActiviation(btnCancel.Name, false);
        }
        
        private void btnQuit_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        private void txtPaymentPercentage_EditValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPaymentPercentage.Text))
            {
               // txtPaymentValue.Enabled = false;
                txtPaymentValue.Text = ((decimal.Parse(txtPaymentPercentage.Text) * ProjectValue)/100).ToString();
            }
        }

        private void txtPaymentValue_EditValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPaymentValue.Text))
            {
              //  txtPaymentPercentage.Enabled = false;
                txtPaymentPercentage.Text = ((decimal.Parse(txtPaymentValue.Text) / ProjectValue) * 100).ToString();
            }
        }

    }
}





