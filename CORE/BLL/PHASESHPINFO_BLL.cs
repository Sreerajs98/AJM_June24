using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PHASESHPINFO_BLL 
    {     
        private readonly static PHASESHPINFO_BLL _sngltnBLL = new PHASESHPINFO_BLL();
        
        private PHASESHPINFO_BLL()        
        {
        } 

        public static PHASESHPINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PHASESHPINFO_DAL DAL
        {
            get
            {
                return  PHASESHPINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PHASESHPINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PHASESHPINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}