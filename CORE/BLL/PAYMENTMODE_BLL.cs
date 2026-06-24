using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PAYMENTMODE_BLL 
    {     
        private readonly static PAYMENTMODE_BLL _sngltnBLL = new PAYMENTMODE_BLL();
        
        private PAYMENTMODE_BLL()        
        {
        } 

        public static PAYMENTMODE_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PAYMENTMODE_DAL DAL
        {
            get
            {
                return  PAYMENTMODE_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PAYMENTMODE rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PAYMENTMODE rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}