using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThiKT
{
    public class TinhTongChan
    {
        public int TinhTong(int n)
        {
            if (n < 1) return 0;
            int tong = 0;
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 == 0 && i % 8 != 0)
                {
                    tong += i;
                }
            }
            return tong;
        }
    }
}
