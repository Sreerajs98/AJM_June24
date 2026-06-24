/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 5/15/2026 10:02:23 AM
--------------------------------------------------*/
using System;
using System.Text;
using System.Collections.Generic;
using AJM.DataAccessLogic;
using AJM.UtilityClasses;

namespace  AJM.Entities
{
    public partial class MFGUNIT : BASEENTITY
    {       
		private int? _Id;
		private string _MfgUnitCode;
		private string _Description;

        public MFGUNIT()
        {
		 _Id = null;
		 _MfgUnitCode = null;
		 _Description = null;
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

        public string  MFGUNITCODE
        {
            get
            {
                return _MfgUnitCode;
            }
            set
            {
                
                if ( value != _MfgUnitCode)
                {
                    _MfgUnitCode = value;
                    NotifyPropertyChanged("MFGUNITCODE");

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

    }
}




