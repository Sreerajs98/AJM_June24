/*------------------------------------  
  Author Name: Raz Muhammad Afridi.
------------------------------------*/

using System;
using System.Text;
using System.Collections.Generic;
using Securities.DataAccessLogic;
using Securities.UtilityClasses;

namespace  Securities.Entities
{
    public partial class ROLEPERMISSION : BASEENTITY
    {       
		private int? _Id;
		private string _Formname;
		private string _Controlname;
		private string _Controltype;
		private int? _Roleid;
		private string _Remarks;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;

        public ROLEPERMISSION()
        {
		 _Id = null;
		 _Formname = null;
		 _Controlname = null;
		 _Controltype = null;
		 _Roleid = null;
		 _Remarks = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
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

        public string  FORMNAME
        {
            get
            {
                return _Formname;
            }
            set
            {
                
                if ( value != _Formname)
                {
                    _Formname = value;
                    NotifyPropertyChanged("FORMNAME");

                }
            }
        }        

        public string  CONTROLNAME
        {
            get
            {
                return _Controlname;
            }
            set
            {
                
                if ( value != _Controlname)
                {
                    _Controlname = value;
                    NotifyPropertyChanged("CONTROLNAME");

                }
            }
        }        

        public string  CONTROLTYPE
        {
            get
            {
                return _Controltype;
            }
            set
            {
                
                if ( value != _Controltype)
                {
                    _Controltype = value;
                    NotifyPropertyChanged("CONTROLTYPE");

                }
            }
        }        

        public int?  ROLEID
        {
            get
            {
                return _Roleid;
            }
            set
            {
                
                if ( value != _Roleid)
                {
                    _Roleid = value;
                    NotifyPropertyChanged("ROLEID");

                }
            }
        }        

        public string  REMARKS
        {
            get
            {
                return _Remarks;
            }
            set
            {
                
                if ( value != _Remarks)
                {
                    _Remarks = value;
                    NotifyPropertyChanged("REMARKS");

                }
            }
        }        

        public string  CREATEDBY
        {
            get
            {
                return _CreatedBy;
            }
            set
            {
                
                if ( value != _CreatedBy)
                {
                    _CreatedBy = value;
                    NotifyPropertyChanged("CREATEDBY");

                }
            }
        }        

        public string  UPDATEDBY
        {
            get
            {
                return _UpdatedBy;
            }
            set
            {
                
                if ( value != _UpdatedBy)
                {
                    _UpdatedBy = value;
                    NotifyPropertyChanged("UPDATEDBY");

                }
            }
        }        

        public DateTime?  CREATEDDATE
        {
            get
            {
                return _CreatedDate;
            }
            set
            {
                
                if ( value != _CreatedDate)
                {
                    _CreatedDate = value;
                    NotifyPropertyChanged("CREATEDDATE");

                }
            }
        }        

        public DateTime?  UPDATEDDATE
        {
            get
            {
                return _UpdatedDate;
            }
            set
            {
                
                if ( value != _UpdatedDate)
                {
                    _UpdatedDate = value;
                    NotifyPropertyChanged("UPDATEDDATE");

                }
            }
        }        

    }
}




