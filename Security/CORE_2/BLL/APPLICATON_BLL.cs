using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class APPLICATON_BLL 
    {     
        private readonly static APPLICATON_BLL _sngltnBLL = new APPLICATON_BLL();
        
        private APPLICATON_BLL()        
        {
        } 

        public static APPLICATON_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public APPLICATON_DAL DAL
        {
            get
            {
                return  APPLICATON_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(APPLICATON rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(APPLICATON rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}