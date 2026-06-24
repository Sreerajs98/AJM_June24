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
    public partial class EMAILGROUPPARTICIPANT_UI : XtraForm
    {
        int? InMemoryId = null;
        
        public EMAILGROUPPARTICIPANT_UI(int? EmailGroupId)
        {
            InMemoryId = EmailGroupId;
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
            btnAdd_Click(null, null);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			CommonTasks.GetLookupEdit(ldtEmailGroupId,EMAILGROUP_BLL.MyBLL.DAL.Select_All(),"EMAILGROUPNAME","ID");
        }
        private void ClearControls()
        {
			
			ldtEmailGroupId.EditValue = null;
			txtEmailAddress.Text = "";
            cmbDeliveryType.Text = "";
			txtDisplayName.Text = "";
			ckbIsActive.Checked = false;
        }
        private void SetControlsReadOnly(bool state)
        {			
			ldtEmailGroupId.Properties.ReadOnly = true;
			txtEmailAddress.Properties.ReadOnly = state;
			cmbDeliveryType.Properties.ReadOnly = state;
			txtDisplayName.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;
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
        private EMAILGROUPPARTICIPANT GetCurrentEmailgroupparticipant()
        {
            EMAILGROUPPARTICIPANT rec = new EMAILGROUPPARTICIPANT();
            rec.ID = InMemoryId;
			if(ldtEmailGroupId.EditValue != null)
				rec.EMAILGROUPID = int.Parse(ldtEmailGroupId.EditValue.ToString());
				else
				rec.EMAILGROUPID = null;
			rec.EMAILADDRESS = txtEmailAddress.Text;
            rec.DELIVERYTYPE = cmbDeliveryType.Text;
			rec.DISPLAYNAME = txtDisplayName.Text;
			rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayEmailgroupparticipant(EMAILGROUPPARTICIPANT rec)
        {
            InMemoryId = rec.ID;
			if(rec.EMAILGROUPID != null)
				ldtEmailGroupId.EditValue = rec.EMAILGROUPID;
				else
				ldtEmailGroupId.EditValue = null;
			txtEmailAddress.Text = rec.EMAILADDRESS;
            cmbDeliveryType.Text = rec.DELIVERYTYPE;
			txtDisplayName.Text = rec.DISPLAYNAME;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.EMAILGROUPPARTICIPANT_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            EMAILGROUPPARTICIPANT rec = e.SelectedObject as EMAILGROUPPARTICIPANT;
            DisplayEmailgroupparticipant(rec);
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
                ldtEmailGroupId.EditValue = InMemoryId;
                ckbIsActive.Checked = true;
                cmbDeliveryType.Text = "TO";
                
            }
            else
            {
                EMAILGROUPPARTICIPANT rec = GetCurrentEmailgroupparticipant();
				rec.CurrentState = RECORDSTATE.Record_Added;	
	            if(ldtEmailGroupId.EditValue == null)
                {
                    CommonTasks.ShowPopup("No Valid EmailGroup is found, Aborting");
                    return;
                }
                EMAILGROUPPARTICIPANT_BLL.MyBLL.Save(rec);
                DisplayEmailgroupparticipant(rec);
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
                 EMAILGROUPPARTICIPANT rec = GetCurrentEmailgroupparticipant();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    EMAILGROUPPARTICIPANT_BLL.MyBLL.Save(rec);					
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
                EMAILGROUPPARTICIPANT rec = GetCurrentEmailgroupparticipant();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    EMAILGROUPPARTICIPANT_BLL.MyBLL.Save(rec);                   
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
				if(InMemoryId != null)
					DisplayEmailgroupparticipant(EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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





