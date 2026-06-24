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
    public partial class STATUSTRACKING : BASEENTITY
    {       
		private int? _Id;
		private string _PhaseCode;
		private int? _PhaseRev;
		private int? _BrfRev;
		private int? _StatusConfigId;
		private string _ActivityStatusCode;
		private DateTime? _ActionDate;
		private string _CreatedBy;
		private DateTime? _CreatedDate;
		private string _UpdatedBy;
		private DateTime? _UpdatedDate;
		private int? _ActivityPlanId;
		private bool?  _IsActive;
		private ACTIVITYPLAN _embededActivityPlan;

        public STATUSTRACKING()
        {
		 _Id = null;
		 _PhaseCode = null;
		 _PhaseRev = null;
		 _BrfRev = null;
		 _StatusConfigId = null;
		 _ActivityStatusCode = null;
		 _ActionDate = null;
		 _CreatedBy = null;
		 _CreatedDate = null;
		 _UpdatedBy = null;
		 _UpdatedDate = null;
		 _ActivityPlanId = null;
		 _IsActive = false;
		 _embededActivityPlan = new ACTIVITYPLAN(); 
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

        public int?  PHASEREV
        {
            get
            {
                return _PhaseRev;
            }
            set
            {
                
                if ( value != _PhaseRev)
                {
                    _PhaseRev = value;
                    NotifyPropertyChanged("PHASEREV");

                }
            }
        }        

        public int?  BRFREV
        {
            get
            {
                return _BrfRev;
            }
            set
            {
                
                if ( value != _BrfRev)
                {
                    _BrfRev = value;
                    NotifyPropertyChanged("BRFREV");

                }
            }
        }        

        public int?  STATUSCONFIGID
        {
            get
            {
                return _StatusConfigId;
            }
            set
            {
                
                if ( value != _StatusConfigId)
                {
                    _StatusConfigId = value;
                    NotifyPropertyChanged("STATUSCONFIGID");

                }
            }
        }        

        public string  ACTIVITYSTATUSCODE
        {
            get
            {
                return _ActivityStatusCode;
            }
            set
            {
                
                if ( value != _ActivityStatusCode)
                {
                    _ActivityStatusCode = value;
                    NotifyPropertyChanged("ACTIVITYSTATUSCODE");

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

        public int?  ACTIVITYPLANID
        {
            get
            {
                return _ActivityPlanId;
            }
            set
            {
                
                if ( value != _ActivityPlanId)
                {
                    _ActivityPlanId = value;
                    NotifyPropertyChanged("ACTIVITYPLANID");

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

		public ACTIVITYPLAN INNER_ACTIVITYPLAN
		{
			get
			{
				if(ACTIVITYPLANID != null )
					  _embededActivityPlan=ACTIVITYPLAN_DAL.Singleton_Instance.SelectBy_PK(ACTIVITYPLANID);
				return  _embededActivityPlan;
			}
			set
			{
				if (!value.Equals( _embededActivityPlan))
				{
					 _embededActivityPlan = value;
				}
			}
		}
    }
}




