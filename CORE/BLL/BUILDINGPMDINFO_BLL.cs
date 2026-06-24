using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class BUILDINGPMDINFO_BLL 
    {     
        private readonly static BUILDINGPMDINFO_BLL _sngltnBLL = new BUILDINGPMDINFO_BLL();
        
        private BUILDINGPMDINFO_BLL()        
        {
        } 

        public static BUILDINGPMDINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public BUILDINGPMDINFO_DAL DAL
        {
            get
            {
                return  BUILDINGPMDINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(BUILDINGPMDINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(BUILDINGPMDINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}