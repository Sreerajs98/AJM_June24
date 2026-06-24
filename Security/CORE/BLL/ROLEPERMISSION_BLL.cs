using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class ROLEPERMISSION_BLL 
    {     
        private readonly static ROLEPERMISSION_BLL _sngltnBLL = new ROLEPERMISSION_BLL();
        
        private ROLEPERMISSION_BLL()        
        {
        } 

        public static ROLEPERMISSION_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ROLEPERMISSION_DAL DAL
        {
            get
            {
                return  ROLEPERMISSION_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ROLEPERMISSION rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ROLEPERMISSION rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}