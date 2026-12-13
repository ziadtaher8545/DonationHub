using DonationHub.Application.Common.Caching;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Caching
{


    public sealed class CacheVersionService : ICacheVersionService
    {
        private readonly ConcurrentDictionary<string, long> _versions = new();

        public long GetVersion(string resource)
            => _versions.GetOrAdd(resource, 1);


        public long IncrementVersion(string resource)
       => _versions.AddOrUpdate(resource, 2, (_, currentVersion) => checked(currentVersion + 1));



    }
}
