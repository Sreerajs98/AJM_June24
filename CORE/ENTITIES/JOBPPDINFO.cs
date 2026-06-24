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
    public partial class JOBPPDINFO : BASEENTITY
    {       
		private int? _Id;
		private string _JobPPDNotes;
		private string _JobCode;
		private int? _JobPPDRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public JOBPPDINFO()
        {
		 _Id = null;
		 _JobPPDNotes = null;
		 _JobCode = null;
		 _JobPPDRev = null;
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

        public string  JOBPPDNOTES
        {
            get
            {
                return _JobPPDNotes;
            }
            set
            {
                
                if ( value != _JobPPDNotes)
                {
                    _JobPPDNotes = value;
                    NotifyPropertyChanged("JOBPPDNOTES");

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

        public int?  JOBPPDREV
        {
            get
            {
                return _JobPPDRev;
            }
            set
            {
                
                if ( value != _JobPPDRev)
                {
                    _JobPPDRev = value;
                    NotifyPropertyChanged("JOBPPDREV");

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




