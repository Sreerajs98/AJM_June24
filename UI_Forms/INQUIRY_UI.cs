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
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Menu;
using AJM.Entities.Queries;
using AJM.UI_Forms.CustomForms;
using GenericUtils.CustomEventsAndDeligates;
using GenericUtils;

namespace AJM.UI_Forms
{
    public partial class INQUIRY_UI : XtraForm
    {
        int? InMemoryId = null;
        int? InMemHOQNo = null;
        int? InMemYear = null;

        int? InMemBatchId = null;
        bool InMemIsUnpostedDraft = false;
        string InMemPostingError = "";

        public INQUIRY_UI()
        {
            InitializeComponent();            
            InitControls();
            this.SetControlsReadOnly(true);           
        }
        
        #region "UserInterface Interactions"
        
        private void InitControls()
        {
            CommonTasks.GetLookupEdit(ldtSalesManager, EMPLOOKUP_BLL.MyBLL.GetSalesManagers(), "EMPNAME", "ID");
            CommonTasks.GetLookupEdit(ldtSalesEngNew, EMPLOOKUP_BLL.MyBLL.GetSalesEngineers(), "EMPNAME", "ID");
            CommonTasks.GetLookupEdit(ldtEstEng, EMPLOOKUP_BLL.MyBLL.GetEstEngineers(), "EMPNAME", "ID");

            CommonTasks.GetLookupEdit(ldtSalesOffice, OFFICELOOKUP_BLL.MyBLL.GetSalesOffices(), "OFFICENAME", "ID");
            CommonTasks.GetLookupEdit(ldtRegionalOffice, OFFICELOOKUP_BLL.MyBLL.GetRegionalOffices(), "OFFICENAME", "ID");

            cmbProgressStatus.Properties.Items.AddRange(Enum.GetValues(typeof(AJM.Utils.EstProcessStatus)));

            gclmnDocType.ColumnEdit = CommonTasks.GetRepItemLookup(DOCUMENTTYPE_BLL.MyBLL.DAL.Select_All(), "TYPENAME", "ID");

			dtpFinalEstDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpFinalEstDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpCreatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpCreatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpUpdatedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpUpdatedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			dtpQuoteRecievedDate.Properties.DisplayFormat.FormatString = Resources.DateFormat;
			dtpQuoteRecievedDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;

           
        }
        private void ClearControls()
        {
            InMemoryId = null;
            InMemHOQNo = null;
			txtAreaPrefix.Text = "";			
			txtHOQCode.Text = "";
            txtManualHOQCode.Text = "";
            txtQuoteRevision.Text = "";
            txtConvertedToJob.Text = "";
            ldtSalesManager.EditValue = null;
            ldtSalesEngNew.EditValue = null;
            ldtEstEng.EditValue = null;
			ldtSalesOffice.EditValue = null;
            ldtRegionalOffice.EditValue = null;			
			txtEstimationNotes.Text = "";
			dtpFinalEstDate.EditValue = DateTime.Now;  //quotation release date
			txtInquiryStatus.Text = "";
			txtCreatedBy.Text = "";
			txtUpdatedBy.Text = "";
			dtpCreatedDate.EditValue = DateTime.Now;
			dtpUpdatedDate.EditValue = DateTime.Now;
			ckbIsActive.Checked = false;
			dtpQuoteRecievedDate.EditValue = DateTime.Now;
            gcAttachments.DataSource = null;

            dtpScheduledDate.EditValue = null;
            txtNoOfBldgs.Text = "";
            cmbProgressStatus.Text = "";
            cmbInquiryType.Text = InquiryTypes.UNKNOWN.ToString();

            InMemBatchId = null;
            InMemIsUnpostedDraft = false;
            InMemPostingError = "";
        }
        private void SetControlsReadOnly(bool state)
        {			
			txtAreaPrefix.Properties.ReadOnly = state;			
			txtHOQCode.Properties.ReadOnly = true;
            txtManualHOQCode.Properties.ReadOnly = state;
            txtQuoteRevision.Properties.ReadOnly = true;
            txtConvertedToJob.Properties.ReadOnly = true;
            txtInquiryStatus.Properties.ReadOnly = true;
			ldtSalesManager.Properties.ReadOnly = state;
            ldtSalesEngNew.Properties.ReadOnly = state;
            ldtEstEng.Properties.ReadOnly = state;
            ldtSalesOffice.Properties.ReadOnly = state;
            ldtRegionalOffice.Properties.ReadOnly = state;

            ldtSalesManager.Properties.Buttons[1].Enabled = !state;
            ldtSalesEngNew.Properties.Buttons[1].Enabled = !state;
            ldtEstEng.Properties.Buttons[1].Enabled = !state;
            ldtSalesOffice.Properties.Buttons[1].Enabled = !state;
            ldtRegionalOffice.Properties.Buttons[1].Enabled = !state;
           
			txtEstimationNotes.Properties.ReadOnly = state;
			dtpFinalEstDate.Properties.ReadOnly = state;			
			txtCreatedBy.Properties.ReadOnly = state;
			txtUpdatedBy.Properties.ReadOnly = state;
			dtpCreatedDate.Properties.ReadOnly = state;
			dtpUpdatedDate.Properties.ReadOnly = state;
			ckbIsActive.Properties.ReadOnly = state;
			dtpQuoteRecievedDate.Properties.ReadOnly = state;

            dtpScheduledDate.Properties.ReadOnly = state;
            txtNoOfBldgs.Properties.ReadOnly = state;
            cmbProgressStatus.Properties.ReadOnly = state;
            cmbInquiryType.Properties.ReadOnly = state;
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
        private INQUIRY GetCurrentInquiry()
        {
            INQUIRY rec = new INQUIRY();
            rec.ID = InMemoryId;
            rec.HOQ_NUMBER = InMemHOQNo;
            if (tabHoqGen.SelectedTabPage.Text == "Manual HOQ Code")
            {
                rec.AREAPREFIX = txtManualHOQCode.Text.Substring(0, 2).ToUpper();
                rec.QUOTEYEAR = int.Parse(txtManualHOQCode.Text.Substring(3, 2));
                rec.HOQ_NUMBER = int.Parse(txtManualHOQCode.Text.Substring(6));
                rec.HOQCODE = txtManualHOQCode.Text;
                rec.MANUALHOQCODE = txtManualHOQCode.Text;
                rec.CONVERTEDTOJOBCODE = txtConvertedToJob.Text;
            }
            else
                if (tabHoqGen.SelectedTabPage.Text == "AutoGenerated HOQ Code")
                {
                    rec.AREAPREFIX = txtAreaPrefix.Text.ToUpper();
                    rec.QUOTEYEAR = InMemYear;
                    rec.HOQ_NUMBER = int.Parse(txtHOQCode.Text.Substring(6));
                    rec.HOQCODE = txtHOQCode.Text;
                    rec.MANUALHOQCODE = "";
                }
            if (!string.IsNullOrEmpty(txtQuoteRevision.Text))
                rec.QUOTEREVISION = int.Parse(txtQuoteRevision.Text);
            else
                rec.QUOTEREVISION = 0;

            if (ldtSalesManager.EditValue != null)
                rec.SALESMANAGERID = int.Parse(ldtSalesManager.EditValue.ToString());
            else
                rec.SALESMANAGERID = null;

            if (ldtSalesEngNew.EditValue != null)
                rec.SALEENGINEERID = int.Parse(ldtSalesEngNew.EditValue.ToString());
            else
                rec.SALEENGINEERID = null;

            if (ldtEstEng.EditValue != null)
                rec.ESTENGINEERID = int.Parse(ldtEstEng.EditValue.ToString());
            else
                rec.ESTENGINEERID = null;

            if (ldtSalesOffice.EditValue != null)
                rec.SALESOFFICEID = int.Parse(ldtSalesOffice.EditValue.ToString());
            else
                rec.SALESOFFICEID = null;

            if (ldtRegionalOffice.EditValue != null)
                rec.REGIONALOFFICEID = int.Parse(ldtRegionalOffice.EditValue.ToString());
            else
                rec.REGIONALOFFICEID = null;

            rec.ESTIMATIONNOTES = txtEstimationNotes.Text;
            if (dtpFinalEstDate.EditValue != null)
                rec.QUOTERELEASEDDATE = dtpFinalEstDate.DateTime;
            else
                rec.QUOTERELEASEDDATE = null;
            rec.INQUIRYSTATUS = txtInquiryStatus.Text;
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

            if (dtpQuoteRecievedDate.EditValue != null)
                rec.QUOTERECEIVEDDATE = dtpQuoteRecievedDate.DateTime;
            else
                rec.QUOTERECEIVEDDATE = null;
            rec.ISACTIVE = ckbIsActive.Checked;


            rec.NUMBEROFBUILDINGS = txtNoOfBldgs.Text;
            if (dtpScheduledDate.EditValue != null)
                rec.QUOTESCHEDULEDDATE = dtpScheduledDate.DateTime;
            else
                rec.QUOTESCHEDULEDDATE = null;
           
            rec.PROGRESSSTATUS = cmbProgressStatus.Text;
            rec.INQUIRYTYPE = cmbInquiryType.Text;

            rec.BATCHID = InMemBatchId;
            rec.ISUNPOSTEDDRAFT = InMemIsUnpostedDraft;
            rec.POSTINGERROR = InMemPostingError;

            return rec;
        }
     
        private void DisplayInquiry(INQUIRY rec)
        {
            InMemoryId = rec.ID;
            InMemHOQNo = rec.HOQ_NUMBER;
            InMemYear = rec.QUOTEYEAR;
            txtAreaPrefix.Text = rec.AREAPREFIX;
            txtHOQCode.Text = rec.HOQCODE;
            txtManualHOQCode.Text = rec.MANUALHOQCODE;
            txtConvertedToJob.Text = rec.CONVERTEDTOJOBCODE;
            if (!string.IsNullOrEmpty(rec.MANUALHOQCODE))
            {
                tabHoqGen.SelectedTabPage = lcgManualHOQCode; //"AutoGenerated HOQ Code";
            }
            else
                tabHoqGen.SelectedTabPage = lcgAutoGeneratedHOQCode; //.SelectedTabPageName = "Manual HOQ Code";

            txtQuoteRevision.Text = rec.QUOTEREVISION.ToString();
            if (rec.SALESMANAGERID != null)
                ldtSalesManager.EditValue = rec.SALESMANAGERID;
            else
                ldtSalesManager.EditValue = null;

            if (rec.SALEENGINEERID != null)
                ldtSalesEngNew.EditValue = rec.SALEENGINEERID;
            else
                ldtSalesEngNew.EditValue = null;

            if (rec.ESTENGINEERID != null)
                ldtEstEng.EditValue = rec.ESTENGINEERID;
            else
                ldtEstEng.EditValue = null;

            if (rec.REGIONALOFFICEID != null)
                ldtRegionalOffice.EditValue = rec.REGIONALOFFICEID;
            else
                ldtRegionalOffice.EditValue = null;

            if (rec.SALESOFFICEID != null)
                ldtSalesOffice.EditValue = rec.SALESOFFICEID;
            else
                ldtSalesOffice.EditValue = null;
		
			txtEstimationNotes.Text = rec.ESTIMATIONNOTES;
			dtpFinalEstDate.EditValue = rec.QUOTERELEASEDDATE;
			txtInquiryStatus.Text = rec.INQUIRYSTATUS;
			txtCreatedBy.Text = rec.CREATEDBY;
			txtUpdatedBy.Text = rec.UPDATEDBY;
			dtpCreatedDate.EditValue = rec.CREATEDDATE;
			dtpUpdatedDate.EditValue = rec.UPDATEDDATE;
			ckbIsActive.Checked = rec.ISACTIVE==true?true:false;
			dtpQuoteRecievedDate.EditValue = rec.QUOTERECEIVEDDATE;

            txtNoOfBldgs.Text = rec.NUMBEROFBUILDINGS;
            dtpScheduledDate.EditValue = rec.QUOTESCHEDULEDDATE;
            cmbProgressStatus.Text = rec.PROGRESSSTATUS;
            cmbInquiryType.Text = rec.INQUIRYTYPE;

            InMemBatchId = rec.BATCHID;
            InMemIsUnpostedDraft = (rec.ISUNPOSTEDDRAFT==true) ? true : false;
            InMemPostingError = rec.POSTINGERROR;

            ReloadAttachments();
        }
        
        #endregion
        
        #region  "Search Activities"
        
        private void btnSearch_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SEARCHFORM_UI frm = new SEARCHFORM_UI();
            frm.SearchSelection +=new SearchSelectionHandler(frm_SearchSelection);
            frm.SearchSource = Query_BLL.QUOTESEARCH.GetQUOTESEARCH();
            frm.Visible = true;
        }

