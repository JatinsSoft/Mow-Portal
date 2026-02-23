using MealsOnWheels.SPA.ApiIntegration.Login;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.Middlewares;
using MealsOnWheels.SPA.OperationResult;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Security.Claims;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Security
{
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class SSOLoginModel : PageModel
    {
        private readonly ILoginApi _loginApi;//check if we can make it like login
        private readonly SessionService _sessionService;
        private readonly ILogger<SSOLoginModel> _logger;
        private readonly ConfigurationOptions _config;

        public SSOLoginModel(ILoginApi loginApi,SessionService sessionService,ILogger<SSOLoginModel> logger,ConfigurationOptions config)
        {
            _loginApi = loginApi;
            _sessionService = sessionService;
            _logger = logger;
            _config = config;
        }

        public IActionResult OnGet()
        {
            return RedirectToPage(PageRouteTo.Login.GetDescription());
        }
        public IActionResult OnGetLogin(string? returnUrl = "/")
        {
            _sessionService.ClearSession();
            _sessionService.SetSessionValue("SSOReturnUrl", returnUrl ?? "/");
            _sessionService.SetSessionValue("isSSOLogin","true");
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Page("/Security/SSOLogin", pageHandler: "Callback"),
                Items = { { "returnUrl", returnUrl ?? "/" } }
            };

            return Challenge(properties, OpenIdConnectDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> OnGetCallback()
        {
            try
            {
                var authenticateResult = await HttpContext.AuthenticateAsync(OpenIdConnectDefaults.AuthenticationScheme);
                if (!authenticateResult.Succeeded)
                {
                    _logger.LogError("Authentication failed: {Failure}", authenticateResult.Failure?.Message ?? "Unknown");
                    return RedirectToPage(PageRouteTo.Login.GetDescription());
                }
                var email = authenticateResult.Principal?.FindFirst("preferred_username")?.Value
                    ?? authenticateResult.Principal?.FindFirst(ClaimTypes.Email)?.Value
                    ?? authenticateResult.Principal?.FindFirst("email")?.Value
                    ?? authenticateResult.Principal?.FindFirst("upn")?.Value;

                if (string.IsNullOrEmpty(email))
                {
                    _logger.LogError("No email found in claims!");
                    return RedirectToPage(PageRouteTo.Login.GetDescription());
                }
                ServiceOperationResult<UserLoginOtpResponse> ssoUserResult = await _loginApi.GetSSOUserDetails(email);

                if (!ssoUserResult.Success || ssoUserResult.Payload == null)
                {
                    _logger.LogError("Failed to get user from API");
                    return RedirectToPage(PageRouteTo.Login.GetDescription());
                }
                var userResponse = ssoUserResult.Payload;
                if (userResponse.UserData?.Roles == null || !userResponse.UserData.Roles.Any())
                {
                    _logger.LogError("User has no roles");
                    return RedirectToPage(PageRouteTo.Login.GetDescription());
                }

                var cookieClaims = CreateCookieClaimsAsync(userResponse);
                var loginCookieExpirationMinutes = _config.SessionConfiguration.LoginExpireInMinutes;

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    cookieClaims,
                    new AuthenticationProperties
                    {
                        AllowRefresh = false,
                        IsPersistent = true,
                        IssuedUtc = DateTimeOffset.UtcNow,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(loginCookieExpirationMinutes)
                    });
                UpdateSsoSession(userResponse);
                _sessionService.SetSessionValue("IsUserValidated", "true");
                _sessionService.SetSessionValue("JustLoggined", "true");
                var roles = userResponse.UserData.Roles.Select(r => r.Name).ToList();
                string redirectUrl;
                if (roles.Any(r => r.Equals("Kitchen", StringComparison.OrdinalIgnoreCase)))
                {
                    redirectUrl = PageRouteTo.ClientListReport.GetDescription();
                }
                else
                {
                    redirectUrl = PageRouteTo.Client.GetDescription();
                }
                return LocalRedirect(redirectUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in SSO callback: {Message}", ex.Message);
                return RedirectToPage("/Security/Login");
            }
        }

        private static ClaimsPrincipal CreateCookieClaimsAsync(UserLoginOtpResponse userLoginResponse)
        {
            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(ClaimTypes.Name, userLoginResponse.UserData.FullName.Trim()));
            identity.AddClaim(new Claim(ClaimTypes.Email, userLoginResponse.UserData.Email.Trim()));
            identity.AddClaim(new Claim("authApiToken", userLoginResponse.LoginToken));

            foreach (var role in userLoginResponse.UserData.Roles)
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, role.Name));
            }

            return new ClaimsPrincipal(identity);
        }

        private void UpdateSsoSession(UserLoginOtpResponse userLoginResponse)
        {
            var userJsonData = JsonConvert.SerializeObject(userLoginResponse.UserData);
            var userRolesJsonData = JsonConvert.SerializeObject(userLoginResponse.UserData.Roles);

            _sessionService.SetSessionValue("UserData", userJsonData);
            _sessionService.SetSessionValue("UserRoleData", userRolesJsonData);
            _sessionService.SetSessionValue("UserEmail", userLoginResponse.EmailId);
            _sessionService.SetSessionValue("UserName", userLoginResponse.UserData.FullName);
            _sessionService.SetSessionValue("UserId", userLoginResponse.UserData.UserId);
        }
    }
}

