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
    public partial class DOCUMENTTYPE : BASEENTITY
    {       
		private int? _Id;
		private string _TypeName;
		private string _Description;

        public DOCUMENTTYPE()
        {
		 _Id = null;
		 _TypeName = null;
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

        public string  TYPENAME
        {
            get
            {
                return _TypeName;
            }
            set
            {
                
                if ( value != _TypeName)
                {
                    _TypeName = value;
                    NotifyPropertyChanged("TYPENAME");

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