        public void frm_SearchSelection(object sender, SearchSelectionEventArg e)
        {
            QUOTESEARCH rec = e.SelectedObject as QUOTESEARCH;
            DisplayInquiry(INQUIRY_BLL.MyBLL.DAL.SelectBy_PK(rec.ID));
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
                                
                INQUIRY enq = new INQUIRY();
                enq.INQUIRYSTATUS = Quote_Statuses.UnConfirmed.ToString();
                enq.QUOTEYEAR = int.Parse(DateTime.Now.ToString("yy"));
                enq.QUOTEREVISION = 0;
                enq.QUOTERELEASEDDATE = null;
                enq.QUOTERECEIVEDDATE = DateTime.Now;
                enq.CREATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                enq.CREATEDDATE = DateTime.Now;
                enq.UPDATEDBY = null;              
                enq.UPDATEDDATE = null;
                enq.ISACTIVE = true;
                enq.INQUIRYTYPE = InquiryTypes.UNKNOWN.ToString();
                enq.PROGRESSSTATUS = EstProcessStatus.Quote_Entered.ToString();
                enq.POSTINGERROR = "";
                enq.ISUNPOSTEDDRAFT = false;                
                DisplayInquiry(enq);
            }
            else
            {
                if (!string.IsNullOrEmpty(txtAreaPrefix.Text) || !string.IsNullOrEmpty(txtManualHOQCode.Text))
                {
                    try
                    {
                        INQUIRY rec = GetCurrentInquiry();
                        rec.CurrentState = RECORDSTATE.Record_Added;

                        if (AreInputsValid(rec))
                        {   
                            INQUIRY_BLL.MyBLL.Save(rec);
                            rec = INQUIRY_BLL.MyBLL.DAL.SelectBy_PK(rec.ID);
                            DisplayInquiry(rec);
                            this.SetControlsReadOnly(true);
                            this.SetButtonsActiviation(btnAdd.Name, false);
                            this.btnAdd.Caption = "Add New";
                        }
                    }
                    catch(Exception ee)
                    {
                        CommonTasks.ShowPopup(ee.Message);
                        return;
                    }
                }
                else
                {
                    txtAreaPrefix.ErrorText = "Area Prefix is Mandatory";
                }
            }
        }

