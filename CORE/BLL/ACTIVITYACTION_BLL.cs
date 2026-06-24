using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ACTIVITYACTION_BLL 
    {     
        private readonly static ACTIVITYACTION_BLL _sngltnBLL = new ACTIVITYACTION_BLL();
        
        private ACTIVITYACTION_BLL()        
        {
        } 

        public static ACTIVITYACTION_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ACTIVITYACTION_DAL DAL
        {
            get
            {
                return  ACTIVITYACTION_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ACTIVITYACTION rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ACTIVITYACTION rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}