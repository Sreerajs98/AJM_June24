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
    public partial class EMAILGROUPPARTICIPANT : BASEENTITY
    {       
		private int? _Id;
		private string _EmailAddress;
		private string _DisplayName;
		private string _DeliveryType;
		private bool?  _IsActive;
		private int? _EmailGroupId;
		private EMAILGROUP _embededEmailGroup;

        public EMAILGROUPPARTICIPANT()
        {
		 _Id = null;
		 _EmailAddress = null;
		 _DisplayName = null;
		 _DeliveryType = null;
		 _IsActive = false;
		 _EmailGroupId = null;
		 _embededEmailGroup = new EMAILGROUP(); 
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

        public string  EMAILADDRESS
        {
            get
            {
                return _EmailAddress;
            }
            set
            {
                
                if ( value != _EmailAddress)
                {
                    _EmailAddress = value;
                    NotifyPropertyChanged("EMAILADDRESS");

                }
            }
        }        

        public string  DISPLAYNAME
        {
            get
            {
                return _DisplayName;
            }
            set
            {
                
                if ( value != _DisplayName)
                {
                    _DisplayName = value;
                    NotifyPropertyChanged("DISPLAYNAME");

                }
            }
        }        

        public string  DELIVERYTYPE
        {
            get
            {
                return _DeliveryType;
            }
            set
            {
                
                if ( value != _DeliveryType)
                {
                    _DeliveryType = value;
                    NotifyPropertyChanged("DELIVERYTYPE");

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
    }
}




