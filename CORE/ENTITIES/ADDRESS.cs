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
    public partial class ADDRESS : BASEENTITY
    {       
		private int? _Id;
		private string _OfficeTitle;
		private string _FlatNumber;
		private string _Street;
		private string _Emirate;
		private string _State;
		private string _Country;
		private string _ContactNo;
		private string _ContactPerson;
		private string _AddressType;
		private int? _PartyId;
		private PARTY _embededParty;

        public ADDRESS()
        {
		 _Id = null;
		 _OfficeTitle = null;
		 _FlatNumber = null;
		 _Street = null;
		 _Emirate = null;
		 _State = null;
		 _Country = null;
		 _ContactNo = null;
		 _ContactPerson = null;
		 _AddressType = null;
		 _PartyId = null;
		 _embededParty = new PARTY(); 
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

        public string  OFFICETITLE
        {
            get
            {
                return _OfficeTitle;
            }
            set
            {
                
                if ( value != _OfficeTitle)
                {
                    _OfficeTitle = value;
                    NotifyPropertyChanged("OFFICETITLE");

                }
            }
        }        

        public string  FLATNUMBER
        {
            get
            {
                return _FlatNumber;
            }
            set
            {
                
                if ( value != _FlatNumber)
                {
                    _FlatNumber = value;
                    NotifyPropertyChanged("FLATNUMBER");

                }
            }
        }        

        public string  STREET
        {
            get
            {
                return _Street;
            }
            set
            {
                
                if ( value != _Street)
                {
                    _Street = value;
                    NotifyPropertyChanged("STREET");

                }
            }
        }        

        public string  EMIRATE
        {
            get
            {
                return _Emirate;
            }
            set
            {
                
                if ( value != _Emirate)
                {
                    _Emirate = value;
                    NotifyPropertyChanged("EMIRATE");

                }
            }
        }        

        public string  STATE
        {
            get
            {
                return _State;
            }
            set
            {
                
                if ( value != _State)
                {
                    _State = value;
                    NotifyPropertyChanged("STATE");

                }
            }
        }        

        public string  COUNTRY
        {
            get
            {
                return _Country;
            }
            set
            {
                
                if ( value != _Country)
                {
                    _Country = value;
                    NotifyPropertyChanged("COUNTRY");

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

        public string  CONTACTPERSON
        {
            get
            {
                return _ContactPerson;
            }
            set
            {
                
                if ( value != _ContactPerson)
                {
                    _ContactPerson = value;
                    NotifyPropertyChanged("CONTACTPERSON");

                }
            }
        }        

        public string  ADDRESSTYPE
        {
            get
            {
                return _AddressType;
            }
            set
            {
                
                if ( value != _AddressType)
                {
                    _AddressType = value;
                    NotifyPropertyChanged("ADDRESSTYPE");

                }
            }
        }        

        public int?  PARTYID
        {
            get
            {
                return _PartyId;
            }
            set
            {
                
                if ( value != _PartyId)
                {
                    _PartyId = value;
                    NotifyPropertyChanged("PARTYID");

                }
            }
        }        

		public PARTY INNER_PARTY
		{
			get
			{
				if(PARTYID != null )
					  _embededParty=PARTY_DAL.Singleton_Instance.SelectBy_PK(PARTYID);
				return  _embededParty;
			}
			set
			{
				if (!value.Equals( _embededParty))
				{
					 _embededParty = value;
				}
			}
		}
    }
}




