using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PHASEPMDINFO_BLL 
    {     
        private readonly static PHASEPMDINFO_BLL _sngltnBLL = new PHASEPMDINFO_BLL();
        
        private PHASEPMDINFO_BLL()        
        {
        } 

        public static PHASEPMDINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PHASEPMDINFO_DAL DAL
        {
            get
            {
                return  PHASEPMDINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PHASEPMDINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PHASEPMDINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}