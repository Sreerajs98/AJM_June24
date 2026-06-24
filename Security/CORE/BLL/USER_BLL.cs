using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class USER_BLL 
    {     
        private readonly static USER_BLL _sngltnBLL = new USER_BLL();
        
        private USER_BLL()        
        {
        } 

        public static USER_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public USER_DAL DAL
        {
            get
            {
                return  USER_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(USER rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(USER rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}