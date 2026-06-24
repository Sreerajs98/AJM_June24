using System;
using System.Collections.Generic;
using System.Text;
using Securities.Entities;
using GenericUtils.SearchControls;
using AJM.Entities;
using Securities.DataAccessLogic;
using AJM.DataAccessLogic;
using AJM.Security.CORE.ENTITIES;

namespace Securities.BLL
{
    class AppSession
    {
        private static USER currUser;
        private static ROLE currRole;
        private static ORGANIZATION currOrg;

        public static string SafeUserName
        {
            get{
            return (AppSession.CurrentUser != null && AppSession.CurrentUser.NAME != null)
                ? AppSession.CurrentUser.NAME
                : "NA";
            }
        }
        public static string SafeEmail
        {
            get{
            return (AppSession.CurrentUser != null && AppSession.CurrentUser.EMAIL != null)
                ? AppSession.CurrentUser.EMAIL
                : "";
            }
        }
        public static USER CurrentUser
        {
            get
            {
                if (currUser != null)
                {
                    return currUser;
                }
                else
                {
                    //currUser = USER_DAL.Singleton_Instance.SelectBy_PK(1);
                    return currUser;
                    //throw new ApplicationException("Login Session Expired !");
                }
            }
            set
            {
                currUser = value;
            }
        }
        public static string CurrentSafeUserName
        {
            get
            {
                if(CurrentUser!= null)
                    return CurrentUser.NAME;
                else
                    return "";               
              
            }          
        }
        public static ROLE CurrentRole
        {
            get
            {
               
                    return currRole;
                
                //else
                //{

                //    currRole = ROLE_DAL.Singleton_Instance.SelectBy_PK(1);
                //    return currRole;
                //}
            }
            set
            {
                currRole = value;
            }
        }
        public static ORGANIZATION CurrentOrganization
        {
            get
            {
                if (currOrg != null)
                {
                    return currOrg;
                }
                else
                {
                    currOrg = new ORGANIZATION();//ORGANIZATION_DAL.Singleton_Instance.SelectBy_PK(1);
                    currOrg.ID = 1;
                    currOrg.NAME = "Acero Building Systems";
                    return currOrg;
                }
            }
            set
            {
                currOrg = value;
            }
        }

        public static int? AppID { get; set; } 
       
        //private static int? AppID;
        //public static int? ApplicationID
        //{
        //    get
        //    {
        //        if (AppID != null)
        //        {
        //            return AppID;
        //        }
        //        else
        //        {
        //            CommonTasks.ShowPopup("Unknow Application Instance Encountered");
        //            return null;
        //        }
        //    }
        //    set
        //    {
        //        AppID = value;
        //    }
        //}
      //  public static Entities.ROLES ROLE { get; set; }

      
    }
}
