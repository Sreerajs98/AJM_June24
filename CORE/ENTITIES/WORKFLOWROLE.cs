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
    public partial class WORKFLOWROLE : BASEENTITY
    {       
		private int? _Id;
		private string _WorkflowRoleName;
		private string _Description;
		private bool?  _IsActive;
		private List<WORKFLOWDETAIL>  _embededWorkflowDetailApproverWFRole;

        public WORKFLOWROLE()
        {
		 _Id = null;
		 _WorkflowRoleName = null;
		 _Description = null;
		 _IsActive = false;
		 _embededWorkflowDetailApproverWFRole = new List<WORKFLOWDETAIL>(); 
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

        public string  WORKFLOWROLENAME
        {
            get
            {
                return _WorkflowRoleName;
            }
            set
            {
                
                if ( value != _WorkflowRoleName)
                {
                    _WorkflowRoleName = value;
                    NotifyPropertyChanged("WORKFLOWROLENAME");

                }
            }
        }        

        public string  DESCRIPTION
        {
            get
            {
                return _Description;
            }
            set
            {
                
                if ( value != _Description)
                {
                    _Description = value;
                    NotifyPropertyChanged("DESCRIPTION");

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

		public List<WORKFLOWDETAIL>  INNER_WORKFLOWDETAILAPPROVERWFROLE
		{
			get
			{
				 _embededWorkflowDetailApproverWFRole.Clear();
				 _embededWorkflowDetailApproverWFRole.AddRange(WORKFLOWDETAIL_DAL.Singleton_Instance.SelectByFK_ApproverWFRoleId(ID));
				 return _embededWorkflowDetailApproverWFRole;
			}
			set
			{
				if (!value.Equals( _embededWorkflowDetailApproverWFRole))
				{
					 _embededWorkflowDetailApproverWFRole = value;
				}
			}
		}
    }
}




