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
    public partial class PAYMENT : BASEENTITY
    {       
		private int? _Id;
		private DateTime? _TransactionDate;
		private string _CurrencyCode;
		private decimal? _CurrencyRate;
		private decimal? _TransactionAmount;
		private decimal? _FunctionalAmount;
		private string _PurchaseOrderRef;
		private string _InvoiceRef;
		private string _PaymentNotes;
		private int? _SubContractorId;
		private string _PhaseCode;
		private int? _PhasePaymentRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public PAYMENT()
        {
		 _Id = null;
		 _TransactionDate = null;
		 _CurrencyCode = null;
		 _CurrencyRate = null;
		 _TransactionAmount = null;
		 _FunctionalAmount = null;
		 _PurchaseOrderRef = null;
		 _InvoiceRef = null;
		 _PaymentNotes = null;
		 _SubContractorId = null;
		 _PhaseCode = null;
		 _PhasePaymentRev = null;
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

        public DateTime?  TRANSACTIONDATE
        {
            get
            {
                return _TransactionDate;
            }
            set
            {
                
                if ( value != _TransactionDate)
                {
                    _TransactionDate = value;
                    NotifyPropertyChanged("TRANSACTIONDATE");

                }
            }
        }        

        public string  CURRENCYCODE
        {
            get
            {
                return _CurrencyCode;
            }
            set
            {
                
                if ( value != _CurrencyCode)
                {
                    _CurrencyCode = value;
                    NotifyPropertyChanged("CURRENCYCODE");

                }
            }
        }        

        public decimal?  CURRENCYRATE
        {
            get
            {
                return _CurrencyRate;
            }
            set
            {
                
                if ( value != _CurrencyRate)
                {
                    _CurrencyRate = value;
                    NotifyPropertyChanged("CURRENCYRATE");

                }
            }
        }        

        public decimal?  TRANSACTIONAMOUNT
        {
            get
            {
                return _TransactionAmount;
            }
            set
            {
                
                if ( value != _TransactionAmount)
                {
                    _TransactionAmount = value;
                    NotifyPropertyChanged("TRANSACTIONAMOUNT");

                }
            }
        }        

        public decimal?  FUNCTIONALAMOUNT
        {
            get
            {
                return _FunctionalAmount;
            }
            set
            {
                
                if ( value != _FunctionalAmount)
                {
                    _FunctionalAmount = value;
                    NotifyPropertyChanged("FUNCTIONALAMOUNT");

                }
            }
        }        

        public string  PURCHASEORDER_REF
        {
            get
            {
                return _PurchaseOrderRef;
            }
            set
            {
                
                if ( value != _PurchaseOrderRef)
                {
                    _PurchaseOrderRef = value;
                    NotifyPropertyChanged("PURCHASEORDER_REF");

                }
            }
        }        

        public string  INVOICE_REF
        {
            get
            {
                return _InvoiceRef;
            }
            set
            {
                
                if ( value != _InvoiceRef)
                {
                    _InvoiceRef = value;
                    NotifyPropertyChanged("INVOICE_REF");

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

        public int?  PHASEPAYMENTREV
        {
            get
            {
                return _PhasePaymentRev;
            }
            set
            {
                
                if ( value != _PhasePaymentRev)
                {
                    _PhasePaymentRev = value;
                    NotifyPropertyChanged("PHASEPAYMENTREV");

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




