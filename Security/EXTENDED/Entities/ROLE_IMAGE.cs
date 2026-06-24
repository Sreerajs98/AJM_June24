using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Drawing;

namespace Securities.Entities
{
    public class ROLE_IMAGE
    {
        private int? _RoleID;
        private string _Role_Name;        
        private Image  _Image;

        public ROLE_IMAGE()
        {
            _RoleID = null;
            _Role_Name = null;
            _Image = null;
        }

        public int? ROLEID
        {
            get
            {
                return _RoleID;
            }
            set
            {

                if (value != _RoleID)
                {
                    _RoleID = value;

                }
            }
        }
        public string ROLE_NAME
        {
            get
            {
                return _Role_Name;
            }
            set
            {

                if (value != _Role_Name)
                {
                    _Role_Name = value;

                }
            }
        }
        public Image ROLE_PHOTO
        {
            get
            {
                return _Image;
            }
            set
            {

                if (value != _Image)
                {
                    _Image = value;

                }
            }
        }

    }
}