using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PHASETYPE_BLL 
    {     
        private readonly static PHASETYPE_BLL _sngltnBLL = new PHASETYPE_BLL();
        
        private PHASETYPE_BLL()        
        {
        } 

        public static PHASETYPE_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PHASETYPE_DAL DAL
        {
            get
            {
                return  PHASETYPE_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PHASETYPE rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PHASETYPE rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}