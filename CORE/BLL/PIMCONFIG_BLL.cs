using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PIMCONFIG_BLL 
    {     
        private readonly static PIMCONFIG_BLL _sngltnBLL = new PIMCONFIG_BLL();
        
        private PIMCONFIG_BLL()        
        {
        } 

        public static PIMCONFIG_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PIMCONFIG_DAL DAL
        {
            get
            {
                return  PIMCONFIG_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PIMCONFIG rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PIMCONFIG rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}