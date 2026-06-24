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
    public partial class PHASESHPINFO : BASEENTITY
    {       
		private int? _Id;
		private DateTime? _SHPSchStartDate;
		private DateTime? _SHPActualStartDate;
		private DateTime? _SHPSchCompDate;
		private DateTime? _SHPActualCompDate;
		private decimal? _ShippedWeight;
		private string _PhaseShpNotes;
		private string _PhaseCode;
		private int? _PhaseShpRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public PHASESHPINFO()
        {
		 _Id = null;
		 _SHPSchStartDate = null;
		 _SHPActualStartDate = null;
		 _SHPSchCompDate = null;
		 _SHPActualCompDate = null;
		 _ShippedWeight = null;
		 _PhaseShpNotes = null;
		 _PhaseCode = null;
		 _PhaseShpRev = null;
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

        public DateTime?  SHP_SCHSTARTDATE
        {
            get
            {
                return _SHPSchStartDate;
            }
            set
            {
                
                if ( value != _SHPSchStartDate)
                {
                    _SHPSchStartDate = value;
                    NotifyPropertyChanged("SHP_SCHSTARTDATE");

                }
            }
        }        

        public DateTime?  SHP_ACTUALSTARTDATE
        {
            get
            {
                return _SHPActualStartDate;
            }
            set
            {
                
                if ( value != _SHPActualStartDate)
                {
                    _SHPActualStartDate = value;
                    NotifyPropertyChanged("SHP_ACTUALSTARTDATE");

                }
            }
        }        

        public DateTime?  SHP_SCHCOMPDATE
        {
            get
            {
                return _SHPSchCompDate;
            }
            set
            {
                
                if ( value != _SHPSchCompDate)
                {
                    _SHPSchCompDate = value;
                    NotifyPropertyChanged("SHP_SCHCOMPDATE");

                }
            }
        }        

        public DateTime?  SHP_ACTUALCOMPDATE
        {
            get
            {
                return _SHPActualCompDate;
            }
            set
            {
                
                if ( value != _SHPActualCompDate)
                {
                    _SHPActualCompDate = value;
                    NotifyPropertyChanged("SHP_ACTUALCOMPDATE");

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

        public string  PHASESHPNOTES
        {
            get
            {
                return _PhaseShpNotes;
            }
            set
            {
                
                if ( value != _PhaseShpNotes)
                {
                    _PhaseShpNotes = value;
                    NotifyPropertyChanged("PHASESHPNOTES");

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

        public int?  PHASESHPREV
        {
            get
            {
                return _PhaseShpRev;
            }
            set
            {
                
                if ( value != _PhaseShpRev)
                {
                    _PhaseShpRev = value;
                    NotifyPropertyChanged("PHASESHPREV");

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




