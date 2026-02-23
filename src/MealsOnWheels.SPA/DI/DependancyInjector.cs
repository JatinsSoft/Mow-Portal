using Blazored.LocalStorage;
using Blazored.SessionStorage;
using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData.Client;
using MealsOnWheels.Shared.Validators.Master.Ethnicity;
using MealsOnWheels.Shared.Validators.Master.SpecialInstructor;
using MealsOnWheels.SPA.ApiIntegration.Client;
using MealsOnWheels.SPA.ApiIntegration.ClientSequence;
using MealsOnWheels.SPA.ApiIntegration.Dashboard;
using MealsOnWheels.SPA.ApiIntegration.Login;
using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.ApiIntegration.PageSetting.Referrer;
using MealsOnWheels.SPA.ApiIntegration.Referral;
using MealsOnWheels.SPA.ApiIntegration.Report;
using MealsOnWheels.SPA.ApiIntegration.UserManagement;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Dashboard;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Masters.MealPrice;
using MealsOnWheels.SPA.Components.Models.Referral;
using MealsOnWheels.SPA.Components.Models.Reports;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.Handlers;
using MealsOnWheels.SPA.Middlewares;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Validators.Client;
using MealsOnWheels.SPA.Validators.Login;
using MealsOnWheels.SPA.Validators.Master;
using MealsOnWheels.SPA.Validators.Master.MealPrice;
using MealsOnWheels.SPA.Validators.PageSetting.Referrer;
using MealsOnWheels.SPA.Validators.Referral;
using MealsOnWheels.SPA.Validators.Report;
using MealsOnWheels.SPA.Validators.UserManagement;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Refit;

namespace MealsOnWheels.SPA.DI
{
    public static class DependancyInjector
    {
        public static void RegisterServices(IServiceCollection services, ConfigurationOptions config)
        {
            services.AddScoped<IEntityTransferService, EntityTransferService>();

            RegisterLoader(services);
            RegisterApiClients(services, config);
            RegisterModelValidators(services);
            RegisterHandler(services);
            RegisterViewComponents(services, config);
            RegisterStateContainers(services);
            RegisterAuthentication(services);
            RegisterSessionCookies(services, config);
            RegisterBlazorComponents(services);
        }

        private static void RegisterStateContainers(IServiceCollection services)
        {
            services.AddSingleton<StateContainer<int>>();
            services.AddScoped<StateContainer<RoleData>>();
            services.AddScoped<StateContainer<UserResponseData>>();
            services.AddSingleton<StateContainer<bool>>();
            services.AddSingleton<StateContainer<Tuple<bool, bool>>>();
            services.AddScoped<StateContainer<UserLoginOtpResponse>>();
            services.AddScoped<StateContainer<DashboardRequestFilter>>();
        }

        private static void RegisterViewComponents(IServiceCollection services, ConfigurationOptions config)
        {
            services.AddRazorComponents()
                .AddInteractiveServerComponents();
            services.AddBlazorBootstrap();
            services.AddServerSideBlazor()
                   .AddCircuitOptions(options => { options.DetailedErrors = config.ToggleSettings.DisplayStackTrace; });
            services.AddAntiforgery(options =>
            {
                options.Cookie.Name = "__RequestVerificationToken";
                options.HeaderName = "X-CSRF-TOKEN";
            });
            /*services.AddServerSideBlazor();
            services.Configure<CircuitOptions>(options =>
            {
                options.DetailedErrors = true;
            });*/
        }

        private static void RegisterHandler(IServiceCollection services)
        {
            services.AddScoped<ICookieValidatorService, CookieValidatorService>();
            services.AddScoped<CircuitHandler, GlobalCircuitHandler>();
            services.AddScoped<IPermissionService, PermissionService>();
        }

        private static void RegisterModelValidators(IServiceCollection services)
        {
            services.AddScoped<IValidator<LoginModelDto>, LoginValidator>();
            services.AddScoped<IValidator<RoleModulePermissionResponse>, RoleModulePermissionValidator>();
            services.AddScoped<IValidator<ReportDto>, ReportValidator>();
            services.AddScoped<IValidator<ForgetPasswordRequest>, ForgetPasswordValidator>();
            services.AddScoped<IValidator<ExitReasonsData>, ExitReasonsValidator>();
            services.AddScoped<IValidator<KitchenData>, KitchenValidator>();
            services.AddScoped<IValidator<DhbDto>, DhbValidator>();
            services.AddScoped<IValidator<ReferrerRequestDto>, ReferrerValidator>();
            services.AddScoped<IValidator<MealTypeRequestDto>, MealTypeValidator>();
            services.AddScoped<IValidator<CityResponseDto>, CityValidator>();
            services.AddScoped<IValidator<DriverAssociationRequestDto>, DriverAssociationValidator>();
            services.AddScoped<IValidator<SpecialInstructionResponseDto>, SpecialInstructorValidator>();
            services.AddScoped<IValidator<MealPriceRequestDto>, MealPriceValidator>();
            services.AddScoped<IValidator<EthnicityResponseDto>, EthnicityValidator>();
            services.AddScoped<IValidator<UserDetailsData>, UserManagementValidator>();
            services.AddScoped<IValidator<ClientDetailRequestDto>, ClientBasicDetailValidator>();
            services.AddScoped<IValidator<MealSubscriptionItemDto>, SmartqSubscriptionItemValidator>();
            services.AddScoped<IValidator<CallLogRequestDto>, CallLogValidators>();
            services.AddScoped<IValidator<RoutesDto>, RouteValidator>();
            services.AddScoped<IValidator<ReferralFormDto>, ReferralFormValidator>();

        }

