using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AJM.Entities
{
    public partial class INQUIRY 
    {  
        public INQUIRY GetClone()
        {
            return this.MemberwiseClone() as INQUIRY;
        }
    }
}
