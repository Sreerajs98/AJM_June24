// Raz Muhammad Afridi Framework Version : ORM_2018_V6_1.00
// Last Generation Date : 1/29/2023 9:05:31 PM

using System;
using Microsoft.Data.SqlClient;

namespace Securities.DataAccessLogic
{
    public abstract class BASEDAL 
    {
        #region "Database Specific Validations "

        public static object CheckNull(int? colmn)
        {
            if (colmn.HasValue)
                return colmn;
            else
                return DBNull.Value;
        }
        public static object CheckNull(decimal? colmn)
        {
            if (colmn.HasValue)
                return colmn;
            else
                return DBNull.Value;
        }
        public static object CheckNull(DateTime? colmn)
        {
            if (colmn.HasValue)
                return colmn;
            else
                return DBNull.Value;
        }
        #endregion    


        public static void ValidateParameters(SqlParameterCollection parameters)
        {
            foreach (SqlParameter Parameter in parameters)
            {
                if (Parameter.Value == null)
                { Parameter.Value = DBNull.Value;
                }
            }
        }
        
    }
}
