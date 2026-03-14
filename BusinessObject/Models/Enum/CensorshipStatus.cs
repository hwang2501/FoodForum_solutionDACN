using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models.Enum
{
    public enum CensorshipStatus
    {
        Pending = -1,
        NotCensored = 0,
        Censored = 1,
        Deleted = 2,
    }
}
