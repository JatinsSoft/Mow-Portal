using Microsoft.AspNetCore.Authentication.Cookies;

namespace MealsOnWheels.SPA.Middlewares
{
    public interface ICookieValidatorService
    {
        Task ValidateAsync(CookieValidatePrincipalContext context);
    }
}