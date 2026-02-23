using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.Middlewares;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace MealsOnWheels.SPA.Handlers
{
    public class JwtDelegatingHandler(CookieTokenProvider tokenProvider, IHttpContextAccessor httpContextAccessor, ConfigurationOptions configuration) : DelegatingHandler
    {
        private readonly CookieTokenProvider _cookieTokenProvider = tokenProvider;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly ConfigurationOptions _configuration = configuration;
        private readonly HttpClient _httpClient = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            /*var token = _cookieTokenProvider.GetToken();
            bool isTokenExpired = CheckTokenExpiry(token!);
            if (isTokenExpired)
            {
                var newJwtToken = await GetNewJwtToken();
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newJwtToken);
            }
            else
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }*/
            return await base.SendAsync(request, cancellationToken);
        }

        public static bool CheckTokenExpiry(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                if (jwtToken.ValidTo < DateTime.UtcNow)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<string> GetNewJwtToken()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null)
            {
                var emailId = context.User.FindFirst(ClaimTypes.Email)?.Value;
                var userClaims = context.User;
                if (string.IsNullOrWhiteSpace(emailId) || userClaims == null || userClaims.Identity == null)
                {
                    return string.Empty;
                }
                var apiUrl = _configuration.Integrations.Api?.URL ?? string.Empty;
                var apiSecret = _configuration.Integrations.Api?.ApiSecret ?? string.Empty;
                var refreshTokenUrl = _configuration.Integrations.Api?.RefreshTokenApi ?? string.Empty;
                var requestUrl = $"{apiUrl}{string.Format(refreshTokenUrl, emailId)}";

                _httpClient.DefaultRequestHeaders.Add("Api-Key", apiSecret);
                var response = await _httpClient.PostAsync(requestUrl, null);
                if (response.IsSuccessStatusCode)
                {
                    string newJwtToken = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(newJwtToken))
                    {
                        var existingauthApiTokenClaim = userClaims.FindFirst("authApiToken");
                        if (existingauthApiTokenClaim != null)
                        {
                            // Optionally: Update a claim (remove existing, add new)
                            var identity = (ClaimsIdentity)userClaims.Identity;
                            identity.RemoveClaim(existingauthApiTokenClaim);
                            identity.AddClaim(new Claim("authApiToken", newJwtToken));

                        }
                    }
                    return newJwtToken;
                }
            }
            return string.Empty;
        }
    }
}