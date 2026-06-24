using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PIM.Security.CORE.BLL
{     
    public partial class ORGANIZATION_BLL 
    {     
        private readonly static ORGANIZATION_BLL _sngltnBLL = new ORGANIZATION_BLL();
        
        private ORGANIZATION_BLL()        
        {
        } 

        public static ORGANIZATION_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
    //    #region " Owning DAL"
        
    //    public ORGANIZATION_DAL DAL
    //    {
    //        get
    //        {
    //            return  ORGANIZATION_DAL.Singleton_Instance;
    //        }
    //    }  
       
    //    #endregion
        
    //    public int Save(ORGANIZATION rec)
    //    {            
    //        DAL_MGR session = DAL_MGR.CommonSession;
    //        int RowsAffected = DAL.SubmitChanges(rec, session);
    //        return RowsAffected;             
    //    }
        
    //    public int Save(ORGANIZATION rec ,DAL_MGR session)
    //    {
    //        int RowsAffected = DAL.SubmitChanges(rec, session);
    //        return RowsAffected;
    //    }             
    }
}