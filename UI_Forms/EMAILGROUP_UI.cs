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
using Securities.BLL;
using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Views.Grid;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class EMAILGROUP_UI : XtraForm
    {
        private int? InMemoryId = null;

        public EMAILGROUP_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {			
			txtEmailGroupName.Text = "";
			txtEmailTemplate.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
            gcParticipants.DataSource = null;
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtEmailGroupName.Properties.ReadOnly = state;
			txtEmailTemplate.Properties.ReadOnly = state;
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;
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
        private EMAILGROUP GetCurrentEmailgroup()
        {
            EMAILGROUP rec = new EMAILGROUP();
            rec.ID = InMemoryId;
            rec.EMAILGROUPNAME = txtEmailGroupName.Text;
            rec.EMAILTEMPLATE = txtEmailTemplate.Text;
            rec.GROUPNOTES = txtEmailGroupNotes.Text;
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
            rec.ISACTIVE = ckbIsActive.Checked;
            return rec;
        }
     
        private void DisplayEmailgroup(EMAILGROUP rec)
        {
            InMemoryId = rec.ID;
			txtEmailGroupName.Text = rec.EMAILGROUPNAME;
			txtEmailTemplate.Text = rec.EMAILTEMPLATE;
            txtEmailGroupNotes.Text = rec.GROUPNOTES;
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;

            if (InMemoryId != null)
            {
                gcParticipants.DataSource = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(InMemoryId);
            }
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = DataAccessLogic.EMAILGROUP_DAL.Singleton_Instance.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            EMAILGROUP rec = e.SelectedObject as EMAILGROUP;
            DisplayEmailgroup(rec);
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
                txtCreatedBy.Text = AppSession.CurrentUser.NAME;
                dtpCreatedDate.EditValue = DateTime.Now;
            }
            else
            {
                EMAILGROUP rec = GetCurrentEmailgroup();
				rec.CurrentState = RECORDSTATE.Record_Added;		
                EMAILGROUP_BLL.MyBLL.Save(rec);
                DisplayEmailgroup(rec);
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
                 EMAILGROUP rec = GetCurrentEmailgroup();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    EMAILGROUP_BLL.MyBLL.Save(rec);					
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
                EMAILGROUP rec = GetCurrentEmailgroup();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    EMAILGROUP_BLL.MyBLL.Save(rec);                   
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
                    DisplayEmailgroup(EMAILGROUP_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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

        private void btniAddParticipant_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
             if(InMemoryId == null)
             {
                 CommonTasks.ShowPopup("Please Save EmailGroup First !");
             }
             else
             {
                 EMAILGROUPPARTICIPANT_UI frm = new EMAILGROUPPARTICIPANT_UI(InMemoryId);
                 frm.ShowDialog();
                 gcParticipants.DataSource = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(InMemoryId);

             }

        }

        private void gvParticipants_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvParticipants.FocusedRowHandle = e.HitInfo.RowHandle;
                var mitmUnAssignRole = new DXMenuItem("Remove Member", OnRemoveMemberClicked, AJM.Properties.Resources.Cancel_16);
                e.Menu.Items.Add(mitmUnAssignRole);

            }
        }
        private void OnRemoveMemberClicked(object sender, EventArgs e)
        {
            var member = gvParticipants.GetFocusedRow() as EMAILGROUPPARTICIPANT;
            if (member != null)
            {
                member.CurrentState = RECORDSTATE.Record_Deleted;
                EMAILGROUPPARTICIPANT_BLL.MyBLL.Save(member);
                RefreshParticipantsGrid();
            }
        }
        private void RefreshParticipantsGrid()
        {
            if (InMemoryId != null)
                gcParticipants.DataSource = EMAILGROUPPARTICIPANT_BLL.MyBLL.DAL.SelectByFK_EmailGroupId(InMemoryId);
            else
                CommonTasks.ShowPopup("Please Select a Valid EmailGroup before Proceeding. !");
        }
      
    }
}





