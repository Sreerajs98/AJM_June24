using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class PERMISSION_BLL 
    {     
        private readonly static PERMISSION_BLL _sngltnBLL = new PERMISSION_BLL();
        
        private PERMISSION_BLL()        
        {
        } 

        public static PERMISSION_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PERMISSION_DAL DAL
        {
            get
            {
                return  PERMISSION_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PERMISSION rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PERMISSION rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}