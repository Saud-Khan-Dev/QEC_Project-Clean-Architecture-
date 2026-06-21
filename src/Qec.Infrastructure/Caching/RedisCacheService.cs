using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using ucar.nc2.dataset.transform;

public class RedisCacheService(IDistributedCache distributedCache) : ICacheService
{
  public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
  {
    var cachedValue = await distributedCache.GetStringAsync(key, cancellationToken);
    if (cachedValue is null)
    {
      return null;
    }
    return JsonConvert.DeserializeObject<T>(cachedValue);
  }

  public async Task<T?> GetAsync<T>(string key, Func<Task<T?>> factory, CancellationToken cancellationToken = default) where T : class
  {
    var cachedValue = await GetAsync<T>(key, cancellationToken);
    if (cachedValue is not null)
    {
      return cachedValue;
    }
    var res = await factory();
    if (res is not null)
    {
      await SetAsync<T>(key, res, cancellationToken, null);
    }
    return res;
  }

  public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
  {
    await distributedCache.RemoveAsync(key, cancellationToken);
  }

  public async Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default, TimeSpan? ttl = null) where T : class
  {
    var cacheValue = JsonConvert.SerializeObject(value);

    var options = new DistributedCacheEntryOptions();
    if (ttl.HasValue)
    {
      options.AbsoluteExpirationRelativeToNow = ttl;
    }

    await distributedCache.SetStringAsync(
        key,
        cacheValue,
        options,
        cancellationToken
    );
  }


}