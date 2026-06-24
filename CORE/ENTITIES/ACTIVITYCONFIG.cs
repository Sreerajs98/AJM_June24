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
    public partial class ACTIVITYCONFIG : BASEENTITY
    {       
		private int? _Id;
		private int? _ActivityId;
		private int? _ActivityActionId;
		private int? _SourceDesiredStatus;
		private string _Remarks;
		private int? _SortOrder;
		private string _SourceType;
		private string _Department;
		private bool?  _IsActive;

        public ACTIVITYCONFIG()
        {
		 _Id = null;
		 _ActivityId = null;
		 _ActivityActionId = null;
		 _SourceDesiredStatus = null;
		 _Remarks = null;
		 _SortOrder = null;
		 _SourceType = null;
		 _Department = null;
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

        public int?  ACTIVITYID
        {
            get
            {
                return _ActivityId;
            }
            set
            {
                
                if ( value != _ActivityId)
                {
                    _ActivityId = value;
                    NotifyPropertyChanged("ACTIVITYID");

                }
            }
        }        

        public int?  ACTIVITYACTIONID
        {
            get
            {
                return _ActivityActionId;
            }
            set
            {
                
                if ( value != _ActivityActionId)
                {
                    _ActivityActionId = value;
                    NotifyPropertyChanged("ACTIVITYACTIONID");

                }
            }
        }        

        public int?  SOURCEDESIREDSTATUS
        {
            get
            {
                return _SourceDesiredStatus;
            }
            set
            {
                
                if ( value != _SourceDesiredStatus)
                {
                    _SourceDesiredStatus = value;
                    NotifyPropertyChanged("SOURCEDESIREDSTATUS");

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

        public int?  SORTORDER
        {
            get
            {
                return _SortOrder;
            }
            set
            {
                
                if ( value != _SortOrder)
                {
                    _SortOrder = value;
                    NotifyPropertyChanged("SORTORDER");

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

        public string  DEPARTMENT
        {
            get
            {
                return _Department;
            }
            set
            {
                
                if ( value != _Department)
                {
                    _Department = value;
                    NotifyPropertyChanged("DEPARTMENT");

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




