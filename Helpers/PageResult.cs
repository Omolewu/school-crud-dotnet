using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace school.Helpers
{
    public class PageResult<T>
    {
       public  IEnumerable<T> Items { get; set; } = new List<T>();
       public  int TotalCount { get; set; }
    }
}