using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class USERROLE_BLL 
    {     
        private readonly static USERROLE_BLL _sngltnBLL = new USERROLE_BLL();
        
        private USERROLE_BLL()        
        {
        } 

        public static USERROLE_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public USERROLE_DAL DAL
        {
            get
            {
                return  USERROLE_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(USERROLE rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(USERROLE rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}