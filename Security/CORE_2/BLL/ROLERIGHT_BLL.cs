/*------------------------------------  
  Author Name : Raz Muhammad Afridi.
  Last Update : 20th December 2014.
------------------------------------*/

using Securities.Entities;
using Securities.DataAccessLogic;

namespace  Securities.BusinessLogicLayer
{   
    public partial class ROLERIGHT_BLL 
    {     
        private readonly static ROLERIGHT_BLL _sngltnBLL = new ROLERIGHT_BLL();
        
        private ROLERIGHT_BLL()        
        {
        } 

        public static ROLERIGHT_BLL MyBLL
        {
            get
            {
                return _sngltnBLL;
            }
        }
        #region " Owning DAL"
        
		public ROLERIGHT_DAL DAL
        {
            get
            {
                return  ROLERIGHT_DAL.Singleton_Instance;
            }
        }  
       
        #endregion
        
        public int Save(ROLERIGHT rec)
        {            
            DAL_MGR session = DAL_MGR.CommonSession;
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;             
        }
        
        public int Save(ROLERIGHT rec ,DAL_MGR session)
        {
            int RowsAffected = DAL.SubmitChanges(rec, session);
            return RowsAffected;
        }             
    }
}