using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ACTIVITYPLAN_BLL 
    {     
        private readonly static ACTIVITYPLAN_BLL _sngltnBLL = new ACTIVITYPLAN_BLL();
        
        private ACTIVITYPLAN_BLL()        
        {
        } 

        public static ACTIVITYPLAN_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ACTIVITYPLAN_DAL DAL
        {
            get
            {
                return  ACTIVITYPLAN_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ACTIVITYPLAN rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ACTIVITYPLAN rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}