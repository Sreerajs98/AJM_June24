using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ACTIVITY_BLL 
    {     
        private readonly static ACTIVITY_BLL _sngltnBLL = new ACTIVITY_BLL();
        
        private ACTIVITY_BLL()        
        {
        } 

        public static ACTIVITY_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ACTIVITY_DAL DAL
        {
            get
            {
                return  ACTIVITY_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ACTIVITY rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ACTIVITY rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}