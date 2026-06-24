using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PAYMENT_BLL 
    {     
        private readonly static PAYMENT_BLL _sngltnBLL = new PAYMENT_BLL();
        
        private PAYMENT_BLL()        
        {
        } 

        public static PAYMENT_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PAYMENT_DAL DAL
        {
            get
            {
                return  PAYMENT_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PAYMENT rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PAYMENT rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}