using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components;
using System.Security.Claims;

namespace MealsOnWheels.SPA.Middlewares
{
    public class CookieValidatorService : ICookieValidatorService
    {
        public CookieValidatorService()
        {
        }

        public async Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            if (context.Scheme.Name != CookieAuthenticationDefaults.AuthenticationScheme)
            {
                return; // Skip validation for other cookie schemes
            }
            ClaimsIdentity? claimsIdentity = context.Principal?.Identity as ClaimsIdentity;       
            if (claimsIdentity?.Claims == null || !claimsIdentity.Claims.Any())
            {
                await HandleUnauthorizedRequest(context);
            }
        }

        private static Task HandleUnauthorizedRequest(CookieValidatePrincipalContext context)
        {
            context.RejectPrincipal();
            context.HttpContext.Session.Clear();
            context.HttpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
            return context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}