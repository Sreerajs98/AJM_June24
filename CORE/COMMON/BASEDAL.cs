/*------------------------------------------------
  Author Name: Raz Muhammad Afridi.
  Framework Version : ORM_2024_V8 
  Last Updated : 1/20/2026 9:48:59 AM
--------------------------------------------------*/

using System;
using Microsoft.Data.SqlClient;

namespace AJM.DataAccessLogic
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
