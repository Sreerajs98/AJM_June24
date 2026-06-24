/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:01 PM
--------------------------------------------------*/
using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class JOB : BASEENTITY
    {       
		private int? _Id;
		private string _AreaPrefix;
		private string _JobPrefix;
		private int? _JobNumber;
		private string _JobCode;
		private int? _JobRevision;
		private bool?  _IsJobCodeManual;
		private int? _JobStatus;
		private DateTime? _JobEnteredDate;
		private int? _PMDEngineerId;
		private string _Remarks;
		private int? _FreightModeId;
		private string _JobOrderType;
		private bool?  _IsPayerDifferent;
		private string _AlternatePayerName;
		private bool?  _IsDeclarationReceived;
		private string _PaymentNotes;
		private string _ProjectName;
		private string _ProjectType;
		private string _ProjCurrencyCode;
		private decimal? _ProjCurrencyRate;
		private decimal? _ProjectValue;
		private decimal? _ProjectFunctionalValue;
		private bool?  _PanaltyApplicable;
		private string _PanaltyNotes;
		private bool?  _InspectionRequired;
		private string _InspectionNotes;
		private bool?  _SpecialPaintReqd;
		private string _SpecialPaintNotes;
		private string _SteelColor;
		private string _SheetColor;
		private string _DeliveryWeeks;
		private DateTime? _ContractLapseDate;
		private string _ProcessingStatus;
		private string _RevisionStatus;
		private DateTime? _CycleStartDate;
		private DateTime? _CycleEndDate;
		private decimal? _SumOfPaymentReceived;
		private bool?  _MTRVisibility;
		private int? _Hoqid;
		private int? _CustomerId;
		private DateTime? _ContPOsignedDate;
		private DateTime? _ContAprDdlnDate;
		private string _ContAprDdlnWeeks;
		private DateTime? _FabTrigrDdlnDate;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private int? _ContSignToFIC;
		private int? _ContSignToOFA;
		private int? _ContSignToSIC;
		private int? _DICtoFIC;
		private int? _DIPtoDIC;
		private DateTime? _EngDeadLineDate;
		private DateTime? _FabCompDdlnDate;
		private DateTime? _LDSAsPerPC;
		private decimal? _PaymentRcvdPercntage;
		private DateTime? _SBOSheetETADt;
		private DateTime? _SBOSheetPRRaisedDt;
		private DateTime? _TriggerDate;
		private DateTime? _BRFDate;
		private int? _BRFRev;

        public JOB()
        {
		 _Id = null;
		 _AreaPrefix = null;
		 _JobPrefix = null;
		 _JobNumber = null;
		 _JobCode = null;
		 _JobRevision = null;
		 _IsJobCodeManual = false;
		 _JobStatus = null;
		 _JobEnteredDate = null;
		 _PMDEngineerId = null;
		 _Remarks = null;
		 _FreightModeId = null;
		 _JobOrderType = null;
		 _IsPayerDifferent = false;
		 _AlternatePayerName = null;
		 _IsDeclarationReceived = false;
		 _PaymentNotes = null;
		 _ProjectName = null;
		 _ProjectType = null;
		 _ProjCurrencyCode = null;
		 _ProjCurrencyRate = null;
		 _ProjectValue = null;
		 _ProjectFunctionalValue = null;
		 _PanaltyApplicable = false;
		 _PanaltyNotes = null;
		 _InspectionRequired = false;
		 _InspectionNotes = null;
		 _SpecialPaintReqd = false;
		 _SpecialPaintNotes = null;
		 _SteelColor = null;
		 _SheetColor = null;
		 _DeliveryWeeks = null;
		 _ContractLapseDate = null;
		 _ProcessingStatus = null;
		 _RevisionStatus = null;
		 _CycleStartDate = null;
		 _CycleEndDate = null;
		 _SumOfPaymentReceived = null;
		 _MTRVisibility = false;
		 _Hoqid = null;
		 _CustomerId = null;
		 _ContPOsignedDate = null;
		 _ContAprDdlnDate = null;
		 _ContAprDdlnWeeks = null;
		 _FabTrigrDdlnDate = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _ContSignToFIC = null;
		 _ContSignToOFA = null;
		 _ContSignToSIC = null;
		 _DICtoFIC = null;
		 _DIPtoDIC = null;
		 _EngDeadLineDate = null;
		 _FabCompDdlnDate = null;
		 _LDSAsPerPC = null;
		 _PaymentRcvdPercntage = null;
		 _SBOSheetETADt = null;
		 _SBOSheetPRRaisedDt = null;
		 _TriggerDate = null;
		 _BRFDate = null;
		 _BRFRev = null;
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

        public string  JOBPREFIX
        {
            get
            {
                return _JobPrefix;
            }
            set
            {
                
                if ( value != _JobPrefix)
                {
                    _JobPrefix = value;
                    NotifyPropertyChanged("JOBPREFIX");

                }
            }
        }        

        public int?  JOBNUMBER
        {
            get
            {
                return _JobNumber;
            }
            set
            {
                
                if ( value != _JobNumber)
                {
                    _JobNumber = value;
                    NotifyPropertyChanged("JOBNUMBER");

                }
            }
        }        

        public string  JOBCODE
        {
            get
            {
                return _JobCode;
            }
            set
            {
                
                if ( value != _JobCode)
                {
                    _JobCode = value;
                    NotifyPropertyChanged("JOBCODE");

                }
            }
        }        

        public int?  JOBREVISION
        {
            get
            {
                return _JobRevision;
            }
            set
            {
                
                if ( value != _JobRevision)
                {
                    _JobRevision = value;
                    NotifyPropertyChanged("JOBREVISION");

                }
            }
        }        

        public bool?  ISJOBCODEMANUAL
        {
            get
            {
                return _IsJobCodeManual;
            }
            set
            {
                
                if ( value != _IsJobCodeManual)
                {
                    _IsJobCodeManual = value;
                    NotifyPropertyChanged("ISJOBCODEMANUAL");

                }
            }
        }        

        public int?  JOBSTATUS
        {
            get
            {
                return _JobStatus;
            }
            set
            {
                
                if ( value != _JobStatus)
                {
                    _JobStatus = value;
                    NotifyPropertyChanged("JOBSTATUS");

                }
            }
        }        

        public DateTime?  JOBENTEREDDATE
        {
            get
            {
                return _JobEnteredDate;
            }
            set
            {
                
                if ( value != _JobEnteredDate)
                {
                    _JobEnteredDate = value;
                    NotifyPropertyChanged("JOBENTEREDDATE");

                }
            }
        }        

        public int?  PMDENGINEERID
        {
            get
            {
                return _PMDEngineerId;
            }
            set
            {
                
                if ( value != _PMDEngineerId)
                {
                    _PMDEngineerId = value;
                    NotifyPropertyChanged("PMDENGINEERID");

                }
            }
        }        

        public string  REMARKS
        {
            get
            {
                return _Remarks;
            }
            set
            {
                
                if ( value != _Remarks)
                {
                    _Remarks = value;
                    NotifyPropertyChanged("REMARKS");

                }
            }
        }        

        public int?  FREIGHTMODEID
        {
            get
            {
                return _FreightModeId;
            }
            set
            {
                
                if ( value != _FreightModeId)
                {
                    _FreightModeId = value;
                    NotifyPropertyChanged("FREIGHTMODEID");

                }
            }
        }        

        public string  JOBORDERTYPE
        {
            get
            {
                return _JobOrderType;
            }
            set
            {
                
                if ( value != _JobOrderType)
                {
                    _JobOrderType = value;
                    NotifyPropertyChanged("JOBORDERTYPE");

                }
            }
        }        

        public bool?  ISPAYERDIFFERENT
        {
            get
            {
                return _IsPayerDifferent;
            }
            set
            {
                
                if ( value != _IsPayerDifferent)
                {
                    _IsPayerDifferent = value;
                    NotifyPropertyChanged("ISPAYERDIFFERENT");

                }
            }
        }        

        public string  ALTERNATEPAYERNAME
        {
            get
            {
                return _AlternatePayerName;
            }
            set
            {
                
                if ( value != _AlternatePayerName)
                {
                    _AlternatePayerName = value;
                    NotifyPropertyChanged("ALTERNATEPAYERNAME");

                }
            }
        }        

        public bool?  ISDECLARATIONRECEIVED
        {
            get
            {
                return _IsDeclarationReceived;
            }
            set
            {
                
                if ( value != _IsDeclarationReceived)
                {
                    _IsDeclarationReceived = value;
                    NotifyPropertyChanged("ISDECLARATIONRECEIVED");

                }
            }
        }        

        public string  PAYMENTNOTES
        {
            get
            {
                return _PaymentNotes;
            }
            set
            {
                
                if ( value != _PaymentNotes)
                {
                    _PaymentNotes = value;
                    NotifyPropertyChanged("PAYMENTNOTES");

                }
            }
        }        

        public string  PROJECTNAME
        {
            get
            {
                return _ProjectName;
            }
            set
            {
                
                if ( value != _ProjectName)
                {
                    _ProjectName = value;
                    NotifyPropertyChanged("PROJECTNAME");

                }
            }
        }        

        public string  PROJECTTYPE
        {
            get
            {
                return _ProjectType;
            }
            set
            {
                
                if ( value != _ProjectType)
                {
                    _ProjectType = value;
                    NotifyPropertyChanged("PROJECTTYPE");

                }
            }
        }        

        public string  PROJCURRENCYCODE
        {
            get
            {
                return _ProjCurrencyCode;
            }
            set
            {
                
                if ( value != _ProjCurrencyCode)
                {
                    _ProjCurrencyCode = value;
                    NotifyPropertyChanged("PROJCURRENCYCODE");

                }
            }
        }        

        public decimal?  PROJCURRENCYRATE
        {
            get
            {
                return _ProjCurrencyRate;
            }
            set
            {
                
                if ( value != _ProjCurrencyRate)
                {
                    _ProjCurrencyRate = value;
                    NotifyPropertyChanged("PROJCURRENCYRATE");

                }
            }
        }        

        public decimal?  PROJECTVALUE
        {
            get
            {
                return _ProjectValue;
            }
            set
            {
                
                if ( value != _ProjectValue)
                {
                    _ProjectValue = value;
                    NotifyPropertyChanged("PROJECTVALUE");

                }
            }
        }        

        public decimal?  PROJECTFUNCTIONALVALUE
        {
            get
            {
                return _ProjectFunctionalValue;
            }
            set
            {
                
                if ( value != _ProjectFunctionalValue)
                {
                    _ProjectFunctionalValue = value;
                    NotifyPropertyChanged("PROJECTFUNCTIONALVALUE");

                }
            }
        }        

        public bool?  PANALTYAPPLICABLE
        {
            get
            {
                return _PanaltyApplicable;
            }
            set
            {
                
                if ( value != _PanaltyApplicable)
                {
                    _PanaltyApplicable = value;
                    NotifyPropertyChanged("PANALTYAPPLICABLE");

                }
            }
        }        

        public string  PANALTYNOTES
        {
            get
            {
                return _PanaltyNotes;
            }
            set
            {
                
                if ( value != _PanaltyNotes)
                {
                    _PanaltyNotes = value;
                    NotifyPropertyChanged("PANALTYNOTES");

                }
            }
        }        

        public bool?  INSPECTIONREQUIRED
        {
            get
            {
                return _InspectionRequired;
            }
            set
            {
                
                if ( value != _InspectionRequired)
                {
                    _InspectionRequired = value;
                    NotifyPropertyChanged("INSPECTIONREQUIRED");

                }
            }
        }        

        public string  INSPECTIONNOTES
        {
            get
            {
                return _InspectionNotes;
            }
            set
            {
                
                if ( value != _InspectionNotes)
                {
                    _InspectionNotes = value;
                    NotifyPropertyChanged("INSPECTIONNOTES");

                }
            }
        }        

        public bool?  SPECIALPAINTREQD
        {
            get
            {
                return _SpecialPaintReqd;
            }
            set
            {
                
                if ( value != _SpecialPaintReqd)
                {
                    _SpecialPaintReqd = value;
                    NotifyPropertyChanged("SPECIALPAINTREQD");

                }
            }
        }        

        public string  SPECIALPAINTNOTES
        {
            get
            {
                return _SpecialPaintNotes;
            }
            set
            {
                
                if ( value != _SpecialPaintNotes)
                {
                    _SpecialPaintNotes = value;
                    NotifyPropertyChanged("SPECIALPAINTNOTES");

                }
            }
        }        

        public string  STEELCOLOR
        {
            get
            {
                return _SteelColor;
            }
            set
            {
                
                if ( value != _SteelColor)
                {
                    _SteelColor = value;
                    NotifyPropertyChanged("STEELCOLOR");

                }
            }
        }        

        public string  SHEETCOLOR
        {
            get
            {
                return _SheetColor;
            }
            set
            {
                
                if ( value != _SheetColor)
                {
                    _SheetColor = value;
                    NotifyPropertyChanged("SHEETCOLOR");

                }
            }
        }        

        public string  DELIVERYWEEKS
        {
            get
            {
                return _DeliveryWeeks;
            }
            set
            {
                
                if ( value != _DeliveryWeeks)
                {
                    _DeliveryWeeks = value;
                    NotifyPropertyChanged("DELIVERYWEEKS");

                }
            }
        }        

        public DateTime?  CONTRACTLAPSEDATE
        {
            get
            {
                return _ContractLapseDate;
            }
            set
            {
                
                if ( value != _ContractLapseDate)
                {
                    _ContractLapseDate = value;
                    NotifyPropertyChanged("CONTRACTLAPSEDATE");

                }
            }
        }        

        public string  PROCESSINGSTATUS
        {
            get
            {
                return _ProcessingStatus;
            }
            set
            {
                
                if ( value != _ProcessingStatus)
                {
                    _ProcessingStatus = value;
                    NotifyPropertyChanged("PROCESSINGSTATUS");

                }
            }
        }        

        public string  REVISIONSTATUS
        {
            get
            {
                return _RevisionStatus;
            }
            set
            {
                
                if ( value != _RevisionStatus)
                {
                    _RevisionStatus = value;
                    NotifyPropertyChanged("REVISIONSTATUS");

                }
            }
        }        

        public DateTime?  CYCLESTARTDATE
        {
            get
            {
                return _CycleStartDate;
            }
            set
            {
                
                if ( value != _CycleStartDate)
                {
                    _CycleStartDate = value;
                    NotifyPropertyChanged("CYCLESTARTDATE");

                }
            }
        }        

        public DateTime?  CYCLEENDDATE
        {
            get
            {
                return _CycleEndDate;
            }
            set
            {
                
                if ( value != _CycleEndDate)
                {
                    _CycleEndDate = value;
                    NotifyPropertyChanged("CYCLEENDDATE");

                }
            }
        }        

        public decimal?  SUMOFPAYMENTRECEIVED
        {
            get
            {
                return _SumOfPaymentReceived;
            }
            set
            {
                
                if ( value != _SumOfPaymentReceived)
                {
                    _SumOfPaymentReceived = value;
                    NotifyPropertyChanged("SUMOFPAYMENTRECEIVED");

                }
            }
        }        

        public bool?  MTR_VISIBILITY
        {
            get
            {
                return _MTRVisibility;
            }
            set
            {
                
                if ( value != _MTRVisibility)
                {
                    _MTRVisibility = value;
                    NotifyPropertyChanged("MTR_VISIBILITY");

                }
            }
        }        

        public int?  HOQID
        {
            get
            {
                return _Hoqid;
            }
            set
            {
                
                if ( value != _Hoqid)
                {
                    _Hoqid = value;
                    NotifyPropertyChanged("HOQID");

                }
            }
        }        

        public int?  CUSTOMERID
        {
            get
            {
                return _CustomerId;
            }
            set
            {
                
                if ( value != _CustomerId)
                {
                    _CustomerId = value;
                    NotifyPropertyChanged("CUSTOMERID");

                }
            }
        }        

        public DateTime?  CONTPOSIGNEDDATE
        {
            get
            {
                return _ContPOsignedDate;
            }
            set
            {
                
                if ( value != _ContPOsignedDate)
                {
                    _ContPOsignedDate = value;
                    NotifyPropertyChanged("CONTPOSIGNEDDATE");

                }
            }
        }        

        public DateTime?  CONTAPRDDLNDATE
        {
            get
            {
                return _ContAprDdlnDate;
            }
            set
            {
                
                if ( value != _ContAprDdlnDate)
                {
                    _ContAprDdlnDate = value;
                    NotifyPropertyChanged("CONTAPRDDLNDATE");

                }
            }
        }        

        public string  CONTAPRDDLNWEEKS
        {
            get
            {
                return _ContAprDdlnWeeks;
            }
            set
            {
                
                if ( value != _ContAprDdlnWeeks)
                {
                    _ContAprDdlnWeeks = value;
                    NotifyPropertyChanged("CONTAPRDDLNWEEKS");

                }
            }
        }        

        public DateTime?  FABTRIGRDDLNDATE
        {
            get
            {
                return _FabTrigrDdlnDate;
            }
            set
            {
                
                if ( value != _FabTrigrDdlnDate)
                {
                    _FabTrigrDdlnDate = value;
                    NotifyPropertyChanged("FABTRIGRDDLNDATE");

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

        public int?  CONTSIGNTOFIC
        {
            get
            {
                return _ContSignToFIC;
            }
            set
            {
                
                if ( value != _ContSignToFIC)
                {
                    _ContSignToFIC = value;
                    NotifyPropertyChanged("CONTSIGNTOFIC");

                }
            }
        }        

        public int?  CONTSIGNTOOFA
        {
            get
            {
                return _ContSignToOFA;
            }
            set
            {
                
                if ( value != _ContSignToOFA)
                {
                    _ContSignToOFA = value;
                    NotifyPropertyChanged("CONTSIGNTOOFA");

                }
            }
        }        

        public int?  CONTSIGNTOSIC
        {
            get
            {
                return _ContSignToSIC;
            }
            set
            {
                
                if ( value != _ContSignToSIC)
                {
                    _ContSignToSIC = value;
                    NotifyPropertyChanged("CONTSIGNTOSIC");

                }
            }
        }        

        public int?  DICTOFIC
        {
            get
            {
                return _DICtoFIC;
            }
            set
            {
                
                if ( value != _DICtoFIC)
                {
                    _DICtoFIC = value;
                    NotifyPropertyChanged("DICTOFIC");

                }
            }
        }        

        public int?  DIPTODIC
        {
            get
            {
                return _DIPtoDIC;
            }
            set
            {
                
                if ( value != _DIPtoDIC)
                {
                    _DIPtoDIC = value;
                    NotifyPropertyChanged("DIPTODIC");

                }
            }
        }        

        public DateTime?  ENGDEADLINEDATE
        {
            get
            {
                return _EngDeadLineDate;
            }
            set
            {
                
                if ( value != _EngDeadLineDate)
                {
                    _EngDeadLineDate = value;
                    NotifyPropertyChanged("ENGDEADLINEDATE");

                }
            }
        }        

        public DateTime?  FABCOMPDDLNDATE
        {
            get
            {
                return _FabCompDdlnDate;
            }
            set
            {
                
                if ( value != _FabCompDdlnDate)
                {
                    _FabCompDdlnDate = value;
                    NotifyPropertyChanged("FABCOMPDDLNDATE");

                }
            }
        }        

        public DateTime?  LDSASPERPC
        {
            get
            {
                return _LDSAsPerPC;
            }
            set
            {
                
                if ( value != _LDSAsPerPC)
                {
                    _LDSAsPerPC = value;
                    NotifyPropertyChanged("LDSASPERPC");

                }
            }
        }        

        public decimal?  PAYMENTRCVDPERCNTAGE
        {
            get
            {
                return _PaymentRcvdPercntage;
            }
            set
            {
                
                if ( value != _PaymentRcvdPercntage)
                {
                    _PaymentRcvdPercntage = value;
                    NotifyPropertyChanged("PAYMENTRCVDPERCNTAGE");

                }
            }
        }        

        public DateTime?  SBOSHEETETADT
        {
            get
            {
                return _SBOSheetETADt;
            }
            set
            {
                
                if ( value != _SBOSheetETADt)
                {
                    _SBOSheetETADt = value;
                    NotifyPropertyChanged("SBOSHEETETADT");

                }
            }
        }        

        public DateTime?  SBOSHEETPRRAISEDDT
        {
            get
            {
                return _SBOSheetPRRaisedDt;
            }
            set
            {
                
                if ( value != _SBOSheetPRRaisedDt)
                {
                    _SBOSheetPRRaisedDt = value;
                    NotifyPropertyChanged("SBOSHEETPRRAISEDDT");

                }
            }
        }        

        public DateTime?  TRIGGERDATE
        {
            get
            {
                return _TriggerDate;
            }
            set
            {
                
                if ( value != _TriggerDate)
                {
                    _TriggerDate = value;
                    NotifyPropertyChanged("TRIGGERDATE");

                }
            }
        }        

        public DateTime?  BRF_DATE
        {
            get
            {
                return _BRFDate;
            }
            set
            {
                
                if ( value != _BRFDate)
                {
                    _BRFDate = value;
                    NotifyPropertyChanged("BRF_DATE");

                }
            }
        }        

        public int?  BRF_REV
        {
            get
            {
                return _BRFRev;
            }
            set
            {
                
                if ( value != _BRFRev)
                {
                    _BRFRev = value;
                    NotifyPropertyChanged("BRF_REV");

                }
            }
        }        

    }
}




