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
    public partial class JOBENGINFO : BASEENTITY
    {       
		private int? _Id;
		private int? _ApprovalEngGroupId;
		private int? _DetailingEngGroupId;
		private DateTime? _APDSchStartDate;
		private DateTime? _APDActRelDate;
		private DateTime? _ERDSchStartDate;
		private DateTime? _ERDActRelDate;
		private string _JobEngNotes;
		private string _JobCode;
		private int? _JobEngRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public JOBENGINFO()
        {
		 _Id = null;
		 _ApprovalEngGroupId = null;
		 _DetailingEngGroupId = null;
		 _APDSchStartDate = null;
		 _APDActRelDate = null;
		 _ERDSchStartDate = null;
		 _ERDActRelDate = null;
		 _JobEngNotes = null;
		 _JobCode = null;
		 _JobEngRev = null;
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

        public int?  APPROVALENGGROUPID
        {
            get
            {
                return _ApprovalEngGroupId;
            }
            set
            {
                
                if ( value != _ApprovalEngGroupId)
                {
                    _ApprovalEngGroupId = value;
                    NotifyPropertyChanged("APPROVALENGGROUPID");

                }
            }
        }        

        public int?  DETAILINGENGGROUPID
        {
            get
            {
                return _DetailingEngGroupId;
            }
            set
            {
                
                if ( value != _DetailingEngGroupId)
                {
                    _DetailingEngGroupId = value;
                    NotifyPropertyChanged("DETAILINGENGGROUPID");

                }
            }
        }        

        public DateTime?  APD_SCHSTARTDATE
        {
            get
            {
                return _APDSchStartDate;
            }
            set
            {
                
                if ( value != _APDSchStartDate)
                {
                    _APDSchStartDate = value;
                    NotifyPropertyChanged("APD_SCHSTARTDATE");

                }
            }
        }        

        public DateTime?  APD_ACTRELDATE
        {
            get
            {
                return _APDActRelDate;
            }
            set
            {
                
                if ( value != _APDActRelDate)
                {
                    _APDActRelDate = value;
                    NotifyPropertyChanged("APD_ACTRELDATE");

                }
            }
        }        

        public DateTime?  ERD_SCHSTARTDATE
        {
            get
            {
                return _ERDSchStartDate;
            }
            set
            {
                
                if ( value != _ERDSchStartDate)
                {
                    _ERDSchStartDate = value;
                    NotifyPropertyChanged("ERD_SCHSTARTDATE");

                }
            }
        }        

        public DateTime?  ERD_ACTRELDATE
        {
            get
            {
                return _ERDActRelDate;
            }
            set
            {
                
                if ( value != _ERDActRelDate)
                {
                    _ERDActRelDate = value;
                    NotifyPropertyChanged("ERD_ACTRELDATE");

                }
            }
        }        

        public string  JOBENGNOTES
        {
            get
            {
                return _JobEngNotes;
            }
            set
            {
                
                if ( value != _JobEngNotes)
                {
                    _JobEngNotes = value;
                    NotifyPropertyChanged("JOBENGNOTES");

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

        public int?  JOBENGREV
        {
            get
            {
                return _JobEngRev;
            }
            set
            {
                
                if ( value != _JobEngRev)
                {
                    _JobEngRev = value;
                    NotifyPropertyChanged("JOBENGREV");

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