        private bool AreInputsValid(INQUIRY rec)
        {
            bool isValid = true;
            if (rec.MANUALHOQCODE.Contains("_"))
            {
                CommonTasks.ShowPopup("Please select a valid MANUALHOQCODE!");
                isValid = false;
            }
            else
                if (rec.AREAPREFIX.Contains("_") || string.IsNullOrEmpty(rec.AREAPREFIX))
                {
                    CommonTasks.ShowPopup("Please select a valid Area Prefix!");
                    isValid = false;
                }
            return isValid;
        }
        private void btnUpdate_Click(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(txtInquiryStatus.Text == Quote_Statuses.Confirmed.ToString())
            {
                CommonTasks.ShowPopup("Confirmed Inquiry cannot be Changed!");
                return;
            }
            else
                if(string.IsNullOrEmpty(txtHOQCode.Text))
                {
                    CommonTasks.ShowPopup("Please select a valid record to Update");
                    return;
                }

            if (btnUpdate.Caption == "Update")
            {
                this.btnUpdate.Caption = "Apply Changes";
                this.SetControlsReadOnly(false);
                this.SetButtonsActiviation(btnUpdate.Name, true);
                txtAreaPrefix.Properties.ReadOnly = true;
                txtHOQCode.Properties.ReadOnly = true;                
                txtManualHOQCode.Properties.ReadOnly = true;

            }
            else
            {
                 INQUIRY rec = GetCurrentInquiry();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Updated;
                    rec.UPDATEDBY = Securities.BLL.AppSession.CurrentUser.NAME;
                    rec.UPDATEDDATE = DateTime.Now;
                    INQUIRY_BLL.MyBLL.Save(rec);					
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
                INQUIRY rec = GetCurrentInquiry();
                if (rec.ID != null)
                {
					rec.CurrentState = RECORDSTATE.Record_Deleted;
                    INQUIRY_BLL.MyBLL.Save(rec);                   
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
					DisplayInquiry(INQUIRY_BLL.MyBLL.DAL.SelectBy_PK(InMemoryId));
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

        private void txtAreaPrefix_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtAreaPrefix.Text))
            {
                txtAreaPrefix.Text = txtAreaPrefix.Text.ToUpper();
                if (txtAreaPrefix.Text.Contains("_"))
                {
                    txtAreaPrefix.ErrorText = "Please Enter 2 characters for Area Prefix";
                    txtHOQCode.Text = "";
                }
                else
                {
                    txtHOQCode.Text = INQUIRY_BLL.MyBLL.DAL.GetNextHOQCode(txtAreaPrefix.Text);
                    txtAreaPrefix.ErrorText = null;
                }
            }
            else
                txtHOQCode.Text = "";
        }

