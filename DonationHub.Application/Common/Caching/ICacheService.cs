using DonationHub.Domain.Common.Results;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Caching
{
    public interface ICacheService
    {
        public Task<Result<T>> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<Result<T>>> factory, CancellationToken cancellationToken = default);
        Task Remove(string key);
    }
}
