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
    public partial class BUILDING : BASEENTITY
    {       
		private int? _Id;
		private string _JobCode;
		private int? _JobRev;
		private int? _BuildingNumber;
		private string _BuildingCode;
		private string _BuildingDetails;
		private string _SiteInfo;
		private int? _Quantity;
		private int? _BuildingRevision;
		private decimal? _EstimatedWeight;
		private decimal? _BOMWeight;
		private decimal? _ShippedWeight;
		private int? _BuildingStatus;
		private bool?  _IsOutSourced;
		private string _ProcessingStatus;
		private string _RevisionStatus;
		private int? _IdenticalToBdgId;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public BUILDING()
        {
		 _Id = null;
		 _JobCode = null;
		 _JobRev = null;
		 _BuildingNumber = null;
		 _BuildingCode = null;
		 _BuildingDetails = null;
		 _SiteInfo = null;
		 _Quantity = null;
		 _BuildingRevision = null;
		 _EstimatedWeight = null;
		 _BOMWeight = null;
		 _ShippedWeight = null;
		 _BuildingStatus = null;
		 _IsOutSourced = false;
		 _ProcessingStatus = null;
		 _RevisionStatus = null;
		 _IdenticalToBdgId = null;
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

        public int?  JOBREV
        {
            get
            {
                return _JobRev;
            }
            set
            {
                
                if ( value != _JobRev)
                {
                    _JobRev = value;
                    NotifyPropertyChanged("JOBREV");

                }
            }
        }        

        public int?  BUILDINGNUMBER
        {
            get
            {
                return _BuildingNumber;
            }
            set
            {
                
                if ( value != _BuildingNumber)
                {
                    _BuildingNumber = value;
                    NotifyPropertyChanged("BUILDINGNUMBER");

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

        public string  BUILDINGDETAILS
        {
            get
            {
                return _BuildingDetails;
            }
            set
            {
                
                if ( value != _BuildingDetails)
                {
                    _BuildingDetails = value;
                    NotifyPropertyChanged("BUILDINGDETAILS");

                }
            }
        }        

        public string  SITEINFO
        {
            get
            {
                return _SiteInfo;
            }
            set
            {
                
                if ( value != _SiteInfo)
                {
                    _SiteInfo = value;
                    NotifyPropertyChanged("SITEINFO");

                }
            }
        }        

        public int?  QUANTITY
        {
            get
            {
                return _Quantity;
            }
            set
            {
                
                if ( value != _Quantity)
                {
                    _Quantity = value;
                    NotifyPropertyChanged("QUANTITY");

                }
            }
        }        

        public int?  BUILDINGREVISION
        {
            get
            {
                return _BuildingRevision;
            }
            set
            {
                
                if ( value != _BuildingRevision)
                {
                    _BuildingRevision = value;
                    NotifyPropertyChanged("BUILDINGREVISION");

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

        public int?  BUILDINGSTATUS
        {
            get
            {
                return _BuildingStatus;
            }
            set
            {
                
                if ( value != _BuildingStatus)
                {
                    _BuildingStatus = value;
                    NotifyPropertyChanged("BUILDINGSTATUS");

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

        public int?  IDENTICALTOBDGID
        {
            get
            {
                return _IdenticalToBdgId;
            }
            set
            {
                
                if ( value != _IdenticalToBdgId)
                {
                    _IdenticalToBdgId = value;
                    NotifyPropertyChanged("IDENTICALTOBDGID");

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




