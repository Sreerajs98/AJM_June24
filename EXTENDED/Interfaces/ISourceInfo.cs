using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AJM.Entities
{
    public interface ISourceInfo
    {
        string SourceType { get; }
        string SourceCode { get; }
        int? SourceRev { get; }
        int? CurrentStatusId { get; } // building or phase status.
        int? FinanceStatusId { get; }       
    }
}

