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
    public partial class ATTACHMENT : BASEENTITY
    {       
		private int? _Id;
		private string _Caption;
		private string _Description;
		private int? _DocTypeId;
		private string _OrigionalFileName;
		private string _GeneratedFileName;
		private string _DestinPathRelative;
		private int? _DocVersion;
		private string _DocStatus;
		private string _SourceType;
		private string _SourceCode;
		private int? _SourceRev;
		private string _Attribute1;
		private string _Attribute2;
		private string _CreatedBy;
		private string _UpdatedBy;
		private DateTime? _CreatedDate;
		private DateTime? _UpdatedDate;
		private bool?  _IsActive;

        public ATTACHMENT()
        {
		 _Id = null;
		 _Caption = null;
		 _Description = null;
		 _DocTypeId = null;
		 _OrigionalFileName = null;
		 _GeneratedFileName = null;
		 _DestinPathRelative = null;
		 _DocVersion = null;
		 _DocStatus = null;
		 _SourceType = null;
		 _SourceCode = null;
		 _SourceRev = null;
		 _Attribute1 = null;
		 _Attribute2 = null;
		 _CreatedBy = null;
		 _UpdatedBy = null;
		 _CreatedDate = null;
		 _UpdatedDate = null;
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

        public string  CAPTION
        {
            get
            {
                return _Caption;
            }
            set
            {
                
                if ( value != _Caption)
                {
                    _Caption = value;
                    NotifyPropertyChanged("CAPTION");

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

        public int?  DOCTYPEID
        {
            get
            {
                return _DocTypeId;
            }
            set
            {
                
                if ( value != _DocTypeId)
                {
                    _DocTypeId = value;
                    NotifyPropertyChanged("DOCTYPEID");

                }
            }
        }        

        public string  ORIGIONALFILENAME
        {
            get
            {
                return _OrigionalFileName;
            }
            set
            {
                
                if ( value != _OrigionalFileName)
                {
                    _OrigionalFileName = value;
                    NotifyPropertyChanged("ORIGIONALFILENAME");

                }
            }
        }        

        public string  GENERATEDFILENAME
        {
            get
            {
                return _GeneratedFileName;
            }
            set
            {
                
                if ( value != _GeneratedFileName)
                {
                    _GeneratedFileName = value;
                    NotifyPropertyChanged("GENERATEDFILENAME");

                }
            }
        }        

        public string  DESTINPATHRELATIVE
        {
            get
            {
                return _DestinPathRelative;
            }
            set
            {
                
                if ( value != _DestinPathRelative)
                {
                    _DestinPathRelative = value;
                    NotifyPropertyChanged("DESTINPATHRELATIVE");

                }
            }
        }        

        public int?  DOCVERSION
        {
            get
            {
                return _DocVersion;
            }
            set
            {
                
                if ( value != _DocVersion)
                {
                    _DocVersion = value;
                    NotifyPropertyChanged("DOCVERSION");

                }
            }
        }        

        public string  DOCSTATUS
        {
            get
            {
                return _DocStatus;
            }
            set
            {
                
                if ( value != _DocStatus)
                {
                    _DocStatus = value;
                    NotifyPropertyChanged("DOCSTATUS");

                }
            }
        }        

        public string  SOURCETYPE
        {
            get
            {
                return _SourceType;
            }
            set
            {
                
                if ( value != _SourceType)
                {
                    _SourceType = value;
                    NotifyPropertyChanged("SOURCETYPE");

                }
            }
        }        

        public string  SOURCECODE
        {
            get
            {
                return _SourceCode;
            }
            set
            {
                
                if ( value != _SourceCode)
                {
                    _SourceCode = value;
                    NotifyPropertyChanged("SOURCECODE");

                }
            }
        }        

        public int?  SOURCEREV
        {
            get
            {
                return _SourceRev;
            }
            set
            {
                
                if ( value != _SourceRev)
                {
                    _SourceRev = value;
                    NotifyPropertyChanged("SOURCEREV");

                }
            }
        }        

        public string  ATTRIBUTE1
        {
            get
            {
                return _Attribute1;
            }
            set
            {
                
                if ( value != _Attribute1)
                {
                    _Attribute1 = value;
                    NotifyPropertyChanged("ATTRIBUTE1");

                }
            }
        }        

        public string  ATTRIBUTE2
        {
            get
            {
                return _Attribute2;
            }
            set
            {
                
                if ( value != _Attribute2)
                {
                    _Attribute2 = value;
                    NotifyPropertyChanged("ATTRIBUTE2");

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




