/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 5/15/2026 10:02:23 AM
--------------------------------------------------*/
using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class PHASE : BASEENTITY
    {       
		private int? _Id;
		private string _BuildingCode;
		private int? _BuildingRev;
		private string _PhaseCode;
		private int? _PhaseNumber;
		private int? _PhaseTypeId;
		private string _PhaseDetails;
		private int? _PhaseRevision;
		private int? _PhaseStatus;
		private DateTime? _PhaseStatusChange;
		private int? _FinanceStatus;
		private DateTime? _FinanceStatusChange;
		private decimal? _EstimatedWeight;
		private decimal? _BOMWeight;
		private decimal? _ShippedWeight;
		private int? _SubContractorId;
		private decimal? _SubContractValue;
		private string _SubcontCurrency;
		private decimal? _SubcontCurrencyRate;
		private string _SubcontNotes;
		private bool?  _IsOutSourced;
		private string _Notes;
		private string _ProcessingStatus;
		private string _RevisionStatus;
		private string _PhaseDescription;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private decimal? _InitialEstWeight;
		private int? _MfgUnitId;
		private List<ITEM>  _embededItemPhase;
		private PHASETYPE _embededPhaseType;

        public PHASE()
        {
		 _Id = null;
		 _BuildingCode = null;
		 _BuildingRev = null;
		 _PhaseCode = null;
		 _PhaseNumber = null;
		 _PhaseTypeId = null;
		 _PhaseDetails = null;
		 _PhaseRevision = null;
		 _PhaseStatus = null;
		 _PhaseStatusChange = null;
		 _FinanceStatus = null;
		 _FinanceStatusChange = null;
		 _EstimatedWeight = null;
		 _BOMWeight = null;
		 _ShippedWeight = null;
		 _SubContractorId = null;
		 _SubContractValue = null;
		 _SubcontCurrency = null;
		 _SubcontCurrencyRate = null;
		 _SubcontNotes = null;
		 _IsOutSourced = false;
		 _Notes = null;
		 _ProcessingStatus = null;
		 _RevisionStatus = null;
		 _PhaseDescription = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _InitialEstWeight = null;
		 _MfgUnitId = null;
		 _embededItemPhase = new List<ITEM>(); 
		 _embededPhaseType = new PHASETYPE(); 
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

        public string  BUILDINGCODE
        {
            get
            {
                return _BuildingCode;
            }
            set
            {
                
                if ( value != _BuildingCode)
                {
                    _BuildingCode = value;
                    NotifyPropertyChanged("BUILDINGCODE");

                }
            }
        }        

        public int?  BUILDINGREV
        {
            get
            {
                return _BuildingRev;
            }
            set
            {
                
                if ( value != _BuildingRev)
                {
                    _BuildingRev = value;
                    NotifyPropertyChanged("BUILDINGREV");

                }
            }
        }        

        public string  PHASECODE
        {
            get
            {
                return _PhaseCode;
            }
            set
            {
                
                if ( value != _PhaseCode)
                {
                    _PhaseCode = value;
                    NotifyPropertyChanged("PHASECODE");

                }
            }
        }        

        public int?  PHASENUMBER
        {
            get
            {
                return _PhaseNumber;
            }
            set
            {
                
                if ( value != _PhaseNumber)
                {
                    _PhaseNumber = value;
                    NotifyPropertyChanged("PHASENUMBER");

                }
            }
        }        

        public int?  PHASETYPEID
        {
            get
            {
                return _PhaseTypeId;
            }
            set
            {
                
                if ( value != _PhaseTypeId)
                {
                    _PhaseTypeId = value;
                    NotifyPropertyChanged("PHASETYPEID");

                }
            }
        }        

        public string  PHASEDETAILS
        {
            get
            {
                return _PhaseDetails;
            }
            set
            {
                
                if ( value != _PhaseDetails)
                {
                    _PhaseDetails = value;
                    NotifyPropertyChanged("PHASEDETAILS");

                }
            }
        }        

        public int?  PHASEREVISION
        {
            get
            {
                return _PhaseRevision;
            }
            set
            {
                
                if ( value != _PhaseRevision)
                {
                    _PhaseRevision = value;
                    NotifyPropertyChanged("PHASEREVISION");

                }
            }
        }        

        public int?  PHASESTATUS
        {
            get
            {
                return _PhaseStatus;
            }
            set
            {
                
                if ( value != _PhaseStatus)
                {
                    _PhaseStatus = value;
                    NotifyPropertyChanged("PHASESTATUS");

                }
            }
        }        

        public DateTime?  PHASESTATUSCHANGE
        {
            get
            {
                return _PhaseStatusChange;
            }
            set
            {
                
                if ( value != _PhaseStatusChange)
                {
                    _PhaseStatusChange = value;
                    NotifyPropertyChanged("PHASESTATUSCHANGE");

                }
            }
        }        

        public int?  FINANCESTATUS
        {
            get
            {
                return _FinanceStatus;
            }
            set
            {
                
                if ( value != _FinanceStatus)
                {
                    _FinanceStatus = value;
                    NotifyPropertyChanged("FINANCESTATUS");

                }
            }
        }        

        public DateTime?  FINANCESTATUSCHANGE
        {
            get
            {
                return _FinanceStatusChange;
            }
            set
            {
                
                if ( value != _FinanceStatusChange)
                {
                    _FinanceStatusChange = value;
                    NotifyPropertyChanged("FINANCESTATUSCHANGE");

                }
            }
        }        

        public decimal?  ESTIMATEDWEIGHT
        {
            get
            {
                return _EstimatedWeight;
            }
            set
            {
                
                if ( value != _EstimatedWeight)
                {
                    _EstimatedWeight = value;
                    NotifyPropertyChanged("ESTIMATEDWEIGHT");

                }
            }
        }        

        public decimal?  BOMWEIGHT
        {
            get
            {
                return _BOMWeight;
            }
            set
            {
                
                if ( value != _BOMWeight)
                {
                    _BOMWeight = value;
                    NotifyPropertyChanged("BOMWEIGHT");

                }
            }
        }        

        public decimal?  SHIPPEDWEIGHT
        {
            get
            {
                return _ShippedWeight;
            }
            set
            {
                
                if ( value != _ShippedWeight)
                {
                    _ShippedWeight = value;
                    NotifyPropertyChanged("SHIPPEDWEIGHT");

                }
            }
        }        

        public int?  SUBCONTRACTORID
        {
            get
            {
                return _SubContractorId;
            }
            set
            {
                
                if ( value != _SubContractorId)
                {
                    _SubContractorId = value;
                    NotifyPropertyChanged("SUBCONTRACTORID");

                }
            }
        }        

        public decimal?  SUBCONTRACTVALUE
        {
            get
            {
                return _SubContractValue;
            }
            set
            {
                
                if ( value != _SubContractValue)
                {
                    _SubContractValue = value;
                    NotifyPropertyChanged("SUBCONTRACTVALUE");

                }
            }
        }        

        public string  SUBCONTCURRENCY
        {
            get
            {
                return _SubcontCurrency;
            }
            set
            {
                
                if ( value != _SubcontCurrency)
                {
                    _SubcontCurrency = value;
                    NotifyPropertyChanged("SUBCONTCURRENCY");

                }
            }
        }        

        public decimal?  SUBCONTCURRENCYRATE
        {
            get
            {
                return _SubcontCurrencyRate;
            }
            set
            {
                
                if ( value != _SubcontCurrencyRate)
                {
                    _SubcontCurrencyRate = value;
                    NotifyPropertyChanged("SUBCONTCURRENCYRATE");

                }
            }
        }        

        public string  SUBCONTNOTES
        {
            get
            {
                return _SubcontNotes;
            }
            set
            {
                
                if ( value != _SubcontNotes)
                {
                    _SubcontNotes = value;
                    NotifyPropertyChanged("SUBCONTNOTES");

                }
            }
        }        

        public bool?  ISOUTSOURCED
        {
            get
            {
                return _IsOutSourced;
            }
            set
            {
                
                if ( value != _IsOutSourced)
                {
                    _IsOutSourced = value;
                    NotifyPropertyChanged("ISOUTSOURCED");

                }
            }
        }        

        public string  NOTES
        {
            get
            {
                return _Notes;
            }
            set
            {
                
                if ( value != _Notes)
                {
                    _Notes = value;
                    NotifyPropertyChanged("NOTES");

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

        public string  PHASEDESCRIPTION
        {
            get
            {
                return _PhaseDescription;
            }
            set
            {
                
                if ( value != _PhaseDescription)
                {
                    _PhaseDescription = value;
                    NotifyPropertyChanged("PHASEDESCRIPTION");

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

        public decimal?  INITIALESTWEIGHT
        {
            get
            {
                return _InitialEstWeight;
            }
            set
            {
                
                if ( value != _InitialEstWeight)
                {
                    _InitialEstWeight = value;
                    NotifyPropertyChanged("INITIALESTWEIGHT");

                }
            }
        }        

        public int?  MFGUNITID
        {
            get
            {
                return _MfgUnitId;
            }
            set
            {
                
                if ( value != _MfgUnitId)
                {
                    _MfgUnitId = value;
                    NotifyPropertyChanged("MFGUNITID");

                }
            }
        }        

		public List<ITEM>  INNER_ITEMPHASE
		{
			get
			{
				 _embededItemPhase.Clear();
				 _embededItemPhase.AddRange(ITEM_DAL.Singleton_Instance.SelectByFK_PhaseId(ID));
				 return _embededItemPhase;
			}
			set
			{
				if (!value.Equals( _embededItemPhase))
				{
					 _embededItemPhase = value;
				}
			}
		}
		public PHASETYPE INNER_PHASETYPE
		{
			get
			{
				if(PHASETYPEID != null )
					  _embededPhaseType=PHASETYPE_DAL.Singleton_Instance.SelectBy_PK(PHASETYPEID);
				return  _embededPhaseType;
			}
			set
			{
				if (!value.Equals( _embededPhaseType))
				{
					 _embededPhaseType = value;
				}
			}
		}
    }
}




