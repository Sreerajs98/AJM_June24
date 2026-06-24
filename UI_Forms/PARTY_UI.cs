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

namespace AJM.UI_Forms
{
    public partial class PARTY_UI : XtraForm
    {
        int? InMemoryId = null;

        public PARTY_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
        }
        private void ClearControls()
        {			
			txtName.Text = "";
            txtOraCustId.Text = "";
			txtContactNo.Text = "";
			ckbIsCustomer.Checked = false;
			ckbIsSupplier.Checked = false;
			ckbIsSubContractor.Checked = false;
			ckbIsActive.Checked = false;
			txtTRNNumber.Text = "";
            txtEmailAddress.Text = "";
            txtWebsite.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtName.Properties.ReadOnly = state;
			txtContactNo.Properties.ReadOnly = state;
			ckbIsCustomer.Properties.ReadOnly = state;
			ckbIsSupplier.Properties.ReadOnly = state;
			ckbIsSubContractor.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;			
            txtEmailAddress.Properties.ReadOnly = state;
            txtWebsite.Properties.ReadOnly = state;
            txtTRNNumber.Properties.ReadOnly = state;
            txtOraCustId.Properties.ReadOnly = state;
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
        private PARTY GetCurrentPARTY()
        {
            PARTY rec = new PARTY();
            rec.ID = InMemoryId;
			rec.NAME = txtName.Text;

			rec.CONTACTNO = txtContactNo.Text;
			rec.ISCUSTOMER = ckbIsCustomer.Checked;
			rec.ISSUPPLIER = ckbIsSupplier.Checked;
			rec.ISSUBCONTRACTOR = ckbIsSubContractor.Checked;
			rec.ISACTIVE = ckbIsActive.Checked;
			rec.TRN_NUMBER = txtTRNNumber.Text;
            rec.ORACUSTID = txtOraCustId.Text;
            return rec;
        }
     
        private void DisplayPARTY(PARTY rec)
        {
            InMemoryId = rec.ID;
			txtName.Text = rec.NAME;
			txtContactNo.Text = rec.CONTACTNO;
			ckbIsCustomer.Checked = rec.ISCUSTOMER== true ? true : false;
			ckbIsSupplier.Checked = rec.ISSUPPLIER == true ? true : false;
			ckbIsSubContractor.Checked = rec.ISSUBCONTRACTOR== true ? true : false;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
			txtTRNNumber.Text = rec.TRN_NUMBER;
            txtOraCustId.Text = rec.ORACUSTID;
            if(InMemoryId != null)
                gcAddressInfo.DataSource = ADDRESS_BLL.MyBLL.DAL.SelectByFK_PartyId(InMemoryId);
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.PARTY_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            PARTY rec = e.SelectedObject as PARTY;
            DisplayPARTY(rec);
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
                ckbIsActive.Checked = true;

            }
            else
            {
                PARTY rec = GetCurrentPARTY();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                PARTY_BLL.MyBLL.Save(rec);
                DisplayPARTY(rec);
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
                 PARTY rec = GetCurrentPARTY();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    PARTY_BLL.MyBLL.Save(rec);					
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
                PARTY rec = GetCurrentPARTY();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    PARTY_BLL.MyBLL.Save(rec);                   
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
                    DisplayPARTY(PARTY_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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

        private void btniAddAddress_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(InMemoryId != null && !string.IsNullOrEmpty(txtName.Text))
            {
                ADDRESS_UI frm = new ADDRESS_UI(InMemoryId);
                frm.ShowDialog();
                DisplayPARTY(PARTY_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
            }
        }
      
    } 
}





