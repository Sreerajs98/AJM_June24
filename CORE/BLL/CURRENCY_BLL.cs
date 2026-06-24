using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class CURRENCY_BLL 
    {     
        private readonly static CURRENCY_BLL _sngltnBLL = new CURRENCY_BLL();
        
        private CURRENCY_BLL()        
        {
        } 

        public static CURRENCY_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public CURRENCY_DAL DAL
        {
            get
            {
                return  CURRENCY_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(CURRENCY rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(CURRENCY rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}