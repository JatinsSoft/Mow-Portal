using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.Middlewares;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Login;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Security
{
    public class UserVerificationModel(ICommonApi CommonApi, SessionService SessionServiceObj, ConfigurationOptions Config) : PageModel
    {
        [BindProperty] public UserLoginOtpModel OtpModel { get; set; } = new();
        public string LoginOtp { get; set; } = null!;
        public int ResendOtpDelay { get; set; } = 0!;
        public string SendButtonText { get; set; } = "Resend Otp";
        ServiceOperationResult<UserLoginOtpResponse> UserLoginOtpResponse = new();

        public async Task<IActionResult> OnGet()
        {
            if (HttpContext.User == null || HttpContext.User.Identity == null || !HttpContext.User.Identity.IsAuthenticated)
            {
                SessionServiceObj.ClearSession();
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

            var IsUserValidated = SessionServiceObj.GetSessionValue("IsUserValidated");
            if (string.IsNullOrEmpty(IsUserValidated))
            {
                return Redirect(PageRouteTo.Login.GetDescription());
            }
            else if (Convert.ToBoolean(IsUserValidated))
            {
                return Redirect(PageRouteTo.Dashboard.GetDescription());
            }
            else
            {
                GetSessionConfigValues();
                return Page();
            }
        }

        public async Task<IActionResult> OnPost()
        {
            GetSessionConfigValues();
            //Processing the form submission based on button Action
            if (Request.Form["action"] == "NavigateToLogin")
            {
                return NavigateToLogin();
            }
            else if (Request.Form["action"] == "ResendUserOtp")
            {
                await ResendUserOtp();
            }
            else
            {
                if (!ModelState.IsValid)
                {
                    ViewData["ErrorMessage"] = "Incorrect OTP. Please enter the correct OTP.";
                    return Page();
                }
                return ValidateUserOtp();
            }
            return Page();
        }

        protected IActionResult NavigateToLogin()
        {
            return Redirect(PageRouteTo.Login.GetDescription());
        }

        protected IActionResult NavigateToDashboard()
        {
            HttpContext.Session.SetString("IsUserValidated", "true");
            return Redirect(PageRouteTo.Dashboard.GetDescription());
        }

        protected async Task<IActionResult> ResendUserOtp()
        {
            //Simulating OTP send API call
            UserEmailRequest UserEmailRequest = new()
            {
                EmailId = SessionServiceObj.GetSessionValue("UserEmail")
            };
            UserLoginOtpResponse = await CommonApi.GenerateLoginOtp(UserEmailRequest);

            if (UserLoginOtpResponse.Success)
            {
                if (!string.IsNullOrWhiteSpace(UserLoginOtpResponse.SuccessMessage))
                {
                    ViewData["TriggerToastJS"] = "showToast('" + UserLoginOtpResponse.SuccessMessage + "', 'success');";
                }
                LoginOtp = UserLoginOtpResponse.Payload?.LoginOtp ?? string.Empty;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(UserLoginOtpResponse.Error))
                {
                    ViewData["TriggerToastJS"] = "showToast('" + UserLoginOtpResponse.Error + "', 'error');";
                }
            }

            return Redirect(PageRouteTo.Login.GetDescription());
        }

        protected IActionResult ValidateUserOtp()
        {
            //Concatenate the OTP digits from OtpModel
            string UserOtpInput = $"{OtpModel.Otp1Val}{OtpModel.Otp2Val}{OtpModel.Otp3Val}{OtpModel.Otp4Val}{OtpModel.Otp5Val}{OtpModel.Otp6Val}";

            //Validate the entered OTP
            if (UserOtpInput == LoginOtp)
            {
                SessionServiceObj.SetSessionValue("IsUserValidated", "true");
                return NavigateToDashboard();
            }
            else
            {
                ViewData["TriggerToastJS"] = "showToast('Incorrect OTP. Please enter the correct OTP.', 'error');";
                return Page();
            }
        }

        private void GetSessionConfigValues()
        {
            LoginOtp = SessionServiceObj.GetSessionValue("LoginOtp");
            ResendOtpDelay = Config.OtpConfiguration.ResendOtpDelay;
        }
    }
}