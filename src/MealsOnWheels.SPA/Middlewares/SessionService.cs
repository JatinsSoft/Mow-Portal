namespace MealsOnWheels.SPA.Middlewares
{
    public class SessionService(IHttpContextAccessor httpContextAccessor)
    {
        public void SetSessionValue(string key, string value)
        {
            httpContextAccessor.HttpContext?.Session.SetString(key, value);
        }
        public void SetSessionValue(string key, int value)
        {
            httpContextAccessor.HttpContext?.Session.SetString(key, value.ToString());
        }
        public void SetSessionValue(string key, object value)
        {
            var dataJson = System.Text.Json.JsonSerializer.Serialize(value);
            httpContextAccessor.HttpContext?.Session.SetString(key, dataJson);
        }

        public string GetSessionValue(string key)
        {
            return httpContextAccessor.HttpContext?.Session.GetString(key) ?? "";
        }
        public int GetSessionValueAsInt(string key)
        {
            var session = httpContextAccessor.HttpContext?.Session;
            if (session == null) return 0;

            var data = session.GetString(key);
            return int.TryParse(data, out var result) ? result : 0;
        }
        public T? GetSessionValue<T>(string key) where T : class
        {
            var session = httpContextAccessor.HttpContext?.Session;
            if (session == null) return default(T)!;

            var dataJson = session.GetString(key);
            return dataJson is not null ? System.Text.Json.JsonSerializer.Deserialize<T>(dataJson) : default;
        }

        public void ClearSession()
        {
            ////FORCEFULLY DELETE SESSION COOKIES
            httpContextAccessor.HttpContext?.Response.Cookies.Delete(".AspNetCore.Session");
            httpContextAccessor.HttpContext?.Response.Cookies.Delete(".my.irm.authCookie");
            httpContextAccessor.HttpContext?.Session.Clear();
        }

        public void RemoveSessionValue(string key)
        {
            httpContextAccessor.HttpContext?.Session.Remove(key);
        }
    }
}