        private static void RegisterApiClients(IServiceCollection services, ConfigurationOptions config)
        {
            RegisterRefit<IRoleApi>(config, services);
            RegisterRefit<ILoginApi>(config, services);
            RegisterRefit<ICommonApi>(config, services);
            RegisterRefit<IReportApi>(config, services);
            RegisterRefit<IDashboardApi>(config, services);
            RegisterRefit<IkitchenApi>(config, services);
            RegisterRefit<IDhbApi>(config, services);
            RegisterRefit<IReferrerApi>(config, services);
            RegisterRefit<IExitReasonsApi>(config, services);
            RegisterRefit<IRoutesApi>(config, services);
            RegisterRefit<IDriverAssociationApi>(config, services);
            RegisterRefit<IMealTypeApi>(config, services);
            RegisterRefit<IDriverAssociationApi>(config, services);
            RegisterRefit<ISpecialInstructionApi>(config, services);
            RegisterRefit<IMealPriceApi>(config, services);
            RegisterRefit<IEthnicityApi>(config, services);
            RegisterRefit<ICityApi>(config, services);
            RegisterRefit<IClientApi>(config, services);
            RegisterRefit<IClientSequenceApi>(config, services);
            RegisterRefit<IReportApi>(config, services);
            RegisterRefit<ILoginApi>(config, services);
            RegisterRefit<IMowUserApi>(config, services);
            RegisterRefit<IReferralApi>(config, services);
        }

        private static void RegisterRefit<T>(ConfigurationOptions config, IServiceCollection services) where T : class
        {
            BaseApiSettings? apiSettings = config.Integrations.Api;
            int expireInSeconds = config.AuthConfiguration.ExpireInSeconds;
            if (apiSettings != null && !string.IsNullOrEmpty(apiSettings.URL))
            {
                services.AddTransient<JwtDelegatingHandler>();
                services.AddRefitClient<T>().ConfigureHttpClient(c =>
                {
                    c.BaseAddress = new Uri(apiSettings.URL);
                    c.DefaultRequestHeaders.Add(AppConstants.ApiHeaders.ApiKey, apiSettings.ApiSecret);
                    c.DefaultRequestHeaders.Add(AppConstants.ApiHeaders.ApiClient, apiSettings.ApiClient);
                    c.Timeout = TimeSpan.FromMinutes(20);
                }).AddHttpMessageHandler<JwtDelegatingHandler>();
            }
        }

        private static void RegisterAuthentication(IServiceCollection services)
        {
            services.AddBlazoredSessionStorage();
            services.AddCascadingAuthenticationState();
            services.AddScoped<AuthenticationStateProvider, ServerAuthenticationStateProvider>();
            services.AddScoped<AuthorizationService>();

            services.AddAuthentication(options =>
            {
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.SlidingExpiration = true;
                options.LoginPath = "/";
                options.LogoutPath = "/logout";
                options.Cookie.Name = ".my.irm.authCookie";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                ////USE BELOW CODE FOR PRODUCTION
                //options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                //options.Cookie.IsEssential = true;
                //options.Cookie.SameSite = SameSiteMode.Strict;//
                options.Events = new CookieAuthenticationEvents
                {
                    OnValidatePrincipal = context =>
                    {
                        var cookieValidatorService = context.HttpContext.RequestServices.GetRequiredService<ICookieValidatorService>();
                        return cookieValidatorService.ValidateAsync(context);
                    }
                };
            });
            services.AddAuthorization();
        }

        private static void RegisterSessionCookies(IServiceCollection services, ConfigurationOptions config)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<CookieTokenProvider>();
            services.AddScoped<SessionService>();
            // Session and caching
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(config.SessionConfiguration.ExpireInMinutes);
                ////USE BELOW CODE FOR PRODUCTION
                //options.Cookie.HttpOnly = true;       // Prevent JavaScript access
                //options.Cookie.IsEssential = true;   // Required for session management
                //options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Use HTTPS
                //options.Cookie.SameSite = SameSiteMode.Strict; // Protect against CSRF
            });
            services.AddDistributedMemoryCache();
        }

        private static void RegisterBlazorComponents(IServiceCollection services)
        {
            services.AddBlazoredLocalStorage();
            services.AddRazorPages(options =>
            {
                options.RootDirectory = "/Components/Pages";
            });
            services.AddServerSideBlazor();
            services.AddRazorComponents()
                .AddInteractiveServerComponents();
        }

        private static void RegisterLoader(IServiceCollection services)
        {
            services.AddScoped<LoadingService>();
        }
    }
}