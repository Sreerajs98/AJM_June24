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
    public partial class PHASEENGINFO : BASEENTITY
    {       
		private int? _Id;
		private DateTime? _SPDSchStartDate;
		private DateTime? _SPDActRelDate;
		private decimal? _BOMWeight;
		private string _PhaseEngNotes;
		private string _PhaseCode;
		private int? _PhaseEngRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public PHASEENGINFO()
        {
		 _Id = null;
		 _SPDSchStartDate = null;
		 _SPDActRelDate = null;
		 _BOMWeight = null;
		 _PhaseEngNotes = null;
		 _PhaseCode = null;
		 _PhaseEngRev = null;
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

        public DateTime?  SPD_SCHSTARTDATE
        {
            get
            {
                return _SPDSchStartDate;
            }
            set
            {
                
                if ( value != _SPDSchStartDate)
                {
                    _SPDSchStartDate = value;
                    NotifyPropertyChanged("SPD_SCHSTARTDATE");

                }
            }
        }        

        public DateTime?  SPD_ACTRELDATE
        {
            get
            {
                return _SPDActRelDate;
            }
            set
            {
                
                if ( value != _SPDActRelDate)
                {
                    _SPDActRelDate = value;
                    NotifyPropertyChanged("SPD_ACTRELDATE");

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

        public string  PHASEENGNOTES
        {
            get
            {
                return _PhaseEngNotes;
            }
            set
            {
                
                if ( value != _PhaseEngNotes)
                {
                    _PhaseEngNotes = value;
                    NotifyPropertyChanged("PHASEENGNOTES");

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

        public int?  PHASEENGREV
        {
            get
            {
                return _PhaseEngRev;
            }
            set
            {
                
                if ( value != _PhaseEngRev)
                {
                    _PhaseEngRev = value;
                    NotifyPropertyChanged("PHASEENGREV");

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




