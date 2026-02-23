using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.Middlewares;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Login;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Security.Claims;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Security
{
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class LoginModel(ILoginApi loginApi, SessionService SessionServiceObj, ConfigurationOptions Config, ILogger<LoginModel> _Logger) : PageModel
    {
        protected ILoginApi LoginApi { get; set; } = loginApi;
        [BindProperty] public LoginModelDto loginModel { get; set; } = null!;
        [BindProperty] public bool isDisabled { get; set; } = false;
        
        public async Task<IActionResult> OnGet()
        {
            var IsUserValidated = SessionServiceObj.GetSessionValue("IsUserValidated");
            if (!string.IsNullOrEmpty(IsUserValidated) && Convert.ToBoolean(IsUserValidated))
            {
                return Redirect(PageRouteTo.Dashboard.GetDescription());
            }

            var ForgotPasswordSuccessStr = SessionServiceObj.GetSessionValue("ForgotPasswordSuccess");
            if (!string.IsNullOrWhiteSpace(ForgotPasswordSuccessStr))
            {
                ViewData["TriggerToastJS"] = "showToast('" + ForgotPasswordSuccessStr + "', 'success');";
                SessionServiceObj.RemoveSessionValue("ForgotPasswordSuccess");
            }

            var ResetPasswordSuccessStr = SessionServiceObj.GetSessionValue("ResetPasswordSuccess");
            if (!string.IsNullOrWhiteSpace(ResetPasswordSuccessStr))
            {
                ViewData["TriggerToastJS"] = "showToast('" + ResetPasswordSuccessStr + "', 'success');";
                SessionServiceObj.RemoveSessionValue("ResetPasswordSuccess");
            }

            SessionServiceObj.ClearSession();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            try
            {
                if (Request.Form != null)
                {
                    var action = Request.Form["action"];
                    if (string.IsNullOrEmpty(action))
                    {
                        ModelState.AddModelError("", "Invalid request, missing action.");
                        return Page();
                    }

                    if (Request.Form["action"] == "WinAuthLogin")
                    {
                        return await OnPostWinAuthClick();
                    }
                    else if (Request.Form["action"] == "ForgotPassword")
                    {
                        return OnPostForgotPassword();
                    }
                    else if (Request.Form["action"] == "Login")
                    {
                        if (!ModelState.IsValid || loginModel == null)
                        {
                            return Page();
                        }
                        bool rememberMe = Request.Form["RememberMe"] == "on";
                        ServiceOperationResult<UserLoginOtpResponse> result = await LoginApi.Login(loginModel);
                        if (result.Success)
                        {
                            return await HandleSuccessfulLogin(result, rememberMe);
                        }
                        else
                        {
                            ViewData["TriggerToastJS"] = "showToast('" + result.Error + "', 'error');";
                            return Page();
                        }
                    }
                    return RedirectToPage();
                }
                return Page();
            }
            catch (Exception ex)
            {
                _Logger.LogError(ex, "Error Occured in MealsOnWheels.SPA.Components.Pages.Security {Component} {Exception} | UserEmail:{Email}", "Security-LoginModel", MethodHelper.FormatException(ex), "userEmail");
                ViewData["TriggerToastJS"] = "showToast('An error occurred during login.', 'error');";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostWinAuthClick()
        {
            try
            {
                string EmailId = string.Empty;
                if (HttpContext.Request.Host.HasValue && (HttpContext.Request.Host.Value.Contains("192.168.10.115") || HttpContext.Request.Host.Value.Contains("localhost")))
                {
                    ////FOR DEBUG / QA ENVIRONMENT - STATIC USER IN DB
                    EmailId = "sjpkumar@q3tech.com";
                }
                else
                {
                    ////FOR CLIENT UAT ENVIRONMENT
                    EmailId = await GetEmailFromUsername();
                }
                if (string.IsNullOrWhiteSpace(EmailId))
                {
                    return Page();
                }
                var loginRequestModel = new LoginModelDto { EmailId = EmailId };
                var result = await LoginApi.LdapLogin(loginRequestModel);

                if (result != null && result.Success)
                {
                    return await HandleSuccessfulLogin(result, true);
                }
                else
                {
                    if (result != null && !string.IsNullOrWhiteSpace(result.Error))
                    {
                        ViewData["TriggerToastJS"] = "showToast('" + result.Error + "', 'success');";
                    }
                }
                return Page();
            }
            catch (Exception ex)
            {
                _Logger.LogError(ex, "Error Occured in MealsOnWheels.SPA.Components.Pages.Security {Component} {Exception} | UserEmail:{Email}", "Security-LoginModel", MethodHelper.FormatException(ex), "userEmail");
                ViewData["TriggerToastJS"] = "showToast('An error occurred during login.', 'error');";
                return Page();
            }
        }

        public IActionResult OnPostForgotPassword()
        {
            return Redirect(PageRouteTo.ForgetPassword.GetDescription());
        }

        private async Task<IActionResult> HandleSuccessfulLogin(ServiceOperationResult<UserLoginOtpResponse> result,bool rememberMe ,bool IsWinLogin = false)
        {
            SessionServiceObj.ClearSession();
            var UserLoginResponse = result.Payload ?? new UserLoginOtpResponse();
            if (IsValidUserLoginResponse(UserLoginResponse, IsWinLogin))
            {
                var loginCookieExpirationMinutes = Config.SessionConfiguration.LoginExpireInMinutes;
                var cookieClaims = CreateCookieClaimsAsync(UserLoginResponse);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    cookieClaims,
                    new AuthenticationProperties
                    {
                        AllowRefresh = false,
                        IsPersistent = rememberMe, // Make true for "Remember Me" functionality
                        IssuedUtc = DateTimeOffset.UtcNow,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(loginCookieExpirationMinutes)
                    });
                UpdateSessionValue(UserLoginResponse);
                SessionServiceObj.SetSessionValue("IsUserValidated", "true");
                SessionServiceObj.SetSessionValue("JustLoggined", "true");
                if (UserLoginResponse.UserData.Roles != null && UserLoginResponse.UserData.Roles.Any(x => x?.Name == "Kitchen"))
                {
                    return Redirect(PageRouteTo.ClientListReport.GetDescription());
                }
                if (UserLoginResponse.UserData.Roles != null && UserLoginResponse.UserData.Roles.Any(x => x?.Name.ToLower() == "dhb"))
                {
                    return Redirect(PageRouteTo.ReferralForm.GetDescription());
                }
                return Redirect(PageRouteTo.Client.GetDescription());
               
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result.Error))
                {
                    SessionServiceObj.SetSessionValue("ErrorMessage", result.Error);
                }
                return Page();
            }
        }

        private static bool IsValidUserLoginResponse(UserLoginOtpResponse response, bool IsWinLogin = false)
        {
            return response.EmailId != null && response.UserData.Roles != null && response.UserData.Roles.Count > 0;
        }

        private static ClaimsPrincipal CreateCookieClaimsAsync(UserLoginOtpResponse UserLoginResponse)
        {
            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(ClaimTypes.Name, UserLoginResponse.UserData.FullName.Trim()));
            identity.AddClaim(new Claim(ClaimTypes.Email, UserLoginResponse.UserData.Email.Trim()));
            identity.AddClaim(new Claim("authApiToken", UserLoginResponse.LoginToken));
            foreach (var role in UserLoginResponse.UserData.Roles)
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, role.Name));
            }
            return new ClaimsPrincipal(identity);
        }

        private void UpdateSessionValue(UserLoginOtpResponse UserLoginResponse)
        {
            var userJsonData = JsonConvert.SerializeObject(UserLoginResponse.UserData);
            var userRolesJsonData = JsonConvert.SerializeObject(UserLoginResponse.UserData.Roles);

            SessionServiceObj.SetSessionValue("UserData", userJsonData);
            SessionServiceObj.SetSessionValue("UserRoleData", userRolesJsonData);
            SessionServiceObj.SetSessionValue("UserEmail", UserLoginResponse.EmailId);
            SessionServiceObj.SetSessionValue("UserName", UserLoginResponse.UserData.FullName);
            SessionServiceObj.SetSessionValue("UserId", UserLoginResponse.UserData.UserId);
        }

        ////TODO: USE THIS METHOD FOR WINDOW USER LOGIN, ONCE CLIENT LDAP SERVER SETUP IS DONE
        private async Task<string> GetEmailFromUsername()
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    string WinUserName = HttpContext.User.Identity?.Name ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(WinUserName))
                    {
                        _Logger.LogError("{0} | {1} | GetUsername", "Security-LoginModel", $"STEP1 - WinUserName | {WinUserName}");
                        WinUserName = WinUserName.Split('\\')[^1];
                        _Logger.LogError("{0} | {1} | GetUsername", "Security-LoginModel", $"STEP1 - WinUserName Without Domain | {WinUserName}");

                        ServiceOperationResult<string> result = await LoginApi.GetLDAPUserDetail(WinUserName);
                        if (result.Success)
                        {
                            _Logger.LogError("{0} | {1} | GetUsername", "Security-LoginModel", "STEP2 - LOGIN API SUCCESS");
                            return result.Payload ?? string.Empty;
                        }
                        else
                        {
                            _Logger.LogError("{0} | {1} | GetUsername | {2}", "Security-LoginModel", "STEP2 - API FAILED", result.Error);
                        }
                    }
                    else
                    {
                        _Logger.LogError("{0} | {1} | GetUsername", "Security-LoginModel", "STEP1 - WinUserName | NO USER FOUND");
                    }
                }
                else
                {
                    _Logger.LogError("{0} | {1} | GetUsername", "Security-LoginModel", "STEP0 - No Windows OS");
                }
            }
            catch (Exception ex)
            {
                _Logger.LogError(ex, "{0} | GetUsername | EXCEPTION | {1}", "Security-LoginModel", MethodHelper.FormatException(ex));
            }
            return string.Empty;
        }
    }
}
