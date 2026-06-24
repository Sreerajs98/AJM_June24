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
    public partial class JOBNORESERVATION_UI : XtraForm
    {            
        
        public JOBNORESERVATION_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			dtpReservationDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpReservationDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpConversionDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpConversionDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtJobNumber.Text = "";
			dtpReservationDate.EditValue = DateTime.Now;
			txtReservedBy.Text = "";
			ckbIsConvertedToJob.Checked = false;
			txtConvertedToJobBy.Text = "";
			dtpConversionDate.EditValue = DateTime.Now;
			txtRemarks.Text = "";
			txtPrefixChar.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = true;			
            dtpReservationDate.Properties.ReadOnly = true;
            txtReservedBy.Properties.ReadOnly = true;
            ckbIsConvertedToJob.Properties.ReadOnly = true;
            txtConvertedToJobBy.Properties.ReadOnly = true;
            dtpConversionDate.Properties.ReadOnly = true;
            txtPrefixChar.Properties.ReadOnly = state;
            txtJobNumber.Properties.ReadOnly = state;
			txtRemarks.Properties.ReadOnly = state;
			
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
        private JOBNORESERVATION GetCurrentJobnoreservation()
        {
            JOBNORESERVATION rec = new JOBNORESERVATION();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			if (!(string.IsNullOrEmpty(txtJobNumber.Text)))
				rec.JOBNUMBER = int.Parse(txtJobNumber.Text);
			if(dtpReservationDate.EditValue != null)
				rec.RESERVATIONDATE = dtpReservationDate.DateTime;
				else
				rec.RESERVATIONDATE = null;
			rec.RESERVEDBY = txtReservedBy.Text;
			rec.ISCONVERTEDTOJOB = ckbIsConvertedToJob.Checked;
			rec.CONVERTEDTOJOBBY = txtConvertedToJobBy.Text;
			if(dtpConversionDate.EditValue != null)
				rec.CONVERSIONDATE = dtpConversionDate.DateTime;
				else
				rec.CONVERSIONDATE = null;
			rec.REMARKS = txtRemarks.Text;
			rec.PREFIXCHAR = txtPrefixChar.Text;
            return rec;
        }
     
        private void DisplayJobnoreservation(JOBNORESERVATION rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
            if (rec.JOBNUMBER != null)
            {
                txtJobNumber.Text = string.Format("{0:D4}",rec.JOBNUMBER);
            }
			dtpReservationDate.EditValue = rec.RESERVATIONDATE;
			txtReservedBy.Text = rec.RESERVEDBY;
            ckbIsConvertedToJob.Checked = rec.ISCONVERTEDTOJOB == true ? true : false;
			txtConvertedToJobBy.Text = rec.CONVERTEDTOJOBBY;
			dtpConversionDate.EditValue = rec.CONVERSIONDATE;
			txtRemarks.Text = rec.REMARKS;
			txtPrefixChar.Text = rec.PREFIXCHAR;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.JOBNORESERVATION_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            JOBNORESERVATION rec = e.SelectedObject as JOBNORESERVATION;
            DisplayJobnoreservation(rec);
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

                JOBNORESERVATION jr = new JOBNORESERVATION();
                jr.RESERVATIONDATE = DateTime.Now;
                jr.RESERVEDBY = "";
                jr.PREFIXCHAR = "A";
                DisplayJobnoreservation(jr);
                
            }
            else
            {
                if (txtJobNumber.Text.Contains("_") || string.IsNullOrEmpty(txtJobNumber.Text))
                {
                    CommonTasks.ShowPopup("Please Validate JobNumber Input");
                    return;
                }

                JOBNORESERVATION rec = GetCurrentJobnoreservation();
				rec.CurrentState = RECORDSTATE.Record_Added;	          
                JOBNORESERVATION_BLL.MyBLL.Save(rec);
                DisplayJobnoreservation(rec);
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
                 JOBNORESERVATION rec = GetCurrentJobnoreservation();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    JOBNORESERVATION_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ","ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                JOBNORESERVATION rec = GetCurrentJobnoreservation();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    JOBNORESERVATION_BLL.MyBLL.Save(rec);                   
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
					DisplayJobnoreservation(JOBNORESERVATION_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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





