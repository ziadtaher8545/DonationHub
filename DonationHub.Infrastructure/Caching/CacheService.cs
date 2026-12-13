using DonationHub.Application.Common.Caching;
using DonationHub.Domain.Common.Results;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DonationHub.Infrastructure.Caching
{
    internal class CacheService : ICacheService
    {








        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;
        private readonly CacheOptions _options;

        public CacheService(IMemoryCache memoryCache, IDistributedCache distributedCache, IOptions<CacheOptions> options)
        {
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
            _options = options.Value;
        }

        private async Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default)
        {
            await SetAsync(key, value, new DistributedCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(_options.SlidingExpirationMinutes))
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(_options.AbsoluteExpirationMinutes)),
               cancellationToken);
        }

        private async Task SetAsync<T>(string key, T value, DistributedCacheEntryOptions options, CancellationToken cancellationToken = default)
        {
            var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value, SerializerOptions));
            var memoryOptions = new MemoryCacheEntryOptions();
            if (options.SlidingExpiration.HasValue)
                memoryOptions.SetSlidingExpiration(options.SlidingExpiration.Value);
            if (options.AbsoluteExpirationRelativeToNow.HasValue)
                memoryOptions.SetAbsoluteExpiration(options.AbsoluteExpirationRelativeToNow.Value);
            //_memoryCache.Set(key, bytes, memoryOptions);
            await _distributedCache.SetAsync(key, bytes, options, cancellationToken);
        }
        private readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNamingPolicy = null,
            WriteIndented = false,
            AllowTrailingCommas = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };


        public async Task<Result<T>> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<Result<T>>> factory, CancellationToken cancellationToken = default)
        {
            //if (_memoryCache.TryGetValue(key, out byte[]? val))
            //    return JsonSerializer.Deserialize<T>(val!, SerializerOptions)!;

            var val = await _distributedCache.GetAsync(key, cancellationToken);
            if (val != null)
            {
                var options = new DistributedCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(_options.SlidingExpirationMinutes))
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(_options.AbsoluteExpirationMinutes));
                var memoryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(options.SlidingExpiration!.Value)
                    .SetAbsoluteExpiration(options.AbsoluteExpirationRelativeToNow!.Value);
                //_memoryCache.Set(key, val, memoryOptions);
                return JsonSerializer.Deserialize<T>(val, SerializerOptions)!;
            }


            var value = await factory(cancellationToken);
            if (value.IsFailure)
                return value;

            if (value.IsSuccess)
            {
                var options = new DistributedCacheEntryOptions()
                     .SetSlidingExpiration(TimeSpan.FromMinutes(_options.SlidingExpirationMinutes))
                     .SetAbsoluteExpiration(TimeSpan.FromMinutes(_options.AbsoluteExpirationMinutes));

                await SetAsync(key, value.Data, options, cancellationToken);
            }

            return value;
        }

        public async Task Remove(string key)
        {
            if (key == null) return;


            //_memoryCache.Remove(key);
            await _distributedCache.RemoveAsync(key);


        }



    }
}
