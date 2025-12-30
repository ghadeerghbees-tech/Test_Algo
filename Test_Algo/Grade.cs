using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Algo
{
    public enum Grade
    {

        Failed = 0,      // راسب (المحصلة < 60)
        Good = 1,      // جيد (60 <= المحصلة < 75)
        Very_Good = 2, // جيد جدا (75 <= المحصلة < 85)
        Super= 3       // ممتاز (المحصلة >= 85)
    }
}
