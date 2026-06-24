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
    public partial class STATUSCONFIG : BASEENTITY
    {       
		private int? _Id;
		private string _StatusCode;
		private string _StatusDesc;
		private string _Department;
		private string _SourceType;
		private int? _WorkflowId;
		private int? _EmailGroupId;
		private bool?  _UserSelectable;
		private bool?  _IsActive;
		private EMAILGROUP _embededEmailGroup;
		private WORKFLOW _embededWorkflow;

        public STATUSCONFIG()
        {
		 _Id = null;
		 _StatusCode = null;
		 _StatusDesc = null;
		 _Department = null;
		 _SourceType = null;
		 _WorkflowId = null;
		 _EmailGroupId = null;
		 _UserSelectable = false;
		 _IsActive = false;
		 _embededEmailGroup = new EMAILGROUP(); 
		 _embededWorkflow = new WORKFLOW(); 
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

        public string  STATUSCODE
        {
            get
            {
                return _StatusCode;
            }
            set
            {
                
                if ( value != _StatusCode)
                {
                    _StatusCode = value;
                    NotifyPropertyChanged("STATUSCODE");

                }
            }
        }        

        public string  STATUSDESC
        {
            get
            {
                return _StatusDesc;
            }
            set
            {
                
                if ( value != _StatusDesc)
                {
                    _StatusDesc = value;
                    NotifyPropertyChanged("STATUSDESC");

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

        public int?  EMAILGROUPID
        {
            get
            {
                return _EmailGroupId;
            }
            set
            {
                
                if ( value != _EmailGroupId)
                {
                    _EmailGroupId = value;
                    NotifyPropertyChanged("EMAILGROUPID");

                }
            }
        }        

        public bool?  USERSELECTABLE
        {
            get
            {
                return _UserSelectable;
            }
            set
            {
                
                if ( value != _UserSelectable)
                {
                    _UserSelectable = value;
                    NotifyPropertyChanged("USERSELECTABLE");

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

		public EMAILGROUP INNER_EMAILGROUP
		{
			get
			{
				if(EMAILGROUPID != null )
					  _embededEmailGroup=EMAILGROUP_DAL.Singleton_Instance.SelectBy_PK(EMAILGROUPID);
				return  _embededEmailGroup;
			}
			set
			{
				if (!value.Equals( _embededEmailGroup))
				{
					 _embededEmailGroup = value;
				}
			}
		}
		public WORKFLOW INNER_WORKFLOW
		{
			get
			{
				if(WORKFLOWID != null )
					  _embededWorkflow=WORKFLOW_DAL.Singleton_Instance.SelectBy_PK(WORKFLOWID);
				return  _embededWorkflow;
			}
			set
			{
				if (!value.Equals( _embededWorkflow))
				{
					 _embededWorkflow = value;
				}
			}
		}
    }
}




