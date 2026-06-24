using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PHASEENGINFO_BLL 
    {     
        private readonly static PHASEENGINFO_BLL _sngltnBLL = new PHASEENGINFO_BLL();
        
        private PHASEENGINFO_BLL()        
        {
        } 

        public static PHASEENGINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PHASEENGINFO_DAL DAL
        {
            get
            {
                return  PHASEENGINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PHASEENGINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PHASEENGINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}