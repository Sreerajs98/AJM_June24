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
    public partial class JOBNORESERVATION : BASEENTITY
    {       
		private int? _Id;
		private string _PrefixChar;
		private int? _JobNumber;
		private string _ReservedBy;
		private DateTime? _ReservationDate;
		private string _ConvertedToJobBy;
		private DateTime? _ConversionDate;
		private bool?  _IsConvertedToJob;
		private string _Remarks;

        public JOBNORESERVATION()
        {
		 _Id = null;
		 _PrefixChar = null;
		 _JobNumber = null;
		 _ReservedBy = null;
		 _ReservationDate = null;
		 _ConvertedToJobBy = null;
		 _ConversionDate = null;
		 _IsConvertedToJob = false;
		 _Remarks = null;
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

        public string  PREFIXCHAR
        {
            get
            {
                return _PrefixChar;
            }
            set
            {
                
                if ( value != _PrefixChar)
                {
                    _PrefixChar = value;
                    NotifyPropertyChanged("PREFIXCHAR");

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

        public string  RESERVEDBY
        {
            get
            {
                return _ReservedBy;
            }
            set
            {
                
                if ( value != _ReservedBy)
                {
                    _ReservedBy = value;
                    NotifyPropertyChanged("RESERVEDBY");

                }
            }
        }        

        public DateTime?  RESERVATIONDATE
        {
            get
            {
                return _ReservationDate;
            }
            set
            {
                
                if ( value != _ReservationDate)
                {
                    _ReservationDate = value;
                    NotifyPropertyChanged("RESERVATIONDATE");

                }
            }
        }        

        public string  CONVERTEDTOJOBBY
        {
            get
            {
                return _ConvertedToJobBy;
            }
            set
            {
                
                if ( value != _ConvertedToJobBy)
                {
                    _ConvertedToJobBy = value;
                    NotifyPropertyChanged("CONVERTEDTOJOBBY");

                }
            }
        }        

        public DateTime?  CONVERSIONDATE
        {
            get
            {
                return _ConversionDate;
            }
            set
            {
                
                if ( value != _ConversionDate)
                {
                    _ConversionDate = value;
                    NotifyPropertyChanged("CONVERSIONDATE");

                }
            }
        }        

        public bool?  ISCONVERTEDTOJOB
        {
            get
            {
                return _IsConvertedToJob;
            }
            set
            {
                
                if ( value != _IsConvertedToJob)
                {
                    _IsConvertedToJob = value;
                    NotifyPropertyChanged("ISCONVERTEDTOJOB");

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

    }
}




