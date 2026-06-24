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
using AJM.Utils;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class ATTACHMENT_UI : XtraForm
    {
        int? InMemoryId = null;

        string SourceType = "";
        string SourceCode = "";
        int? SourceRev = 0;

        bool IsRevision = false;
        ATTACHMENT unRevisedAttachment = null;

        public ATTACHMENT_UI(ATTACHMENT existingAtchmnt , int SrcRev)
        {
            InitializeComponent();
            InitControls();
            this.SetControlsReadOnly(true);
            SourceType = existingAtchmnt.SOURCETYPE;
            SourceCode = existingAtchmnt.SOURCECODE;
            SourceRev = SrcRev;
            IsRevision = true;
            unRevisedAttachment = existingAtchmnt;
            btnAdd_Click(null, null);
        }   
        public ATTACHMENT_UI(SourceTypes srcType , string srcCode , int? srcRev)
        { 
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);

            SourceType = srcType.ToString();
            SourceCode = srcCode;
            SourceRev = srcRev;
            btnAdd_Click(null, null);
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtDocumentType, DOCUMENTTYPE_BLL.MyBLL.DAL.Select_All() , "TYPENAME", "ID");

			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        }
        private void ClearControls()
        {
            InMemoryId = null;

			txtCaption.Text = "";
			txtDescription.Text = "";
			txtOrigionalFileName.Text = "";
			txtSourceRev.Text = "";
			txtSourceType.Text = "";
			txtSourceCode.Text = "";
			txtDocVersion.Text = "";
			txtAttribute1.Text = "";
			txtAttribute2.Text = "";		
			txtCreatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			txtDestinPathRelative.Text = "";
			txtDocStatus.Text = "";
            ldtDocumentType.EditValue = null;
			txtGeneratedFileName.Text = "";
			ckbIsActive.Checked = false;
			txtUpdatedBy.Text = "";
			dtpUpdatedDate.EditValue = DateTime.Now;
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtCaption.Properties.ReadOnly = state;
			txtDescription.Properties.ReadOnly = state;
            txtAttribute1.Properties.ReadOnly = state;
            txtAttribute2.Properties.ReadOnly = state;            
            ldtDocumentType.Properties.ReadOnly = state;

			txtOrigionalFileName.Properties.ReadOnly = true;
            txtOrigionalFileName.ReadOnly = true;
			txtSourceRev.Properties.ReadOnly = true;
			txtSourceType.Properties.ReadOnly = true;
			txtSourceCode.Properties.ReadOnly = true;
			txtDocVersion.Properties.ReadOnly = true;			
			txtCreatedBy.Properties.ReadOnly = true;
			dtpCreatedDate.Properties.ReadOnly = true;
			txtDestinPathRelative.Properties.ReadOnly = true;
			txtDocStatus.Properties.ReadOnly = true;
         			
			txtGeneratedFileName.Properties.ReadOnly = true;
			ckbIsActive.Properties.ReadOnly = true;
			txtUpdatedBy.Properties.ReadOnly = true;
			dtpUpdatedDate.Properties.ReadOnly = true;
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
        private ATTACHMENT GetCurrentAttachment()
        {
            ATTACHMENT rec = new ATTACHMENT();
            rec.ID = InMemoryId;
			rec.CAPTION = txtCaption.Text;
			rec.DESCRIPTION = txtDescription.Text;
			rec.ORIGIONALFILENAME = txtOrigionalFileName.Text;
			if (!(string.IsNullOrEmpty(txtSourceRev.Text)))
				rec.SOURCEREV = int.Parse(txtSourceRev.Text);
			rec.SOURCETYPE = txtSourceType.Text;
			rec.SOURCECODE = txtSourceCode.Text;
			if (!(string.IsNullOrEmpty(txtDocVersion.Text)))
				rec.DOCVERSION = int.Parse(txtDocVersion.Text);
			rec.ATTRIBUTE1 = txtAttribute1.Text;
			rec.ATTRIBUTE2 = txtAttribute2.Text;			
			
			rec.DESTINPATHRELATIVE = txtDestinPathRelative.Text;
			rec.DOCSTATUS = txtDocStatus.Text;

            if (ldtDocumentType.EditValue != null)
                rec.DOCTYPEID = int.Parse(ldtDocumentType.EditValue.ToString());
            else
                rec.DOCTYPEID = null;
			rec.GENERATEDFILENAME = txtGeneratedFileName.Text;
			rec.ISACTIVE = ckbIsActive.Checked;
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
            //rec.ORIGIONALFILENAME = txtOrigionalFileName.Text;
            return rec;
        }
     
        private void DisplayAttachment(ATTACHMENT rec)
        {
            InMemoryId = rec.ID;
			txtCaption.Text = rec.CAPTION;
			txtDescription.Text = rec.DESCRIPTION;
			txtOrigionalFileName.Text = rec.ORIGIONALFILENAME;
			if(rec.SOURCEREV != null)
				txtSourceRev.Text = rec.SOURCEREV.ToString();
			txtSourceType.Text = rec.SOURCETYPE;
			txtSourceCode.Text = rec.SOURCECODE;
            if (rec.DOCVERSION != null)
                txtDocVersion.Text = rec.DOCVERSION.ToString();
			txtAttribute1.Text = rec.ATTRIBUTE1;
			txtAttribute2.Text = rec.ATTRIBUTE2;			
			txtCreatedBy.Text = rec.CREATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			txtDestinPathRelative.Text = rec.DESTINPATHRELATIVE;
			txtDocStatus.Text = rec.DOCSTATUS;
            if (rec.DOCTYPEID != null)
                ldtDocumentType.EditValue = rec.DOCTYPEID;
            else
                ldtDocumentType.EditValue = null;
			txtGeneratedFileName.Text = rec.GENERATEDFILENAME;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;          
            
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = ATTACHMENT_BLL.MyBLL.DAL.Select_All();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            ATTACHMENT rec = e.SelectedObject as ATTACHMENT;
            DisplayAttachment(rec);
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
                if(IsRevision)
                {
                    ATTACHMENT revised = GetRevisedAttachment(unRevisedAttachment,SourceRev);
                    DisplayAttachment(revised);
                    SetControlsReadOnly(true);
                    txtOrigionalFileName.Properties.ReadOnly = false;
                    txtOrigionalFileName.Enabled = true;
                }
                else
                {
                    ATTACHMENT newAtch = GetNewAttachment();
                    DisplayAttachment(newAtch);
                }
            }
            else
            {
                ATTACHMENT rec = GetCurrentAttachment();
                if (rec.DOCTYPEID == null || string.IsNullOrEmpty(rec.ORIGIONALFILENAME))
                {
                    CommonTasks.ShowPopup("Invalid Inputs, Please try again");
                    return;
                }
                else
                {
                    try
                    {
                        WAITPOPUP.Show("Please Wait!");

                        if (IsRevision)
                            ATTACHMENT_BLL.MyBLL.SaveAttachmentRevision(rec, unRevisedAttachment);
                        else
                            ATTACHMENT_BLL.MyBLL.SaveAttachment(rec);

                        DisplayAttachment(rec);
                        this.SetControlsReadOnly(true);
                        this.SetButtonsActiviation(btnAdd.Name, false);
                        this.btnAdd.Caption = "Add New";
                        WAITPOPUP.Hide();
                        lcgGeneratedInfo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }
                    catch (Exception ee)
                    {
                        WAITPOPUP.Hide();
                        CommonTasks.ShowPopup(ee.Message);
                    }
                }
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
                 ATTACHMENT rec = GetCurrentAttachment();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    ATTACHMENT_BLL.MyBLL.Save(rec);					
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
                ATTACHMENT rec = GetCurrentAttachment();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    ATTACHMENT_BLL.MyBLL.Save(rec);                   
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
					DisplayAttachment(ATTACHMENT_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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

        private void btnChooseFile_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            DialogResult dr = xtraOpenFileDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                txtOrigionalFileName.Text = xtraOpenFileDialog1.FileName;
             //   DMS.SaveToDMS(xtraOpenFileDialog1.FileName, "");
            }
        }
        private ATTACHMENT GetRevisedAttachment(ATTACHMENT existingAtchmnt, int? sourceRev)
        {
            ATTACHMENT revisedAtch = new ATTACHMENT();
            revisedAtch.DOCVERSION = existingAtchmnt.DOCVERSION + 1;
            revisedAtch.SOURCETYPE = existingAtchmnt.SOURCETYPE;
            revisedAtch.SOURCECODE = existingAtchmnt.SOURCECODE;
            revisedAtch.SOURCEREV = sourceRev;
            revisedAtch.CAPTION = existingAtchmnt.CAPTION;
            revisedAtch.DOCTYPEID = existingAtchmnt.DOCTYPEID;
            revisedAtch.ATTRIBUTE1 = existingAtchmnt.ATTRIBUTE1;
            revisedAtch.ATTRIBUTE2 = existingAtchmnt.ATTRIBUTE2;
            revisedAtch.DESCRIPTION = existingAtchmnt.DESCRIPTION;
            revisedAtch.DOCSTATUS = DOC_Statuses.Added.ToString();
            revisedAtch.ISACTIVE = true;
            revisedAtch.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            revisedAtch.UPDATEDBY = null;
            revisedAtch.CREATEDDATE = DateTime.Now;
            revisedAtch.UPDATEDDATE = null;
            revisedAtch.CurrentState = RECORDSTATE.Record_Added;
            return revisedAtch;
        }
        private ATTACHMENT GetNewAttachment()
        {
            ATTACHMENT atch = new ATTACHMENT();
            atch.SOURCETYPE = SourceType;
            atch.SOURCECODE = SourceCode;
            atch.SOURCEREV = SourceRev;
            atch.DOCSTATUS = DOC_Statuses.Added.ToString();
            atch.DOCVERSION = 0;

            atch.ISACTIVE = true;
            atch.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
            atch.UPDATEDBY = null;
            atch.CREATEDDATE = DateTime.Now;
            atch.UPDATEDDATE = null;
            atch.CurrentState = RECORDSTATE.Record_Added;
            return atch;
        }
   
    }
}





