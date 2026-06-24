/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/
using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using GenericUtils.SearchControls;
using AJM.Properties;
using Securities.Entities;
using Securities.UtilityClasses;
using Securities.BusinessLogicLayer;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;
//////////////////////////////////////////////////////////////////////////
namespace Securities.UI_Forms
{
    public partial class APPUSER_UI : XtraForm
    {            
        
        public APPUSER_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			CommonTasks.GetLookupEdit(ldtUserid,USER_BLL.MyBLL.DAL.Select_All(),"USER_NAME","ID");
			dtpAssigneddate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpAssigneddate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
			txtId.Text = "";
			txtAppid.Text = "";
			ldtUserid.EditValue = null;
			dtpAssigneddate.EditValue = DateTime.Now;
			ckbIsactive.Checked = false;
			txtRemarks.Text = "";
        }
        private void SetControlsReadOnly(bool state)
        {
			txtId.Properties.ReadOnly = state;
			txtAppid.Properties.ReadOnly = state;
			ldtUserid.Properties.ReadOnly = state;
			dtpAssigneddate.Properties.ReadOnly = state;
			ckbIsactive.Properties.ReadOnly = state;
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
        private APPUSER GetCurrentAppuser()
        {
            APPUSER rec = new APPUSER();
			if (!(string.IsNullOrEmpty(txtId.Text)))
				rec.ID = int.Parse(txtId.Text);
			if (!(string.IsNullOrEmpty(txtAppid.Text)))
				rec.APPID = int.Parse(txtAppid.Text);
			if(ldtUserid.EditValue != null)
				rec.USERID = int.Parse(ldtUserid.EditValue.ToString());
				else
				rec.USERID = null;
			if(dtpAssigneddate.EditValue != null)
				rec.ASSIGNEDDATE = dtpAssigneddate.DateTime;
				else
				rec.ASSIGNEDDATE = null;
			rec.ISACTIVE = ckbIsactive.Checked;
			rec.REMARKS = txtRemarks.Text;
            return rec;
        }
     
        private void DisplayAppuser(APPUSER rec)
        {
			if(rec.ID != null)
				txtId.Text = rec.ID.ToString();
			if(rec.APPID != null)
				txtAppid.Text = rec.APPID.ToString();
			if(rec.USERID != null)
				ldtUserid.EditValue = rec.USERID;
				else
				ldtUserid.EditValue = null;
			dtpAssigneddate.EditValue = rec.ASSIGNEDDATE;
			ckbIsactive.Checked = rec.ISACTIVE==true?true:false;
			txtRemarks.Text = rec.REMARKS;
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.APPUSER_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            APPUSER rec = e.SelectedObject as APPUSER;
            DisplayAppuser(rec);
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
            }
            else
            {
                APPUSER rec = GetCurrentAppuser();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                APPUSER_BLL.MyBLL.Save(rec);
                DisplayAppuser(rec);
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
                 APPUSER rec = GetCurrentAppuser();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    APPUSER_BLL.MyBLL.Save(rec);					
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
                APPUSER rec = GetCurrentAppuser();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    APPUSER_BLL.MyBLL.Save(rec);                   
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
					DisplayAppuser(APPUSER_BLL.MyBLL.DAL.SelectBy_PK(int.Parse(txtId.Text)));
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





