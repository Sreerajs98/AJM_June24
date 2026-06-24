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
    public partial class PHASEPPDINFO : BASEENTITY
    {       
		private int? _Id;
		private DateTime? _FABSchStartDate;
		private DateTime? _FABActRelDate;
		private DateTime? _FABCompSchDate;
		private DateTime? _FABCompActDate;
		private string _FabVarianceReason;
		private string _PhasePPDNotes;
		private string _PhaseCode;
		private int? _PhasePPDRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public PHASEPPDINFO()
        {
		 _Id = null;
		 _FABSchStartDate = null;
		 _FABActRelDate = null;
		 _FABCompSchDate = null;
		 _FABCompActDate = null;
		 _FabVarianceReason = null;
		 _PhasePPDNotes = null;
		 _PhaseCode = null;
		 _PhasePPDRev = null;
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

        public DateTime?  FAB_SCHSTARTDATE
        {
            get
            {
                return _FABSchStartDate;
            }
            set
            {
                
                if ( value != _FABSchStartDate)
                {
                    _FABSchStartDate = value;
                    NotifyPropertyChanged("FAB_SCHSTARTDATE");

                }
            }
        }        

        public DateTime?  FAB_ACTRELDATE
        {
            get
            {
                return _FABActRelDate;
            }
            set
            {
                
                if ( value != _FABActRelDate)
                {
                    _FABActRelDate = value;
                    NotifyPropertyChanged("FAB_ACTRELDATE");

                }
            }
        }        

        public DateTime?  FAB_COMPSCHDATE
        {
            get
            {
                return _FABCompSchDate;
            }
            set
            {
                
                if ( value != _FABCompSchDate)
                {
                    _FABCompSchDate = value;
                    NotifyPropertyChanged("FAB_COMPSCHDATE");

                }
            }
        }        

        public DateTime?  FAB_COMPACTDATE
        {
            get
            {
                return _FABCompActDate;
            }
            set
            {
                
                if ( value != _FABCompActDate)
                {
                    _FABCompActDate = value;
                    NotifyPropertyChanged("FAB_COMPACTDATE");

                }
            }
        }        

        public string  FABVARIANCEREASON
        {
            get
            {
                return _FabVarianceReason;
            }
            set
            {
                
                if ( value != _FabVarianceReason)
                {
                    _FabVarianceReason = value;
                    NotifyPropertyChanged("FABVARIANCEREASON");

                }
            }
        }        

        public string  PHASEPPDNOTES
        {
            get
            {
                return _PhasePPDNotes;
            }
            set
            {
                
                if ( value != _PhasePPDNotes)
                {
                    _PhasePPDNotes = value;
                    NotifyPropertyChanged("PHASEPPDNOTES");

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

        public int?  PHASEPPDREV
        {
            get
            {
                return _PhasePPDRev;
            }
            set
            {
                
                if ( value != _PhasePPDRev)
                {
                    _PhasePPDRev = value;
                    NotifyPropertyChanged("PHASEPPDREV");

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




