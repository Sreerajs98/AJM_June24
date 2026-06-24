/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 12/29/2025 4:27:40 PM
--------------------------------------------------*/
using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class PARTY : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _OraCustId;
		private string _TRNNumber;
		private string _EmailAddress;
		private string _WebSite;
		private string _ContactNo;
		private bool?  _IsCustomer;
		private bool?  _IsSupplier;
		private bool?  _IsSubContractor;
		private bool?  _IsActive;
		private List<ADDRESS>  _embededAddressParty;

        public PARTY()
        {
		 _Id = null;
		 _Name = null;
		 _OraCustId = null;
		 _TRNNumber = null;
		 _EmailAddress = null;
		 _WebSite = null;
		 _ContactNo = null;
		 _IsCustomer = false;
		 _IsSupplier = false;
		 _IsSubContractor = false;
		 _IsActive = false;
		 _embededAddressParty = new List<ADDRESS>(); 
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

        public string  NAME
        {
            get
            {
                return _Name;
            }
            set
            {
                
                if ( value != _Name)
                {
                    _Name = value;
                    NotifyPropertyChanged("NAME");

                }
            }
        }        

        public string  ORACUSTID
        {
            get
            {
                return _OraCustId;
            }
            set
            {
                
                if ( value != _OraCustId)
                {
                    _OraCustId = value;
                    NotifyPropertyChanged("ORACUSTID");

                }
            }
        }        

        public string  TRN_NUMBER
        {
            get
            {
                return _TRNNumber;
            }
            set
            {
                
                if ( value != _TRNNumber)
                {
                    _TRNNumber = value;
                    NotifyPropertyChanged("TRN_NUMBER");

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

        public string  WEBSITE
        {
            get
            {
                return _WebSite;
            }
            set
            {
                
                if ( value != _WebSite)
                {
                    _WebSite = value;
                    NotifyPropertyChanged("WEBSITE");

                }
            }
        }        

        public string  CONTACTNO
        {
            get
            {
                return _ContactNo;
            }
            set
            {
                
                if ( value != _ContactNo)
                {
                    _ContactNo = value;
                    NotifyPropertyChanged("CONTACTNO");

                }
            }
        }        

        public bool?  ISCUSTOMER
        {
            get
            {
                return _IsCustomer;
            }
            set
            {
                
                if ( value != _IsCustomer)
                {
                    _IsCustomer = value;
                    NotifyPropertyChanged("ISCUSTOMER");

                }
            }
        }        

        public bool?  ISSUPPLIER
        {
            get
            {
                return _IsSupplier;
            }
            set
            {
                
                if ( value != _IsSupplier)
                {
                    _IsSupplier = value;
                    NotifyPropertyChanged("ISSUPPLIER");

                }
            }
        }        

        public bool?  ISSUBCONTRACTOR
        {
            get
            {
                return _IsSubContractor;
            }
            set
            {
                
                if ( value != _IsSubContractor)
                {
                    _IsSubContractor = value;
                    NotifyPropertyChanged("ISSUBCONTRACTOR");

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

		public List<ADDRESS>  INNER_ADDRESSPARTY
		{
			get
			{
				 _embededAddressParty.Clear();
				 _embededAddressParty.AddRange(ADDRESS_DAL.Singleton_Instance.SelectByFK_PartyId(ID));
				 return _embededAddressParty;
			}
			set
			{
				if (!value.Equals( _embededAddressParty))
				{
					 _embededAddressParty = value;
				}
			}
		}
    }
}




