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
    public partial class PAYMENTMODE : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _Code;
		private string _Notes;
		private bool?  _IsActive;

        public PAYMENTMODE()
        {
		 _Id = null;
		 _Name = null;
		 _Code = null;
		 _Notes = null;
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

        public string  CODE
        {
            get
            {
                return _Code;
            }
            set
            {
                
                if ( value != _Code)
                {
                    _Code = value;
                    NotifyPropertyChanged("CODE");

                }
            }
        }        

        public string  NOTES
        {
            get
            {
                return _Notes;
            }
            set
            {
                
                if ( value != _Notes)
                {
                    _Notes = value;
                    NotifyPropertyChanged("NOTES");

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




