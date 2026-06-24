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
    public partial class PHASEFININFO : BASEENTITY
    {       
		private int? _Id;
		private DateTime? _PCRequestedDate;
		private DateTime? _PCGivenDate;
		private DateTime? _SCRequestedDate;
		private DateTime? _SCGivenDate;
		private DateTime? _LastShipDate;
		private string _PhaseFinNotes;
		private string _PhaseCode;
		private int? _PhaseFinRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public PHASEFININFO()
        {
		 _Id = null;
		 _PCRequestedDate = null;
		 _PCGivenDate = null;
		 _SCRequestedDate = null;
		 _SCGivenDate = null;
		 _LastShipDate = null;
		 _PhaseFinNotes = null;
		 _PhaseCode = null;
		 _PhaseFinRev = null;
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

        public DateTime?  PC_REQUESTEDDATE
        {
            get
            {
                return _PCRequestedDate;
            }
            set
            {
                
                if ( value != _PCRequestedDate)
                {
                    _PCRequestedDate = value;
                    NotifyPropertyChanged("PC_REQUESTEDDATE");

                }
            }
        }        

        public DateTime?  PC_GIVENDATE
        {
            get
            {
                return _PCGivenDate;
            }
            set
            {
                
                if ( value != _PCGivenDate)
                {
                    _PCGivenDate = value;
                    NotifyPropertyChanged("PC_GIVENDATE");

                }
            }
        }        

        public DateTime?  SC_REQUESTEDDATE
        {
            get
            {
                return _SCRequestedDate;
            }
            set
            {
                
                if ( value != _SCRequestedDate)
                {
                    _SCRequestedDate = value;
                    NotifyPropertyChanged("SC_REQUESTEDDATE");

                }
            }
        }        

        public DateTime?  SC_GIVENDATE
        {
            get
            {
                return _SCGivenDate;
            }
            set
            {
                
                if ( value != _SCGivenDate)
                {
                    _SCGivenDate = value;
                    NotifyPropertyChanged("SC_GIVENDATE");

                }
            }
        }        

        public DateTime?  LASTSHIPDATE
        {
            get
            {
                return _LastShipDate;
            }
            set
            {
                
                if ( value != _LastShipDate)
                {
                    _LastShipDate = value;
                    NotifyPropertyChanged("LASTSHIPDATE");

                }
            }
        }        

        public string  PHASEFINNOTES
        {
            get
            {
                return _PhaseFinNotes;
            }
            set
            {
                
                if ( value != _PhaseFinNotes)
                {
                    _PhaseFinNotes = value;
                    NotifyPropertyChanged("PHASEFINNOTES");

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

        public int?  PHASEFINREV
        {
            get
            {
                return _PhaseFinRev;
            }
            set
            {
                
                if ( value != _PhaseFinRev)
                {
                    _PhaseFinRev = value;
                    NotifyPropertyChanged("PHASEFINREV");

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




