using AJM.DataAccessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AJM.Extended.Utils
{
    public class PIM_Helpers
    {
        public static int? GetCurrentYear()
        {
            string query = @"   select Format(getDate(), 'yy')";
            return int.Parse(MISC_DAL.GetByExecuteScaler(query).ToString());
        }
    }
}
