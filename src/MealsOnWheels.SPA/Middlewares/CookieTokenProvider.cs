namespace MealsOnWheels.SPA.Middlewares
{
    public class CookieTokenProvider(IHttpContextAccessor httpContextAccessor)
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public string? GetToken()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null)
            {
                var token = context.User.FindFirst("authApiToken")?.Value;
                return token;
            }
            return null;
        }
    }
}