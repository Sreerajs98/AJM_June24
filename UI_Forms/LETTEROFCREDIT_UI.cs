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
using GenericUtils;
using GenericUtils.CustomEventsAndDeligates;
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class LETTEROFCREDIT_UI : XtraForm
    {
        int? InMemId = null;
     //   string InMemJobCode = null;
        PAYMENTTERM InMemPaymentTerm = null;

        public LETTEROFCREDIT_UI(int? LCId)
        {
            InMemId = LCId;
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
            var lc = LETTEROFCREDIT_BLL.MyBLL.DAL.SelectBy_PK(InMemId);
            DisplayLetterofcredit(lc);
            btnAdd.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;            
        }

        public LETTEROFCREDIT_UI(PAYMENTTERM pymntTerm)
        {           
            InMemPaymentTerm = pymntTerm;
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
            btnAdd_Click(null, null);
        }
      
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			CommonTasks.GetLookupEdit(ldtPaymentTermId,PAYMENTTERM_BLL.MyBLL.DAL.Select_All(),"MILESTONE","ID");
			dtpReceivedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpReceivedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpAmendedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpAmendedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpLastShipmentDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpLastShipmentDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpLCExpiryDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpLCExpiryDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtLCNumber.Text = "";
			dtpReceivedDate.EditValue = DateTime.Now;
			dtpAmendedDate.EditValue = DateTime.Now;
			dtpLastShipmentDate.EditValue = DateTime.Now;
			dtpLCExpiryDate.EditValue = DateTime.Now;
			txtChargesTobeBornedBy.Text = "";
			txtRemarks.Text = "";
			txtJobCode.Text = "";
			txtJobRevision.Text = "";
			ldtPaymentTermId.EditValue = null;
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;
			txtLCNumber.Properties.ReadOnly = state;
			dtpReceivedDate.Properties.ReadOnly = state;
			dtpAmendedDate.Properties.ReadOnly = state;
			dtpLastShipmentDate.Properties.ReadOnly = state;
			dtpLCExpiryDate.Properties.ReadOnly = state;
			txtChargesTobeBornedBy.Properties.ReadOnly = state;
			txtRemarks.Properties.ReadOnly = state;
			txtJobCode.Properties.ReadOnly = true;
			txtJobRevision.Properties.ReadOnly = true;
			ldtPaymentTermId.Properties.ReadOnly = true;
			txtCreatedBy.Properties.ReadOnly = true;
			txtUpdatedBy.Properties.ReadOnly = true;
			dtpCreatedDate.Properties.ReadOnly = true;
			dtpUpdatedDate.Properties.ReadOnly = true;
			ckbIsActive.Properties.ReadOnly = true;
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
        private LETTEROFCREDIT GetCurrentLetterofcredit()
        {
            LETTEROFCREDIT rec = new LETTEROFCREDIT();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			rec.LC_NUMBER = txtLCNumber.Text;
			if(dtpReceivedDate.EditValue != null)
				rec.RECEIVEDDATE = dtpReceivedDate.DateTime;
				else
				rec.RECEIVEDDATE = null;
			if(dtpAmendedDate.EditValue != null)
				rec.AMENDEDDATE = dtpAmendedDate.DateTime;
				else
				rec.AMENDEDDATE = null;
			if(dtpLastShipmentDate.EditValue != null)
				rec.LASTSHIPMENTDATE = dtpLastShipmentDate.DateTime;
				else
				rec.LASTSHIPMENTDATE = null;
			if(dtpLCExpiryDate.EditValue != null)
				rec.LCEXPIRYDATE = dtpLCExpiryDate.DateTime;
				else
				rec.LCEXPIRYDATE = null;
			rec.CHARGESTOBEBORNEDBY = txtChargesTobeBornedBy.Text;
			rec.REMARKS = txtRemarks.Text;
			rec.JOBCODE = txtJobCode.Text;
			if (!(string.IsNullOrEmpty(txtJobRevision.Text)))
				rec.JOBREVISION = int.Parse(txtJobRevision.Text);
			if(ldtPaymentTermId.EditValue != null)
				rec.PAYMENTTERMID = int.Parse(ldtPaymentTermId.EditValue.ToString());
				else
				rec.PAYMENTTERMID = null;
			rec.CREATEDBY = txtCreatedBy.Text;
			rec.UPDATEDBY = txtUpdatedBy.Text;
			if(dtpCreatedDate.EditValue != null)
				rec.CREATEDDATE = dtpCreatedDate.DateTime;
				else
				rec.CREATEDDATE = null;
			if(dtpUpdatedDate.EditValue != null)
				rec.UPDATEDDATE = dtpUpdatedDate.DateTime;
				else
				rec.UPDATEDDATE = null;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayLetterofcredit(LETTEROFCREDIT rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			txtLCNumber.Text = rec.LC_NUMBER;
			dtpReceivedDate.EditValue = rec.RECEIVEDDATE;
			dtpAmendedDate.EditValue = rec.AMENDEDDATE;
			dtpLastShipmentDate.EditValue = rec.LASTSHIPMENTDATE;
			dtpLCExpiryDate.EditValue = rec.LCEXPIRYDATE;
			txtChargesTobeBornedBy.Text = rec.CHARGESTOBEBORNEDBY;
			txtRemarks.Text = rec.REMARKS;
			txtJobCode.Text = rec.JOBCODE;
			if(rec.JOBREVISION != null)
				txtJobRevision.Text = rec.JOBREVISION.ToString();
			if(rec.PAYMENTTERMID != null)
				ldtPaymentTermId.EditValue = rec.PAYMENTTERMID;
				else
				ldtPaymentTermId.EditValue = null;
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.LETTEROFCREDIT_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            LETTEROFCREDIT rec = e.SelectedObject as LETTEROFCREDIT;
            DisplayLetterofcredit(rec);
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

                if (InMemPaymentTerm != null)
                {
                    var jb = JOB_BLL.MyBLL.DAL.SelectActiveJob_ByJobCode(InMemPaymentTerm.JOBCODE);
                    LETTEROFCREDIT lc = new LETTEROFCREDIT();
                    lc.JOBCODE = InMemPaymentTerm.JOBCODE;
                    lc.JOBREVISION = InMemPaymentTerm.JOBREVISION;
                    lc.PAYMENTTERMID = InMemPaymentTerm.ID;
                    lc.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    lc.CREATEDDATE = DateTime.Now;
                    lc.UPDATEDBY =null;
                    lc.UPDATEDDATE = null;     
                    lc.ISACTIVE = true;
                    DisplayLetterofcredit(lc);
                }
                else
                    throw new ApplicationException("Unknown jobcode encountered, Aborting");
            }
            else
            {
                LETTEROFCREDIT rec = GetCurrentLetterofcredit();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                LETTEROFCREDIT_BLL.MyBLL.Save(rec);
                DisplayLetterofcredit(rec);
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
                 LETTEROFCREDIT rec = GetCurrentLetterofcredit();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    LETTEROFCREDIT_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                LETTEROFCREDIT rec = GetCurrentLetterofcredit();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    LETTEROFCREDIT_BLL.MyBLL.Save(rec);                   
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
				if(txtId.Text != "")
					DisplayLetterofcredit(LETTEROFCREDIT_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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
      
    }
}





