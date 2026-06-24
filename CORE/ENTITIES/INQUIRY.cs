/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 10/7/2025 12:21:32 AM
--------------------------------------------------*/
using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class INQUIRY : BASEENTITY
    {       
		private int? _Id;
		private string _AreaPrefix;
		private int? _QuoteYear;
		private int? _HOQNumber;
		private string _HOQCode;
		private string _ManualHOQCode;
		private int? _QuoteRevision;
		private DateTime? _QuoteReceivedDate;
		private DateTime? _QuoteScheduledDate;
		private DateTime? _QuoteReleasedDate;
		private int? _SalesManagerId;
		private int? _SaleEngineerId;
		private int? _EstEngineerId;
		private int? _SalesOfficeId;
		private int? _RegionalOfficeId;
		private string _EstimationNotes;
		private string _InquiryType;
		private string _InquiryStatus;
		private string _ConvertedToJobCode;
		private string _RevisionNotes;
		private int? _BRFRevision;
		private string _NumberOfBuildings;
		private string _ProgressStatus;
		private int? _BatchId;
		private bool?  _IsUnPostedDraft;
		private string _PostingError;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public INQUIRY()
        {
		 _Id = null;
		 _AreaPrefix = null;
		 _QuoteYear = null;
		 _HOQNumber = null;
		 _HOQCode = null;
		 _ManualHOQCode = null;
		 _QuoteRevision = null;
		 _QuoteReceivedDate = null;
		 _QuoteScheduledDate = null;
		 _QuoteReleasedDate = null;
		 _SalesManagerId = null;
		 _SaleEngineerId = null;
		 _EstEngineerId = null;
		 _SalesOfficeId = null;
		 _RegionalOfficeId = null;
		 _EstimationNotes = null;
		 _InquiryType = null;
		 _InquiryStatus = null;
		 _ConvertedToJobCode = null;
		 _RevisionNotes = null;
		 _BRFRevision = null;
		 _NumberOfBuildings = null;
		 _ProgressStatus = null;
		 _BatchId = null;
		 _IsUnPostedDraft = false;
		 _PostingError = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
        }        

        public int?  ID
        {
            get
            {
                return _Id;
            }
            set
            {
                
                if ( value != _Id)
                {
                    _Id = value;
                    NotifyPropertyChanged("ID");

                }
            }
        }        

        public string  AREAPREFIX
        {
            get
            {
                return _AreaPrefix;
            }
            set
            {
                
                if ( value != _AreaPrefix)
                {
                    _AreaPrefix = value;
                    NotifyPropertyChanged("AREAPREFIX");

                }
            }
        }        

        public int?  QUOTEYEAR
        {
            get
            {
                return _QuoteYear;
            }
            set
            {
                
                if ( value != _QuoteYear)
                {
                    _QuoteYear = value;
                    NotifyPropertyChanged("QUOTEYEAR");

                }
            }
        }        

        public int?  HOQ_NUMBER
        {
            get
            {
                return _HOQNumber;
            }
            set
            {
                
                if ( value != _HOQNumber)
                {
                    _HOQNumber = value;
                    NotifyPropertyChanged("HOQ_NUMBER");

                }
            }
        }        

        public string  HOQCODE
        {
            get
            {
                return _HOQCode;
            }
            set
            {
                
                if ( value != _HOQCode)
                {
                    _HOQCode = value;
                    NotifyPropertyChanged("HOQCODE");

                }
            }
        }        

        public string  MANUALHOQCODE
        {
            get
            {
                return _ManualHOQCode;
            }
            set
            {
                
                if ( value != _ManualHOQCode)
                {
                    _ManualHOQCode = value;
                    NotifyPropertyChanged("MANUALHOQCODE");

                }
            }
        }        

        public int?  QUOTEREVISION
        {
            get
            {
                return _QuoteRevision;
            }
            set
            {
                
                if ( value != _QuoteRevision)
                {
                    _QuoteRevision = value;
                    NotifyPropertyChanged("QUOTEREVISION");

                }
            }
        }        

        public DateTime?  QUOTERECEIVEDDATE
        {
            get
            {
                return _QuoteReceivedDate;
            }
            set
            {
                
                if ( value != _QuoteReceivedDate)
                {
                    _QuoteReceivedDate = value;
                    NotifyPropertyChanged("QUOTERECEIVEDDATE");

                }
            }
        }        

        public DateTime?  QUOTESCHEDULEDDATE
        {
            get
            {
                return _QuoteScheduledDate;
            }
            set
            {
                
                if ( value != _QuoteScheduledDate)
                {
                    _QuoteScheduledDate = value;
                    NotifyPropertyChanged("QUOTESCHEDULEDDATE");

                }
            }
        }        

        public DateTime?  QUOTERELEASEDDATE
        {
            get
            {
                return _QuoteReleasedDate;
            }
            set
            {
                
                if ( value != _QuoteReleasedDate)
                {
                    _QuoteReleasedDate = value;
                    NotifyPropertyChanged("QUOTERELEASEDDATE");

                }
            }
        }        

        public int?  SALESMANAGERID
        {
            get
            {
                return _SalesManagerId;
            }
            set
            {
                
                if ( value != _SalesManagerId)
                {
                    _SalesManagerId = value;
                    NotifyPropertyChanged("SALESMANAGERID");

                }
            }
        }        

        public int?  SALEENGINEERID
        {
            get
            {
                return _SaleEngineerId;
            }
            set
            {
                
                if ( value != _SaleEngineerId)
                {
                    _SaleEngineerId = value;
                    NotifyPropertyChanged("SALEENGINEERID");

                }
            }
        }        

        public int?  ESTENGINEERID
        {
            get
            {
                return _EstEngineerId;
            }
            set
            {
                
                if ( value != _EstEngineerId)
                {
                    _EstEngineerId = value;
                    NotifyPropertyChanged("ESTENGINEERID");

                }
            }
        }        

        public int?  SALESOFFICEID
        {
            get
            {
                return _SalesOfficeId;
            }
            set
            {
                
                if ( value != _SalesOfficeId)
                {
                    _SalesOfficeId = value;
                    NotifyPropertyChanged("SALESOFFICEID");

                }
            }
        }        

        public int?  REGIONALOFFICEID
        {
            get
            {
                return _RegionalOfficeId;
            }
            set
            {
                
                if ( value != _RegionalOfficeId)
                {
                    _RegionalOfficeId = value;
                    NotifyPropertyChanged("REGIONALOFFICEID");

                }
            }
        }        

        public string  ESTIMATIONNOTES
        {
            get
            {
                return _EstimationNotes;
            }
            set
            {
                
                if ( value != _EstimationNotes)
                {
                    _EstimationNotes = value;
                    NotifyPropertyChanged("ESTIMATIONNOTES");

                }
            }
        }        

        public string  INQUIRYTYPE
        {
            get
            {
                return _InquiryType;
            }
            set
            {
                
                if ( value != _InquiryType)
                {
                    _InquiryType = value;
                    NotifyPropertyChanged("INQUIRYTYPE");

                }
            }
        }        

        public string  INQUIRYSTATUS
        {
            get
            {
                return _InquiryStatus;
            }
            set
            {
                
                if ( value != _InquiryStatus)
                {
                    _InquiryStatus = value;
                    NotifyPropertyChanged("INQUIRYSTATUS");

                }
            }
        }        

        public string  CONVERTEDTOJOBCODE
        {
            get
            {
                return _ConvertedToJobCode;
            }
            set
            {
                
                if ( value != _ConvertedToJobCode)
                {
                    _ConvertedToJobCode = value;
                    NotifyPropertyChanged("CONVERTEDTOJOBCODE");

                }
            }
        }        

        public string  REVISIONNOTES
        {
            get
            {
                return _RevisionNotes;
            }
            set
            {
                
                if ( value != _RevisionNotes)
                {
                    _RevisionNotes = value;
                    NotifyPropertyChanged("REVISIONNOTES");

                }
            }
        }        

        public int?  BRF_REVISION
        {
            get
            {
                return _BRFRevision;
            }
            set
            {
                
                if ( value != _BRFRevision)
                {
                    _BRFRevision = value;
                    NotifyPropertyChanged("BRF_REVISION");

                }
            }
        }        

        public string  NUMBEROFBUILDINGS
        {
            get
            {
                return _NumberOfBuildings;
            }
            set
            {
                
                if ( value != _NumberOfBuildings)
                {
                    _NumberOfBuildings = value;
                    NotifyPropertyChanged("NUMBEROFBUILDINGS");

                }
            }
        }        

        public string  PROGRESSSTATUS
        {
            get
            {
                return _ProgressStatus;
            }
            set
            {
                
                if ( value != _ProgressStatus)
                {
                    _ProgressStatus = value;
                    NotifyPropertyChanged("PROGRESSSTATUS");

                }
            }
        }        

        public int?  BATCHID
        {
            get
            {
                return _BatchId;
            }
            set
            {
                
                if ( value != _BatchId)
                {
                    _BatchId = value;
                    NotifyPropertyChanged("BATCHID");

                }
            }
        }        

        public bool?  ISUNPOSTEDDRAFT
        {
            get
            {
                return _IsUnPostedDraft;
            }
            set
            {
                
                if ( value != _IsUnPostedDraft)
                {
                    _IsUnPostedDraft = value;
                    NotifyPropertyChanged("ISUNPOSTEDDRAFT");

                }
            }
        }        

        public string  POSTINGERROR
        {
            get
            {
                return _PostingError;
            }
            set
            {
                
                if ( value != _PostingError)
                {
                    _PostingError = value;
                    NotifyPropertyChanged("POSTINGERROR");

                }
            }
        }        

        public string  CREATEDBY
        {
            get
            {
                return _CreatedBy;
            }
            set
            {
                
                if ( value != _CreatedBy)
                {
                    _CreatedBy = value;
                    NotifyPropertyChanged("CREATEDBY");

                }
            }
        }        

        public string  UPDATEDBY
        {
            get
            {
                return _UpdatedBy;
            }
            set
            {
                
                if ( value != _UpdatedBy)
                {
                    _UpdatedBy = value;
                    NotifyPropertyChanged("UPDATEDBY");

                }
            }
        }        

        public DateTime?  CREATEDDATE
        {
            get
            {
                return _CreatedDate;
            }
            set
            {
                
                if ( value != _CreatedDate)
                {
                    _CreatedDate = value;
                    NotifyPropertyChanged("CREATEDDATE");

                }
            }
        }        

        public DateTime?  UPDATEDDATE
        {
            get
            {
                return _UpdatedDate;
            }
            set
            {
                
                if ( value != _UpdatedDate)
                {
                    _UpdatedDate = value;
                    NotifyPropertyChanged("UPDATEDDATE");

                }
            }
        }        

        public bool?  ISACTIVE
        {
            get
            {
                return _IsActive;
            }
            set
            {
                
                if ( value != _IsActive)
                {
                    _IsActive = value;
                    NotifyPropertyChanged("ISACTIVE");

                }
            }
        }        

    }
}




