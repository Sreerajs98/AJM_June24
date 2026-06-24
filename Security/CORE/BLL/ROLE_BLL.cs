using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class ROLE_BLL 
    {     
        private readonly static ROLE_BLL _sngltnBLL = new ROLE_BLL();
        
        private ROLE_BLL()        
        {
        } 

        public static ROLE_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ROLE_DAL DAL
        {
            get
            {
                return  ROLE_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ROLE rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ROLE rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}