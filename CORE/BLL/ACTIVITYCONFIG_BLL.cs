using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ACTIVITYCONFIG_BLL 
    {     
        private readonly static ACTIVITYCONFIG_BLL _sngltnBLL = new ACTIVITYCONFIG_BLL();
        
        private ACTIVITYCONFIG_BLL()        
        {
        } 

        public static ACTIVITYCONFIG_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ACTIVITYCONFIG_DAL DAL
        {
            get
            {
                return  ACTIVITYCONFIG_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ACTIVITYCONFIG rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ACTIVITYCONFIG rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}