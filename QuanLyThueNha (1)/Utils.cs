using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha
{
    public static class Utils
    {
        public static string GenerateId(string prefix)
        {
            return prefix + DateTime.Now.ToString("yyMMddHHmmss");
        }

        public static bool IsValidContractDuration(DateTime start, DateTime end)
        {
            return (end - start).TotalDays >= 180; // ít nhất 6 tháng
        }
    }
}
