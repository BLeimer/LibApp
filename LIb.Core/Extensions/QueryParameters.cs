using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIb.Core.Extensions
{
    public class QueryParameters
    {
        public int PageSize { get; set; } = 25;
        public int PageNumber { get; set; } = 1;
        public string? OrderBy { get; set; }
        public bool Desc { get; set; }
    }
}
