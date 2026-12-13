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



       


        

        //private readonly IMemoryCache _cache;
        private readonly IDistributedCache _cache;
        private readonly CacheOptions _options;

        public CacheService(IDistributedCache cache, IOptions<CacheOptions> options)
        {
            
            _cache = cache;
            _options = options.Value;
        }

        private async Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default)
        {
            await SetAsync(key, value, new DistributedCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromMinutes(30)).SetAbsoluteExpiration(TimeSpan.FromHours(1)),
               cancellationToken);
        }

        private async Task SetAsync<T>(string key, T value, DistributedCacheEntryOptions options, CancellationToken cancellationToken = default)
        {
            var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value, SerializerOptions));

            await _cache.SetAsync(key, bytes, options, cancellationToken);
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
            var val = await _cache.GetAsync(key, cancellationToken);
            if (val != null)
            {
                return JsonSerializer.Deserialize<T>(val, SerializerOptions)!;
            }


            var value = await factory(cancellationToken);
            if (value.IsFailure)
                return value;

            if (value.IsSuccess)
            {
                var options = new DistributedCacheEntryOptions()
                     .SetSlidingExpiration(TimeSpan.FromMinutes(30))
                     .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                await SetAsync(key, value.Data, options, cancellationToken);
            }

            return value;
        }

        public async Task Remove(string key)
        {
            if (key == null) return;


            await _cache.RemoveAsync(key);


        }



    }
}
