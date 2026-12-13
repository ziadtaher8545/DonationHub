using DonationHub.Application.Common.Caching;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Caching
{

    internal class CacheInvalidationService : ICacheInvalidationService
    {
        private readonly ICacheVersionService _versionService;


        public CacheInvalidationService(ICacheVersionService versionService, ICacheService cacheService)
        {
            _versionService = versionService;
        }

        public void InvalidateResource(string key)
        {
            _versionService.IncrementVersion(key);
        }

       

    }
}
