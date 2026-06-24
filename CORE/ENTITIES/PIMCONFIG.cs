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
    public partial class PIMCONFIG : BASEENTITY
    {       
		private int? _Id;
		private string _QuotationStartNo;
		private string _JobStartNo;

        public PIMCONFIG()
        {
		 _Id = null;
		 _QuotationStartNo = null;
		 _JobStartNo = null;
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

        public string  QUOTATIONSTARTNO
        {
            get
            {
                return _QuotationStartNo;
            }
            set
            {
                
                if ( value != _QuotationStartNo)
                {
                    _QuotationStartNo = value;
                    NotifyPropertyChanged("QUOTATIONSTARTNO");

                }
            }
        }        

        public string  JOBSTARTNO
        {
            get
            {
                return _JobStartNo;
            }
            set
            {
                
                if ( value != _JobStartNo)
                {
                    _JobStartNo = value;
                    NotifyPropertyChanged("JOBSTARTNO");

                }
            }
        }        

    }
}




