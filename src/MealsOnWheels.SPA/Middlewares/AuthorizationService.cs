using Microsoft.AspNetCore.Components.Authorization;

namespace MealsOnWheels.SPA.Middlewares
{
    public class AuthorizationService
    {
        private readonly AuthenticationStateProvider _authStateProvider;

        public AuthorizationService(AuthenticationStateProvider authStateProvider)
        {
            _authStateProvider = authStateProvider;
        }

        public async Task<bool> IsUserAuthenticated()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            var IsAuthenticated = authState.User.Identity?.IsAuthenticated;

            return IsAuthenticated ?? false;
        }
    }
}