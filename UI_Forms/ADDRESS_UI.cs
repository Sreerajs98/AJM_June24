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
    public partial class ADDRESS_UI : XtraForm
    {
        int? InMemoryId = null;
        int? InMemoryPartyId = null;
        public ADDRESS_UI()
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);            
        }
        public ADDRESS_UI(int? PartyId)
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
            InMemoryPartyId = PartyId;
            btnAdd_Click(null, null);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			CommonTasks.GetLookupEdit(ldtPartyId,PARTY_BLL.MyBLL.DAL.Select_All(),"NAME","ID");
        }
        private void ClearControls()
        {	
			txtOfficeTitle.Text = "";
			txtFlatNumber.Text = "";
			txtStreet.Text = "";
			txtEmirate.Text = "";
			txtState.Text = "";
			txtCountry.Text = "";
			txtContactNo.Text = "";
			txtContactPerson.Text = "";
			cmbAddressType.Text = "";
			ldtPartyId.EditValue = null;
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtOfficeTitle.Properties.ReadOnly = state;
			txtFlatNumber.Properties.ReadOnly = state;
			txtStreet.Properties.ReadOnly = state;
			txtEmirate.Properties.ReadOnly = state;
			txtState.Properties.ReadOnly = state;
			txtCountry.Properties.ReadOnly = state;
			txtContactNo.Properties.ReadOnly = state;
			txtContactPerson.Properties.ReadOnly = state;
			cmbAddressType.Properties.ReadOnly = state;
			ldtPartyId.Properties.ReadOnly = state;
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
        private ADDRESS GetCurrentAddress()
        {
            ADDRESS rec = new ADDRESS();
            rec.ID = InMemoryId;
			rec.OFFICETITLE = txtOfficeTitle.Text;
			rec.FLATNUMBER = txtFlatNumber.Text;
			rec.STREET = txtStreet.Text;
			rec.EMIRATE = txtEmirate.Text;
			rec.STATE = txtState.Text;
			rec.COUNTRY = txtCountry.Text;
			rec.CONTACTNO = txtContactNo.Text;
			rec.CONTACTPERSON = txtContactPerson.Text;
			rec.ADDRESSTYPE = cmbAddressType.Text;
			if(ldtPartyId.EditValue != null)
				rec.PARTYID = int.Parse(ldtPartyId.EditValue.ToString());
				else
				rec.PARTYID = null;
            return rec;
        }

        private void DisplayAddress(ADDRESS rec)
        {
            InMemoryId = rec.ID;
            txtOfficeTitle.Text = rec.OFFICETITLE;
            txtFlatNumber.Text = rec.FLATNUMBER;
            txtStreet.Text = rec.STREET;
            txtEmirate.Text = rec.EMIRATE;
            txtState.Text = rec.STATE;
            txtCountry.Text = rec.COUNTRY;
            txtContactNo.Text = rec.CONTACTNO;
            txtContactPerson.Text = rec.CONTACTPERSON;
            cmbAddressType.Text = rec.ADDRESSTYPE;
            if (rec.PARTYID != null)
                ldtPartyId.EditValue = rec.PARTYID;
            else
                ldtPartyId.EditValue = null;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.ADDRESS_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ADDRESS rec = e.SelectedObject as ADDRESS;
            DisplayAddress(rec);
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
                if(InMemoryPartyId != null)
                {
                    ldtPartyId.EditValue = InMemoryPartyId;
                    ldtPartyId.ReadOnly = true;
                    
                }
            }
            else
            {
                ADDRESS rec = GetCurrentAddress();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                ADDRESS_BLL.MyBLL.Save(rec);
                DisplayAddress(rec);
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
                 ADDRESS rec = GetCurrentAddress();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    ADDRESS_BLL.MyBLL.Save(rec);					
                    this.SetButtonsActiviation(btnUpdate.Name, false);
                    this.SetControlsReadOnly(true);
                    this.btnUpdate.Caption = "Update";
                }
                else
                    MessageBox.Show("Please Select a Valid Record to Update ", " ALERT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                ADDRESS rec = GetCurrentAddress();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ADDRESS_BLL.MyBLL.Save(rec);                   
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
                if (InMemoryId != null)
                    DisplayAddress(ADDRESS_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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





