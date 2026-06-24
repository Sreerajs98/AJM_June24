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
    public partial class USER : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _Password;
		private string _Empno;
        private string _Remarks;
        private string _Email;
		private bool  _Isactive;
		private List<APPUSER> _embededAppusers;
		private List<USERROLE> _embededUserroles;

        public USER()
        {
		 _Id = null;
		 _Name = null;
		 _Password = null;
		 _Empno = null;
		 _Remarks = null;
         _Email = null;
		 _Isactive = false;
		 _embededAppusers = new List<APPUSER>();
		 _embededUserroles = new List<USERROLE>();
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

        public string  PASSWORD
        {
            get
            {
                return _Password;
            }
            set
            {
                
                if ( value != _Password)
                {
                    _Password = value;
                    NotifyPropertyChanged("PASSWORD");

                }
            }
        }        

        public string  EMPNO
        {
            get
            {
                return _Empno;
            }
            set
            {
                
                if ( value != _Empno)
                {
                    _Empno = value;
                    NotifyPropertyChanged("EMPNO");

                }
            }
        }

        public string REMARKS
        {
            get
            {
                return _Remarks;
            }
            set
            {

                if (value != _Remarks)
                {
                    _Remarks = value;
                    NotifyPropertyChanged("REMARKS");

                }
            }
        }

        public string EMAIL
        {
            get
            {
                return _Email;
            }
            set
            {

                if (value != _Email)
                {
                    _Email = value;
                    NotifyPropertyChanged("EMAIL");

                }
            }
        }  

        public bool  ISACTIVE
        {
            get
            {
                return _Isactive;
            }
            set
            {
                
                if ( value != _Isactive)
                {
                    _Isactive = value;
                    NotifyPropertyChanged("ISACTIVE");

                }
            }
        }        

		public List<APPUSER> INNER_APPUSERS
		{
			get
			{
				_embededAppusers.Clear();
				_embededAppusers.AddRange(APPUSER_DAL.Singleton_Instance.SelectByFK_Userid(ID));
				return _embededAppusers;
			}
			set
			{
				if (!value.Equals(_embededAppusers))
				{
				_embededAppusers = value;
				}
			}
		}
		public List<USERROLE> INNER_USERROLES
		{
			get
			{
				_embededUserroles.Clear();
				_embededUserroles.AddRange(USERROLE_DAL.Singleton_Instance.SelectByFK_Userid(ID));
				return _embededUserroles;
			}
			set
			{
				if (!value.Equals(_embededUserroles))
				{
				_embededUserroles = value;
				}
			}
		}
    }
}




