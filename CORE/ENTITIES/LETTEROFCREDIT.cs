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
    public partial class LETTEROFCREDIT : BASEENTITY
    {       
		private int? _Id;
		private string _LCNumber;
		private DateTime? _ReceivedDate;
		private DateTime? _AmendedDate;
		private DateTime? _LastShipmentDate;
		private DateTime? _LCExpiryDate;
		private string _ChargesTobeBornedBy;
		private string _Remarks;
		private string _JobCode;
		private int? _JobRevision;
		private int? _PaymentTermId;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private PAYMENTTERM _embededPaymentTerm;

        public LETTEROFCREDIT()
        {
		 _Id = null;
		 _LCNumber = null;
		 _ReceivedDate = null;
		 _AmendedDate = null;
		 _LastShipmentDate = null;
		 _LCExpiryDate = null;
		 _ChargesTobeBornedBy = null;
		 _Remarks = null;
		 _JobCode = null;
		 _JobRevision = null;
		 _PaymentTermId = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _embededPaymentTerm = new PAYMENTTERM(); 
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

        public string  LC_NUMBER
        {
            get
            {
                return _LCNumber;
            }
            set
            {
                
                if ( value != _LCNumber)
                {
                    _LCNumber = value;
                    NotifyPropertyChanged("LC_NUMBER");

                }
            }
        }        

        public DateTime?  RECEIVEDDATE
        {
            get
            {
                return _ReceivedDate;
            }
            set
            {
                
                if ( value != _ReceivedDate)
                {
                    _ReceivedDate = value;
                    NotifyPropertyChanged("RECEIVEDDATE");

                }
            }
        }        

        public DateTime?  AMENDEDDATE
        {
            get
            {
                return _AmendedDate;
            }
            set
            {
                
                if ( value != _AmendedDate)
                {
                    _AmendedDate = value;
                    NotifyPropertyChanged("AMENDEDDATE");

                }
            }
        }        

        public DateTime?  LASTSHIPMENTDATE
        {
            get
            {
                return _LastShipmentDate;
            }
            set
            {
                
                if ( value != _LastShipmentDate)
                {
                    _LastShipmentDate = value;
                    NotifyPropertyChanged("LASTSHIPMENTDATE");

                }
            }
        }        

        public DateTime?  LCEXPIRYDATE
        {
            get
            {
                return _LCExpiryDate;
            }
            set
            {
                
                if ( value != _LCExpiryDate)
                {
                    _LCExpiryDate = value;
                    NotifyPropertyChanged("LCEXPIRYDATE");

                }
            }
        }        

        public string  CHARGESTOBEBORNEDBY
        {
            get
            {
                return _ChargesTobeBornedBy;
            }
            set
            {
                
                if ( value != _ChargesTobeBornedBy)
                {
                    _ChargesTobeBornedBy = value;
                    NotifyPropertyChanged("CHARGESTOBEBORNEDBY");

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

        public int?  PAYMENTTERMID
        {
            get
            {
                return _PaymentTermId;
            }
            set
            {
                
                if ( value != _PaymentTermId)
                {
                    _PaymentTermId = value;
                    NotifyPropertyChanged("PAYMENTTERMID");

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

		public PAYMENTTERM INNER_PAYMENTTERM
		{
			get
			{
				if(PAYMENTTERMID != null )
					  _embededPaymentTerm=PAYMENTTERM_DAL.Singleton_Instance.SelectBy_PK(PAYMENTTERMID);
				return  _embededPaymentTerm;
			}
			set
			{
				if (!value.Equals( _embededPaymentTerm))
				{
					 _embededPaymentTerm = value;
				}
			}
		}
    }
}




