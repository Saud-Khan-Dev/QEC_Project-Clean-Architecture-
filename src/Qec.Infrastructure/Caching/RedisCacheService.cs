using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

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

  public async Task<T?> GetAsync<T>(string key, Func<Task<T>> factory, CancellationToken cancellationToken = default) where T : class
  {
    var cachedValue = await GetAsync<T>(key, cancellationToken);
    if (cachedValue is not null)
    {
      return cachedValue;
    }

    cachedValue = await factory();
    await SetAsync<T>(key, cachedValue, cancellationToken);
    return cachedValue;
  }

  public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
  {
    await distributedCache.RemoveAsync(key, cancellationToken);
  }

  public async Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default) where T : class
  {
    var cacheValue = JsonConvert.SerializeObject(value);

    await distributedCache.SetStringAsync(
        key,
        cacheValue,
        cancellationToken
    );
  }
}