using AJM.Entities;
using AJM.DataAccessLogic;

namespace  AJM.BusinessLogicLayer
{   
    public partial class BUILDINGENGINFO_BLL 
    {     
        private readonly static BUILDINGENGINFO_BLL _sngltnBLL = new BUILDINGENGINFO_BLL();
        
        private BUILDINGENGINFO_BLL()        
        {
        } 

        public static BUILDINGENGINFO_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public BUILDINGENGINFO_DAL DAL
        {
            get
            {
                return  BUILDINGENGINFO_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(BUILDINGENGINFO rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(BUILDINGENGINFO rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}