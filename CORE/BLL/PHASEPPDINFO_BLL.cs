using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PHASEPPDINFO_BLL 
    {     
        private readonly static PHASEPPDINFO_BLL _sngltnBLL = new PHASEPPDINFO_BLL();
        
        private PHASEPPDINFO_BLL()        
        {
        } 

        public static PHASEPPDINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PHASEPPDINFO_DAL DAL
        {
            get
            {
                return  PHASEPPDINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PHASEPPDINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PHASEPPDINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}