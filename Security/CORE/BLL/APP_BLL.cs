using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class APP_BLL 
    {     
        private readonly static APP_BLL _sngltnBLL = new APP_BLL();
        
        private APP_BLL()        
        {
        } 

        public static APP_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public APP_DAL DAL
        {
            get
            {
                return  APP_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(APP rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(APP rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}