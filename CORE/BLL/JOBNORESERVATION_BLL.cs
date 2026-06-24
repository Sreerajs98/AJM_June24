using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class JOBNORESERVATION_BLL 
    {     
        private readonly static JOBNORESERVATION_BLL _sngltnBLL = new JOBNORESERVATION_BLL();
        
        private JOBNORESERVATION_BLL()        
        {
        } 

        public static JOBNORESERVATION_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public JOBNORESERVATION_DAL DAL
        {
            get
            {
                return  JOBNORESERVATION_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(JOBNORESERVATION rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(JOBNORESERVATION rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}