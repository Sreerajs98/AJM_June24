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
    public partial class USERINFO : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _Password;
		private string _Empno;
		private bool  _Isactive;
		private string _Remarks;
		private List<APPLICATIONUSER> _embededApplicationusers;
		private List<ROLEUSER> _embededRoleusers;

        public USERINFO()
        {
		 _Id = null;
		 _Name = null;
		 _Password = null;
		 _Empno = null;
		 _Isactive = false;
		 _Remarks = null;
		 _embededApplicationusers = new List<APPLICATIONUSER>();
		 _embededRoleusers = new List<ROLEUSER>();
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

		public List<APPLICATIONUSER> INNER_APPLICATIONUSERS
		{
			get
			{
				_embededApplicationusers.Clear();
				_embededApplicationusers.AddRange(APPLICATIONUSER_DAL.Singleton_Instance.SelectByFK_Userid(ID));
				return _embededApplicationusers;
			}
			set
			{
				if (!value.Equals(_embededApplicationusers))
				{
				_embededApplicationusers = value;
				}
			}
		}
		public List<ROLEUSER> INNER_ROLEUSERS
		{
			get
			{
				_embededRoleusers.Clear();
				_embededRoleusers.AddRange(ROLEUSER_DAL.Singleton_Instance.SelectByFK_Userid(ID));
				return _embededRoleusers;
			}
			set
			{
				if (!value.Equals(_embededRoleusers))
				{
				_embededRoleusers = value;
				}
			}
		}
    }
}




