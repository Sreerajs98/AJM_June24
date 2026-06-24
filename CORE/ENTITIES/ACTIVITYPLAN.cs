/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 2/13/2026 1:25:01 PM
--------------------------------------------------*/
using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class ACTIVITYPLAN : BASEENTITY
    {       
		private int? _Id;
		private string _SourceType;
		private string _SourceCode;
		private int? _SourceRev;
		private int? _BRFRevNo;
		private int? _ActivityId;
		private int? _ActivityActionId;
		private DateTime? _ActionDate;
		private string _InitiatingDept;
		private int? _TargetStatusId;
		private string _Remarks;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private List<STATUSTRACKING>  _embededStatusTrackingActivityPlan;

        public ACTIVITYPLAN()
        {
		 _Id = null;
		 _SourceType = null;
		 _SourceCode = null;
		 _SourceRev = null;
		 _BRFRevNo = null;
		 _ActivityId = null;
		 _ActivityActionId = null;
		 _ActionDate = null;
		 _InitiatingDept = null;
		 _TargetStatusId = null;
		 _Remarks = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _embededStatusTrackingActivityPlan = new List<STATUSTRACKING>(); 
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

        public int?  BRF_REVNO
        {
            get
            {
                return _BRFRevNo;
            }
            set
            {
                
                if ( value != _BRFRevNo)
                {
                    _BRFRevNo = value;
                    NotifyPropertyChanged("BRF_REVNO");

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

        public DateTime?  ACTIONDATE
        {
            get
            {
                return _ActionDate;
            }
            set
            {
                
                if ( value != _ActionDate)
                {
                    _ActionDate = value;
                    NotifyPropertyChanged("ACTIONDATE");

                }
            }
        }        

        public string  INITIATINGDEPT
        {
            get
            {
                return _InitiatingDept;
            }
            set
            {
                
                if ( value != _InitiatingDept)
                {
                    _InitiatingDept = value;
                    NotifyPropertyChanged("INITIATINGDEPT");

                }
            }
        }        

        public int?  TARGETSTATUSID
        {
            get
            {
                return _TargetStatusId;
            }
            set
            {
                
                if ( value != _TargetStatusId)
                {
                    _TargetStatusId = value;
                    NotifyPropertyChanged("TARGETSTATUSID");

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

		public List<STATUSTRACKING>  INNER_STATUSTRACKINGACTIVITYPLAN
		{
			get
			{
				 _embededStatusTrackingActivityPlan.Clear();
				 _embededStatusTrackingActivityPlan.AddRange(STATUSTRACKING_DAL.Singleton_Instance.SelectByFK_ActivityPlanId(ID));
				 return _embededStatusTrackingActivityPlan;
			}
			set
			{
				if (!value.Equals( _embededStatusTrackingActivityPlan))
				{
					 _embededStatusTrackingActivityPlan = value;
				}
			}
		}
    }
}




