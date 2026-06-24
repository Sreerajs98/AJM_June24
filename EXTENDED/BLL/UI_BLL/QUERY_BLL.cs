using AJM.DataAccessLogic;
using AJM.DataAccessLogic.Queries;
using AJM.Entities.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AJM.BusinessLogicLayer
{
    public class Query_BLL
    {
        public static MTRENTITY_DAL MTRENTITYDAL
        {
            get
            {
                return MTRENTITY_DAL.Singleton_Instance;
            }
        }

        public static MTRREVISED_DAL MTRREVISEDDAL
        {
            get
            {
                return MTRREVISED_DAL.Singleton_Instance;
            }
        }

        public static SUBCONTPAYMENTSUMMARY_DAL SUBCONTPYMNTSUMRY
        {
            get
            {
                return SUBCONTPAYMENTSUMMARY_DAL.Singleton_Instance;
            }
        }
        public static JOBWEIGHTSUMMARY_DAL JOBWEIGHTSUMMARY
        {
            get
            {
                return JOBWEIGHTSUMMARY_DAL.Singleton_Instance;
            }
        }

        public static APPROVALWEIGHTSUMMARY_DAL APPROVALWEIGHTSUMMARY
        {
            get
            {
                return APPROVALWEIGHTSUMMARY_DAL.Singleton_Instance;
            }
        }

        public static ACTIVITYCONFIGLIST_DAL ACTIVITYACTIONSLIST
        {
            get
            {
                return ACTIVITYCONFIGLIST_DAL.Singleton_Instance;
            }
        }

        public static QUOTESEARCH_DAL QUOTESEARCH
        {
            get
            {
                return QUOTESEARCH_DAL.Singleton_Instance;
            }
        }
        public static QUOTEPIVOT_DAL QUOTEPIVOT
        {
            get
            {
                return QUOTEPIVOT_DAL.Singleton_Instance;
            }
        }
        public static ENQUIRYSCHEDULE_DAL ENQUIRYSCHEDULE
        {
            get
            {
                return ENQUIRYSCHEDULE_DAL.Singleton_Instance;
            }
        }   
  
        
    }
}