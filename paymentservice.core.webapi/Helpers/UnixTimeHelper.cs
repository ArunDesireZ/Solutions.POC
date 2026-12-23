using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaymentService.Core.WebAPI.Helpers
{
    public static class UnixTimeHelper
    {
        /// <summary>  
        /// Converts DateTime to Unix time.  
        /// </summary>  
        public static long ToUnixTime(this DateTime time)
        {
            var totalSeconds = (long)(time.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;

            return totalSeconds;
        }
        /// <summary>  
        /// Converts Unix time to DateTime.  
        /// </summary>  
        public static DateTime ToDateTime(long unixTime)
        {
            return new DateTime(1970, 1, 1).Add(TimeSpan.FromSeconds(unixTime));
        }
    }
}