        private void btniAttachNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtHOQCode.Text))
            {
                ATTACHMENT_UI frm = new ATTACHMENT_UI(Utils.SourceTypes.Quote, txtHOQCode.Text, int.Parse(txtQuoteRevision.Text));
                frm.ShowDialog();
                ReloadAttachments();
            }
        }

        private void ReloadAttachments()
        {
            gcAttachments.DataSource = null;
            gcAttachments.DataSource = ATTACHMENT_BLL.MyBLL.DAL.Select_InquiryAttachments(txtHOQCode.Text , int.Parse(txtQuoteRevision.Text));
        }

        private void btnReviseInq_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //if(txtInquiryStatus.Text ==  Quote_Statuses.UnConfirmed.ToString())
            //{                
                bool results = INQUIRY_BLL.MyBLL.ReviseInquiry(GetCurrentInquiry());
                if (results)
                {
                   // var revisedInquiry = INQUIRY_BLL.MyBLL.DAL.Get_ActiveInquiry(txtHOQCode.Text);

                    var revisedInquiry = INQUIRY_BLL.MyBLL.DAL.Get_ActiveInquiry(int.Parse(InMemHOQNo.ToString()));
                    DisplayInquiry(revisedInquiry);
                    CommonTasks.ShowPopup("Revision Successfull" , MessageBoxIcon.Information);
                }
                else
                    CommonTasks.ShowPopup("Revision Failed");
            //}
            //else
            //{
            //    CommonTasks.ShowPopup("Current Status of Quote does not allow Revisions");
            //}
        }

        
        private void gvAttachments_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();
                gvAttachments.FocusedRowHandle = e.HitInfo.RowHandle;

                var mitmReviseDoc = new DXMenuItem("Revise Document", OnReviseDocumentClicked, AJM.Properties.Resources.Update_16);
                e.Menu.Items.Add(mitmReviseDoc);
                var mitmDownload = new DXMenuItem("Download Attachment", OnDownloadDocClicked, AJM.Properties.Resources._24_Download_001);
                e.Menu.Items.Add(mitmDownload);
                var mitmDeleteAttachment = new DXMenuItem("Delete Attachment", OnDeleteDocumentClicked, AJM.Properties.Resources.Trash_16);
                e.Menu.Items.Add(mitmDeleteAttachment);
              
            }
        }

        private void OnDownloadDocClicked(object sender, EventArgs e)
        {
            var atch = gvAttachments.GetFocusedRow() as ATTACHMENT;
            if (atch != null)
            {
                try
                {
                    fbdgDownloadAtch.RootFolder = Environment.SpecialFolder.MyComputer;
                    DialogResult dr = fbdgDownloadAtch.ShowDialog();
                    if (dr == System.Windows.Forms.DialogResult.OK)
                    {
                        DMS_BLL.DownloadFromDMS(atch, fbdgDownloadAtch.SelectedPath);
                        CommonTasks.ShowPopup("Downloaded Successfully" , MessageBoxIcon.Information);
                    }
                }
                catch(Exception ee)
                {
                    CommonTasks.ShowPopup(ee.Message);
                }
            }
        }
        private void OnDeleteDocumentClicked(object sender, EventArgs e)
        {
            var atch = gvAttachments.GetFocusedRow() as ATTACHMENT;
            if (atch != null)
            {
                atch.DOCSTATUS = DOC_Statuses.Deleted.ToString();
                atch.CurrentState = RECORDSTATE.Record_Updated;
                atch.ISACTIVE = false;
                ATTACHMENT_BLL.MyBLL.Save(atch);
                ReloadAttachments();
            }
        }
        private void OnReviseDocumentClicked(object sender, EventArgs e)
        {
            var atch = gvAttachments.GetFocusedRow() as ATTACHMENT;
            if (atch != null)
            {
                ATTACHMENT_UI frm = new ATTACHMENT_UI(atch , int.Parse(txtQuoteRevision.Text));
                frm.ShowDialog();
                ReloadAttachments();
            }
        }

        private void tabHoqGen_SelectedPageChanging(object sender, DevExpress.XtraLayout.LayoutTabPageChangingEventArgs e)
        {
            if (txtAreaPrefix.Properties.ReadOnly)
            {
                if (!string.IsNullOrEmpty(txtManualHOQCode.Text))
                {
                    if (tabHoqGen.SelectedTabPage == lcgManualHOQCode)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        tabHoqGen.SelectedTabPage = lcgAutoGeneratedHOQCode;
                        //  e.Cancel = false;
                    }
                }
                else
                {
                    if (tabHoqGen.SelectedTabPage == lcgAutoGeneratedHOQCode)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        tabHoqGen.SelectedTabPage = lcgManualHOQCode;
                        // e.Cancel = false;
                    }
                }
            }
            else
            {
                if (tabHoqGen.SelectedTabPage == lcgManualHOQCode)
                {
                    if (!string.IsNullOrEmpty(txtManualHOQCode.Text))
                        e.Cancel = true;
                    else
                        e.Cancel = false;
                }
                else
                {
                    if (tabHoqGen.SelectedTabPage == lcgAutoGeneratedHOQCode)
                    {
                        if (!string.IsNullOrEmpty(txtAreaPrefix.Text))
                            e.Cancel = true;
                        else
                            e.Cancel = false;
                    }                   
                }
            }

            //if(tabHoqGen.SelectedTabPage.Text == "Manual HOQ Code")
            //{
            //    if (!string.IsNullOrEmpty(txtManualHOQCode.Text))
            //    {
            //        e.Cancel = true;
            //    }
            //}
            //else
            //if (tabHoqGen.SelectedTabPage.Text == "AutoGenerated HOQ Code")
            //{
            //    if (!string.IsNullOrEmpty(txtManualHOQCode.Text))
            //    {
            //        tabHoqGen.SelectedTabPage = lcgManualHOQCode;
            //    }
            //    if (!string.IsNullOrEmpty(txtHOQCode.Text))
            //    {
            //        e.Cancel = true;
            //    }
            //}

        }

        private void ldtSalesManager_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if(e.Button.Kind == ButtonPredefines.Plus)
            {
                var frm = new AJM.UI_Forms.EMPLOOKUP_UI(EmpTypes.SalesManager);                
                frm.ShowDialog();
                ldtSalesManager.Properties.DataSource = null;
                if (frm.createdEmp != null)
                {
                    CommonTasks.GetLookupEdit(ldtSalesManager, EMPLOOKUP_BLL.MyBLL.GetSalesManagers(), "EMPNAME", "ID");
                    ldtSalesManager.EditValue = frm.createdEmp.ID;
                }
            }
        }

        private void ldtEstEng_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Plus)
            {
                var frm = new AJM.UI_Forms.EMPLOOKUP_UI(EmpTypes.EstimationEngineer);
                frm.ShowDialog();
                ldtEstEng.Properties.DataSource = null;
                if (frm.createdEmp != null)
                {
                    CommonTasks.GetLookupEdit(ldtEstEng, EMPLOOKUP_BLL.MyBLL.GetEstEngineers(), "EMPNAME", "ID");
                    ldtEstEng.EditValue = frm.createdEmp.ID;
                }
            }
        }

        private void ldtRegionalOffice_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Plus)
            {
                var frm = new OFFICELOOKUP_UI(OfficeTypes.Regional_Office);
                frm.ShowDialog();
                ldtRegionalOffice.Properties.DataSource = null;
                if (frm.CreatedOffice != null)
                {
                    CommonTasks.GetLookupEdit(ldtRegionalOffice, OFFICELOOKUP_BLL.MyBLL.GetRegionalOffices(), "OFFICENAME", "ID");
                    ldtRegionalOffice.EditValue = frm.CreatedOffice.ID;
                }
            }
        }

        private void ldtSalesOffice_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Plus)
            {
                var frm = new OFFICELOOKUP_UI(OfficeTypes.Sales_Office);
                frm.ShowDialog();
                ldtSalesOffice.Properties.DataSource = null;
                if (frm.CreatedOffice != null)
                {
                     CommonTasks.GetLookupEdit(ldtSalesOffice, OFFICELOOKUP_BLL.MyBLL.GetSalesOffices(), "OFFICENAME", "ID");
                    ldtSalesOffice.EditValue = frm.CreatedOffice.ID;
                }
            }
        }

        private void ldtSalesEngNew_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Plus)
            {
                var frm = new AJM.UI_Forms.EMPLOOKUP_UI(EmpTypes.SaleEngineer);
                frm.ShowDialog();
                ldtSalesEngNew.Properties.DataSource = null;
                if (frm.createdEmp != null)
                {
                    CommonTasks.GetLookupEdit(ldtSalesEngNew, EMPLOOKUP_BLL.MyBLL.GetSalesEngineers(), "EMPNAME", "ID");
                    ldtSalesEngNew.EditValue = frm.createdEmp.ID;
                }
            }
        }

        private void btniViewSchedule_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new InquirySchedule_UI();
            frm.TopMost = true;
       
            frm.Show();
        }     
    }
}

   
          






