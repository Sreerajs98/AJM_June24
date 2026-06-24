using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class ENGGROUP_BLL 
    {     
        private readonly static ENGGROUP_BLL _sngltnBLL = new ENGGROUP_BLL();
        
        private ENGGROUP_BLL()        
        {
        } 

        public static ENGGROUP_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ENGGROUP_DAL DAL
        {
            get
            {
                return  ENGGROUP_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ENGGROUP rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ENGGROUP rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}