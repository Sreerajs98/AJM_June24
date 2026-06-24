using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PAYMENTTERM_BLL 
    {     
        private readonly static PAYMENTTERM_BLL _sngltnBLL = new PAYMENTTERM_BLL();
        
        private PAYMENTTERM_BLL()        
        {
        } 

        public static PAYMENTTERM_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PAYMENTTERM_DAL DAL
        {
            get
            {
                return  PAYMENTTERM_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PAYMENTTERM rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PAYMENTTERM rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}