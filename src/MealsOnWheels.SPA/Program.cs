using FluentValidation;
using MealsOnWheels.SPA.Components;
using MealsOnWheels.SPA.Components.Models.Masters.MealPrice;
using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.DI;
using MealsOnWheels.SPA.Middleware;
using MealsOnWheels.SPA.Middlewares;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using NLog.Web;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Load configuration options
var config = builder.Configuration.Get<ConfigurationOptions>() ?? new ConfigurationOptions();

// Configure services
var services = builder.Services;

services.AddSingleton(config);

DependancyInjector.RegisterServices(services, config);

// Add authentication
services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddMicrosoftIdentityWebApp(
    builder.Configuration.GetSection("AzureAd"),
    OpenIdConnectDefaults.AuthenticationScheme,
    cookieScheme: "MicrosoftSSOCookie")
.EnableTokenAcquisitionToCallDownstreamApi(new[] { builder.Configuration["Api:Scope"]! })
.AddInMemoryTokenCaches();
services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    options.Events = new OpenIdConnectEvents { };

});


services.AddRazorPages()
    .AddMicrosoftIdentityUI();
// Logging
builder.Logging.ClearProviders();
builder.Logging.SetMinimumLevel(LogLevel.Debug);
builder.Host.UseNLog();

var app = builder.Build();
var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};

// Trust Azure proxies
forwardedHeadersOptions.KnownNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();
app.UseForwardedHeaders();
// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();

// Register the encoding provider
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Map endpoints
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapRazorPages();
app.MapFallbackToPage("/Security/Login");

// Enable detailed errors
//app.ApiIntegration.GetRequiredService<CircuitOptions>().DetailedErrors = true;
app.Map("/warmup", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        await context.Response.WriteAsync("Warm!");
    });
});

await app.RunAsync();
