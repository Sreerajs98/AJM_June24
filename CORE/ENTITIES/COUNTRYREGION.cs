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
    public partial class COUNTRYREGION : BASEENTITY
    {       
		private string _CountryCode;
		private string _Country;
		private string _Area;
		private string _Region;

        public COUNTRYREGION()
        {
		 _CountryCode = null;
		 _Country = null;
		 _Area = null;
		 _Region = null;
        }        

        public string  COUNTRYCODE
        {
            get
            {
                return _CountryCode;
            }
            set
            {
                
                if ( value != _CountryCode)
                {
                    _CountryCode = value;
                    NotifyPropertyChanged("COUNTRYCODE");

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

        public string  AREA
        {
            get
            {
                return _Area;
            }
            set
            {
                
                if ( value != _Area)
                {
                    _Area = value;
                    NotifyPropertyChanged("AREA");

                }
            }
        }        

        public string  REGION
        {
            get
            {
                return _Region;
            }
            set
            {
                
                if ( value != _Region)
                {
                    _Region = value;
                    NotifyPropertyChanged("REGION");

                }
            }
        }        

    }
}




