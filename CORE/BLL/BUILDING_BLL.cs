using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class BUILDING_BLL 
    {     
        private readonly static BUILDING_BLL _sngltnBLL = new BUILDING_BLL();
        
        private BUILDING_BLL()        
        {
        } 

        public static BUILDING_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public BUILDING_DAL DAL
        {
            get
            {
                return  BUILDING_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(BUILDING rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(BUILDING rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}