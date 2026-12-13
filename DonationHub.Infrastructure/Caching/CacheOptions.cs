using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DonationHub.Infrastructure.Caching
{
    public class CacheOptions
    {
        [Range(1, 1440)]
        public int AbsoluteExpirationMinutes { get; set; } = 30;

        [Range(1, 1440)]
        public int SlidingExpirationMinutes { get; set; } = 5;
    }
}
