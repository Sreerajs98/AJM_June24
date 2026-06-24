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
    public partial class APPLICATIONINFO : BASEENTITY
    {       
		private int? _Id;
		private string _Name;
		private string _Description;
		private bool  _Isactive;
		private List<RIGHTSINFO> _embededRightsinfos;

        public APPLICATIONINFO()
        {
		 _Id = null;
		 _Name = null;
		 _Description = null;
		 _Isactive = false;
		 _embededRightsinfos = new List<RIGHTSINFO>();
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

		public List<RIGHTSINFO> INNER_RIGHTSINFOS
		{
			get
			{
				_embededRightsinfos.Clear();
				_embededRightsinfos.AddRange(RIGHTSINFO_DAL.Singleton_Instance.SelectByFK_Appid(ID));
				return _embededRightsinfos;
			}
			set
			{
				if (!value.Equals(_embededRightsinfos))
				{
				_embededRightsinfos = value;
				}
			}
		}
    }
}




