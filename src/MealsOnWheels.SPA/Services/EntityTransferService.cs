using Blazored.SessionStorage;
using System.Text.Json;

namespace MealsOnWheels.SPA.Services
{
    public class EntityTransferService : IEntityTransferService
    {
        private class Entry
        {
            public object Value { get; set; } = default!;
            public DateTime ExpirationTime { get; set; }
        }

        private readonly Dictionary<Type, Entry> _data = new();
        private readonly ISessionStorageService _sessionStorage;
        private const string KeyPrefix = "EntityTransfer_";

        public EntityTransferService(ISessionStorageService sessionStorage)
        {
            _sessionStorage = sessionStorage;
        }

        public async Task SetAsync<T>(T value, TimeSpan? expiration = null)
        {
            var type = typeof(T);

            // In‑memory
            _data[typeof(T)] = new Entry
            {
                Value = value!,
                ExpirationTime = DateTime.UtcNow + (expiration ?? TimeSpan.FromMinutes(10))
            };

            // Session storage
            var payload = new
            {
                Value = value,
                ExpirationTime = DateTime.UtcNow + (expiration ?? TimeSpan.FromMinutes(10))
            };
            
           await  _sessionStorage.SetItemAsync($"{KeyPrefix}{type.FullName}", payload);
        }


        public async Task<T?> GetAsync<T>()
        {
            var type = typeof(T);

            // Try in‑memory first
            if (_data.TryGetValue(typeof(T), out var entry))
            {
                if (DateTime.UtcNow <= entry.ExpirationTime)
                {
                    return (T)entry.Value;
                }
                _data.Remove(typeof(T)); // Expired
            }

            // 2️⃣ Try session storage
            var key = $"{KeyPrefix}{type.FullName}";

            if (await _sessionStorage.ContainKeyAsync(key))
            {
                var stored = await _sessionStorage.GetItemAsync<JsonElement>(key);

                if (stored.TryGetProperty("ExpirationTime", out var jsExp) && DateTime.TryParse(jsExp.GetString(), out var exp) &&
                    exp >= DateTime.UtcNow)
                {
                    // rehydrate
                    var valueJson = stored.GetProperty("Value").GetRawText();
                    var value = JsonSerializer.Deserialize<T>(valueJson)!;

                    // repopulate in‑memory so next Get is fast
                    _data[type] = new Entry { Value = value!, ExpirationTime = exp };

                    return value;
                }

                // expired in session → remove
                await _sessionStorage.RemoveItemAsync(key);
            }
            return default;
        }

        public async Task ClearAsync<T>()
        {
            var type = typeof(T);
            _data.Remove(type);

            await _sessionStorage.RemoveItemAsync($"{KeyPrefix}{type.FullName}");
        }

    }
}
