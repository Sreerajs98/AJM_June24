using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class PHASEFININFO_BLL 
    {     
        private readonly static PHASEFININFO_BLL _sngltnBLL = new PHASEFININFO_BLL();
        
        private PHASEFININFO_BLL()        
        {
        } 

        public static PHASEFININFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public PHASEFININFO_DAL DAL
        {
            get
            {
                return  PHASEFININFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(PHASEFININFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(PHASEFININFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}