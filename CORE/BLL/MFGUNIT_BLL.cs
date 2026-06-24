using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class MFGUNIT_BLL 
    {     
        private readonly static MFGUNIT_BLL _sngltnBLL = new MFGUNIT_BLL();
        
        private MFGUNIT_BLL()        
        {
        } 

        public static MFGUNIT_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public MFGUNIT_DAL DAL
        {
            get
            {
                return  MFGUNIT_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(MFGUNIT rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(MFGUNIT rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}