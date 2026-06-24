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
    public partial class PAYMENTTERM : BASEENTITY
    {       
		private int? _Id;
		private string _MileStone;
		private int? _PaymentModeId;
		private string _Description;
		private decimal? _PaymentPercentage;
		private decimal? _PaymentValue;
		private string _JobCode;
		private int? _JobRevision;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private List<LETTEROFCREDIT>  _embededLetterofCreditPaymentTerm;

        public PAYMENTTERM()
        {
		 _Id = null;
		 _MileStone = null;
		 _PaymentModeId = null;
		 _Description = null;
		 _PaymentPercentage = null;
		 _PaymentValue = null;
		 _JobCode = null;
		 _JobRevision = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _embededLetterofCreditPaymentTerm = new List<LETTEROFCREDIT>(); 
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

        public string  MILESTONE
        {
            get
            {
                return _MileStone;
            }
            set
            {
                
                if ( value != _MileStone)
                {
                    _MileStone = value;
                    NotifyPropertyChanged("MILESTONE");

                }
            }
        }        

        public int?  PAYMENTMODEID
        {
            get
            {
                return _PaymentModeId;
            }
            set
            {
                
                if ( value != _PaymentModeId)
                {
                    _PaymentModeId = value;
                    NotifyPropertyChanged("PAYMENTMODEID");

                }
            }
        }        

        public string  DESCRIPTION
        {
            get
            {
                return _Description;
            }
            set
            {
                
                if ( value != _Description)
                {
                    _Description = value;
                    NotifyPropertyChanged("DESCRIPTION");

                }
            }
        }        

        public decimal?  PAYMENTPERCENTAGE
        {
            get
            {
                return _PaymentPercentage;
            }
            set
            {
                
                if ( value != _PaymentPercentage)
                {
                    _PaymentPercentage = value;
                    NotifyPropertyChanged("PAYMENTPERCENTAGE");

                }
            }
        }        

        public decimal?  PAYMENTVALUE
        {
            get
            {
                return _PaymentValue;
            }
            set
            {
                
                if ( value != _PaymentValue)
                {
                    _PaymentValue = value;
                    NotifyPropertyChanged("PAYMENTVALUE");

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

		public List<LETTEROFCREDIT>  INNER_LETTEROFCREDITPAYMENTTERM
		{
			get
			{
				 _embededLetterofCreditPaymentTerm.Clear();
				 _embededLetterofCreditPaymentTerm.AddRange(LETTEROFCREDIT_DAL.Singleton_Instance.SelectByFK_PaymentTermId(ID));
				 return _embededLetterofCreditPaymentTerm;
			}
			set
			{
				if (!value.Equals( _embededLetterofCreditPaymentTerm))
				{
					 _embededLetterofCreditPaymentTerm = value;
				}
			}
		}
    }
}




