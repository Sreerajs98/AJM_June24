using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class EMAILGROUP_BLL 
    {     
        private readonly static EMAILGROUP_BLL _sngltnBLL = new EMAILGROUP_BLL();
        
        private EMAILGROUP_BLL()        
        {
        } 

        public static EMAILGROUP_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public EMAILGROUP_DAL DAL
        {
            get
            {
                return  EMAILGROUP_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(EMAILGROUP rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(EMAILGROUP rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}