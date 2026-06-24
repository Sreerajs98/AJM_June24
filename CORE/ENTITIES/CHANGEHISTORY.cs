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
    public partial class CHANGEHISTORY : BASEENTITY
    {       
		private int? _Id;
		private int? _PriorStateId;
		private int? _NewStateId;
		private DateTime? _StateChangeDate;
		private int? _RequestorId;
		private int? _WorkflowId;
		private string _Remarks;
		private string _SourceType;
		private string _SourceCode;
		private int? _SourceRev;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public CHANGEHISTORY()
        {
		 _Id = null;
		 _PriorStateId = null;
		 _NewStateId = null;
		 _StateChangeDate = null;
		 _RequestorId = null;
		 _WorkflowId = null;
		 _Remarks = null;
		 _SourceType = null;
		 _SourceCode = null;
		 _SourceRev = null;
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

        public int?  PRIORSTATEID
        {
            get
            {
                return _PriorStateId;
            }
            set
            {
                
                if ( value != _PriorStateId)
                {
                    _PriorStateId = value;
                    NotifyPropertyChanged("PRIORSTATEID");

                }
            }
        }        

        public int?  NEWSTATEID
        {
            get
            {
                return _NewStateId;
            }
            set
            {
                
                if ( value != _NewStateId)
                {
                    _NewStateId = value;
                    NotifyPropertyChanged("NEWSTATEID");

                }
            }
        }        

        public DateTime?  STATECHANGEDATE
        {
            get
            {
                return _StateChangeDate;
            }
            set
            {
                
                if ( value != _StateChangeDate)
                {
                    _StateChangeDate = value;
                    NotifyPropertyChanged("STATECHANGEDATE");

                }
            }
        }        

        public int?  REQUESTORID
        {
            get
            {
                return _RequestorId;
            }
            set
            {
                
                if ( value != _RequestorId)
                {
                    _RequestorId = value;
                    NotifyPropertyChanged("REQUESTORID");

                }
            }
        }        

        public int?  WORKFLOWID
        {
            get
            {
                return _WorkflowId;
            }
            set
            {
                
                if ( value != _WorkflowId)
                {
                    _WorkflowId = value;
                    NotifyPropertyChanged("WORKFLOWID");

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

        public string  SOURCETYPE
        {
            get
            {
                return _SourceType;
            }
            set
            {
                
                if ( value != _SourceType)
                {
                    _SourceType = value;
                    NotifyPropertyChanged("SOURCETYPE");

                }
            }
        }        

        public string  SOURCECODE
        {
            get
            {
                return _SourceCode;
            }
            set
            {
                
                if ( value != _SourceCode)
                {
                    _SourceCode = value;
                    NotifyPropertyChanged("SOURCECODE");

                }
            }
        }        

        public int?  SOURCEREV
        {
            get
            {
                return _SourceRev;
            }
            set
            {
                
                if ( value != _SourceRev)
                {
                    _SourceRev = value;
                    NotifyPropertyChanged("SOURCEREV");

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




