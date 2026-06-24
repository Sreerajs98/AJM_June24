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
    public partial class EMAILGROUP : BASEENTITY
    {       
		private int? _Id;
		private string _EmailGroupName;
		private string _EmailTemplate;
		private string _GroupNotes;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;
		private List<EMAILGROUPPARTICIPANT>  _embededEmailGroupParticipantEmailGroup;
		private List<STATUSCONFIG>  _embededStatusConfigEmailGroup;

        public EMAILGROUP()
        {
		 _Id = null;
		 _EmailGroupName = null;
		 _EmailTemplate = null;
		 _GroupNotes = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
		 _IsActive = false;
		 _embededEmailGroupParticipantEmailGroup = new List<EMAILGROUPPARTICIPANT>(); 
		 _embededStatusConfigEmailGroup = new List<STATUSCONFIG>(); 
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

        public string  EMAILGROUPNAME
        {
            get
            {
                return _EmailGroupName;
            }
            set
            {
                
                if ( value != _EmailGroupName)
                {
                    _EmailGroupName = value;
                    NotifyPropertyChanged("EMAILGROUPNAME");

                }
            }
        }        

        public string  EMAILTEMPLATE
        {
            get
            {
                return _EmailTemplate;
            }
            set
            {
                
                if ( value != _EmailTemplate)
                {
                    _EmailTemplate = value;
                    NotifyPropertyChanged("EMAILTEMPLATE");

                }
            }
        }        

        public string  GROUPNOTES
        {
            get
            {
                return _GroupNotes;
            }
            set
            {
                
                if ( value != _GroupNotes)
                {
                    _GroupNotes = value;
                    NotifyPropertyChanged("GROUPNOTES");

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

		public List<EMAILGROUPPARTICIPANT>  INNER_EMAILGROUPPARTICIPANTEMAILGROUP
		{
			get
			{
				 _embededEmailGroupParticipantEmailGroup.Clear();
				 _embededEmailGroupParticipantEmailGroup.AddRange(EMAILGROUPPARTICIPANT_DAL.Singleton_Instance.SelectByFK_EmailGroupId(ID));
				 return _embededEmailGroupParticipantEmailGroup;
			}
			set
			{
				if (!value.Equals( _embededEmailGroupParticipantEmailGroup))
				{
					 _embededEmailGroupParticipantEmailGroup = value;
				}
			}
		}
		public List<STATUSCONFIG>  INNER_STATUSCONFIGEMAILGROUP
		{
			get
			{
				 _embededStatusConfigEmailGroup.Clear();
				 _embededStatusConfigEmailGroup.AddRange(STATUSCONFIG_DAL.Singleton_Instance.SelectByFK_EmailGroupId(ID));
				 return _embededStatusConfigEmailGroup;
			}
			set
			{
				if (!value.Equals( _embededStatusConfigEmailGroup))
				{
					 _embededStatusConfigEmailGroup = value;
				}
			}
		}
    }
}




