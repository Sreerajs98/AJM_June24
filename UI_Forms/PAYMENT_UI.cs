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
//////////////////////////////////////////////////////////////////////////
namespace AJM.UI_Forms
{
    public partial class PAYMENT_UI : XtraForm
    {
        PHASE InMemPhase = null;
        
        public PAYMENT_UI(PHASE ph)
        {
            InMemPhase = ph;
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);           
            btnAdd_Click(null, null);

        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtCurrencyCode, CURRENCY_BLL.MyBLL.DAL.Select_All(), "CODE", "CODE");
            CommonTasks.GetLookupEdit(ldtPhaseCode, PHASE_BLL.MyBLL.DAL.Select_All(), "PHASECODE", "PHASECODE");
            CommonTasks.GetLookupEdit(ldtSubcontractorId, PARTY_BLL.MyBLL.DAL.Select_PhaseSubContractors(InMemPhase.PHASECODE), "NAME", "ID");

			dtpTransactionDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpTransactionDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			dtpTransactionDate.EditValue = DateTime.Now;
            ldtCurrencyCode.EditValue = null;
			txtCurrencyRate.Text = "";
			txtTransactionAmount.Text = "";
			txtFunctionalAmount.Text = "";
			txtPurchaseOrderRef.Text = "";
			txtInvoiceRef.Text = "";
			txtPaymentNotes.Text = "";
			txtPhaseRevision.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
			ldtPhaseCode.EditValue = null;
            ldtSubcontractorId.EditValue = null;
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;
			dtpTransactionDate.Properties.ReadOnly = true;
            ldtCurrencyCode.Properties.ReadOnly = true;
			txtCurrencyRate.Properties.ReadOnly = true;
			txtTransactionAmount.Properties.ReadOnly = state;
			txtFunctionalAmount.Properties.ReadOnly = true;
			txtPurchaseOrderRef.Properties.ReadOnly = state;
			txtInvoiceRef.Properties.ReadOnly = state;
			txtPaymentNotes.Properties.ReadOnly = state;
            ldtSubcontractorId.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = true;
			txtUpdatedBy.Properties.ReadOnly = true;
			dtpCreatedDate.Properties.ReadOnly = true;
			dtpUpdatedDate.Properties.ReadOnly = true;
			ckbIsActive.Properties.ReadOnly = true;
			ldtPhaseCode.Properties.ReadOnly = true;
            txtPhaseRevision.Properties.ReadOnly = true;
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
        private PAYMENT GetCurrentPayment()
        {
            PAYMENT rec = new PAYMENT();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			if(dtpTransactionDate.EditValue != null)
				rec.TRANSACTIONDATE = dtpTransactionDate.DateTime;
				else
				rec.TRANSACTIONDATE = null;
            if (ldtCurrencyCode.EditValue != null)
                rec.CURRENCYCODE = ldtCurrencyCode.EditValue.ToString();
            else
                rec.CURRENCYCODE = null;

            if (ldtSubcontractorId.EditValue != null)
                rec.SUBCONTRACTORID = int.Parse(ldtSubcontractorId.EditValue.ToString());
            else
                rec.SUBCONTRACTORID = null;

            if (ldtPhaseCode.EditValue != null)
                rec.PHASECODE = ldtPhaseCode.EditValue.ToString();
            else
                rec.PHASECODE = null;
            if (!(string.IsNullOrEmpty(txtPhaseRevision.Text)))
                rec.PHASEPAYMENTREV = int.Parse(txtPhaseRevision.Text);
			
			if (!(string.IsNullOrEmpty(txtCurrencyRate.Text)))
				rec.CURRENCYRATE = decimal.Parse(txtCurrencyRate.Text);
			if (!(string.IsNullOrEmpty(txtTransactionAmount.Text)))
				rec.TRANSACTIONAMOUNT = decimal.Parse(txtTransactionAmount.Text);
			if (!(string.IsNullOrEmpty(txtFunctionalAmount.Text)))
				rec.FUNCTIONALAMOUNT = decimal.Parse(txtFunctionalAmount.Text);
			rec.PURCHASEORDER_REF = txtPurchaseOrderRef.Text;
			rec.INVOICE_REF = txtInvoiceRef.Text;
            rec.PAYMENTNOTES = txtPaymentNotes.Text;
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
     
        private void DisplayPayment(PAYMENT rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			dtpTransactionDate.EditValue = rec.TRANSACTIONDATE;

            if (rec.CURRENCYCODE != null)
                ldtCurrencyCode.EditValue = rec.CURRENCYCODE;
            else
                ldtCurrencyCode.EditValue = null;

            if (rec.PHASECODE != null)
                ldtPhaseCode.EditValue = rec.PHASECODE;
            else
                ldtPhaseCode.EditValue = null;

            if (rec.SUBCONTRACTORID != null)
                ldtSubcontractorId.EditValue = rec.SUBCONTRACTORID;
            else
                ldtSubcontractorId.EditValue = null;

            if (rec.PHASEPAYMENTREV != null)
                txtPhaseRevision.Text = rec.PHASEPAYMENTREV.ToString();
           
			if(rec.CURRENCYRATE != null)
				txtCurrencyRate.Text = rec.CURRENCYRATE.ToString();
			if(rec.TRANSACTIONAMOUNT != null)
				txtTransactionAmount.Text = rec.TRANSACTIONAMOUNT.ToString();
			if(rec.FUNCTIONALAMOUNT != null)
				txtFunctionalAmount.Text = rec.FUNCTIONALAMOUNT.ToString();
			txtPurchaseOrderRef.Text = rec.PURCHASEORDER_REF;
			txtInvoiceRef.Text = rec.INVOICE_REF;
			txtPaymentNotes.Text = rec.PAYMENTNOTES;            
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
            frm.SearchSource = DataAccessLogic.PAYMENT_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PAYMENT rec = e.SelectedObject as PAYMENT;
            DisplayPayment(rec);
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

                if (InMemPhase != null)
                {
                    PAYMENT pymnt = new PAYMENT();
                    pymnt.PHASECODE = InMemPhase.PHASECODE;
                    pymnt.PHASEPAYMENTREV = InMemPhase.PHASEREVISION;
                    pymnt.ISACTIVE = true;
                    pymnt.TRANSACTIONDATE = DateTime.Now;
                    pymnt.TRANSACTIONAMOUNT = 0;
                    pymnt.FUNCTIONALAMOUNT = 0;
                    pymnt.CURRENCYRATE = InMemPhase.SUBCONTCURRENCYRATE;
                    pymnt.CURRENCYCODE = InMemPhase.SUBCONTCURRENCY;
                    pymnt.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    pymnt.CREATEDDATE = DateTime.Now;
                    pymnt.UPDATEDBY = null;
                    pymnt.UPDATEDDATE = null; 
                    DisplayPayment(pymnt);
                }
            }
            else
            {
                PAYMENT rec = GetCurrentPayment();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PAYMENT_BLL.MyBLL.Save(rec);
                DisplayPayment(rec);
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
                 PAYMENT rec = GetCurrentPayment();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PAYMENT_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", "  ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                PAYMENT rec = GetCurrentPayment();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PAYMENT_BLL.MyBLL.Save(rec);                   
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
					DisplayPayment(PAYMENT_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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

        private void ldtPhaseCode_EditValueChanged(object sender, EventArgs e)
        {
            PHASE ph = ldtPhaseCode.GetSelectedDataRow() as PHASE;
            if(ph != null)
            {
                txtPhaseRevision.Text = ph.PHASEREVISION.ToString();
            }
        }

        private void txtTransactionAmount_KeyUp(object sender, KeyEventArgs e)
        {
            Populate_ProjectValues();
        }
       
        private void txtCurrencyRate_KeyUp(object sender, KeyEventArgs e)
        {
            Populate_ProjectValues();
        }
        private void ldtCurrencyCode_EditValueChanged(object sender, EventArgs e)
        {
            Populate_ProjectValues();
        }
        private void Populate_ProjectValues()
        {
            if (!string.IsNullOrEmpty(txtTransactionAmount.Text))
            {
                decimal? projValue = decimal.Parse(txtTransactionAmount.Text);
                txtFunctionalAmount.Text = (projValue * decimal.Parse(txtCurrencyRate.Text)).ToString();
            }
        }

      
      
    }
}





