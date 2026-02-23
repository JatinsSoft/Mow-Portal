using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.Middlewares;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Login;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Security
{
    public class ResetPasswordModel(ICommonApi CommonApi, SessionService SessionServiceObj) : PageModel
    {
        [BindProperty] public ResetPasswordRequest ResetPasswordRequest { get; set; } = new();
        public string PageHeading { get; set; } = null!;
        public string ResetButton { get; set; } = null!;
        public string EmailId { get; set; } = null!;
        private string IsFirstPassword { get; set; } = null!;
        private string expiryDateTime { get; set; } = null!;
        public bool IsLinkExpired { get; set; } = false;
        private bool IsResendLink { get; set; } 


        public async Task OnGet()
        {
            GetQueryStringValues();
            if (!InValidLink() && (!await IsPasswordSuccess() || IsFirstPassword == "False" || IsFirstPassword == "false"))
            {
                ResetPasswordRequest.EmailId = EmailId;
                UpdateButtonLabelText();
            }
            else
            {
                IsLinkExpired = true;
                IsResendLink = true;
                PageHeading = ButtonLabelText.LinkExpired.GetDescription();
            }
        }

        public async Task<IActionResult> OnPost()
        {
            ViewData["btnDisable"] = "disableButton(true);";
            GetQueryStringValues();
            ResetPasswordRequest.EmailId = EmailId;
            if (Request.Form["action"] == "ResendLink")
            {
                return await ResendLink();
            }
            else if (Request.Form["action"] == "NavigateToLogin")
            {
                return Redirect(PageRouteTo.Login.GetDescription());
            }
            else
            {
                return await ResetPassword();
            }
        }

        protected async Task<IActionResult> ResetPassword()
        {
            if (ResetPasswordRequest == null || string.IsNullOrWhiteSpace(ResetPasswordRequest.EmailId) || string.IsNullOrWhiteSpace(ResetPasswordRequest.Password) || string.IsNullOrWhiteSpace(ResetPasswordRequest.ConfirmPassword) || (ResetPasswordRequest.Password != ResetPasswordRequest.ConfirmPassword))
            {
                ViewData["TriggerToastJS"] = "showToast('" + ToastMessagesList.PasswordsNotMatching.GetDescription() + "', 'error');";
            }
            else
            {
                ServiceOperationResult<bool> result = await CommonApi.ResetPassword(ResetPasswordRequest);
                if (result.Success)
                {
                    if (!string.IsNullOrWhiteSpace(result.SuccessMessage))
                    {
                        SessionServiceObj.SetSessionValue("ResetPasswordSuccess", result.SuccessMessage);
                    }
                    return Redirect(PageRouteTo.Login.GetDescription());
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(result.Error))
                    {
                        ViewData["TriggerToastJS"] = "showToast('" + result.Error + "', 'error');";
                    }
                }
            }
            UpdateButtonLabelText();
            ViewData["btnDisable"] = "disableButton(false);";
            return Page();
        }

        protected async Task<bool> IsPasswordSuccess()
        {
            ServiceOperationResult<bool> result = await CommonApi.FirstPasswordCheck(EmailId);
            if (result.Success)
            {
                return result.Payload;
            }
            else
            {
                return false;
            }
        }

        protected bool InValidLink()
        {
            if (expiryDateTime != null)
            {
                long currentDateTime = DateTime.Now.Ticks;
                if (currentDateTime > Convert.ToInt64(expiryDateTime))
                {
                    return true;
                }
            }
            return false;
        }

        private void GetQueryStringValues()
        {
            EmailId = Convert.ToString(Request.Query["EmailId"]);
            IsFirstPassword = Convert.ToString(Request.Query["IsFirstPassword"]);
            expiryDateTime = Convert.ToString(Request.Query["expiryDateTime"]);
        }

        private void UpdateButtonLabelText()
        {
            if (IsFirstPassword == "True" || IsFirstPassword == "true")
            {
                PageHeading = ButtonLabelText.CreatePasswordLabel.GetDescription();
                ResetButton = ButtonLabelText.CreatePasswordLabel.GetDescription();
            }
            else
            {
                PageHeading = ButtonLabelText.ResetPasswordLabel.GetDescription();
                ResetButton = ButtonLabelText.ResetPasswordLabel.GetDescription();
            }
        }

        protected async Task<IActionResult> ResendLink()
        {
            if (string.IsNullOrWhiteSpace(EmailId))
            {
                ViewData["TriggerToastJS"] = "showToast('Email Id cannot be blank.', 'error');";

            }
            var ForgetPasswordRequest = new UserEmailRequest { EmailId = EmailId };
            ServiceOperationResult<bool> result = await CommonApi.ForgetPassword(ForgetPasswordRequest);
            if (result.Success)
            {
                if (!string.IsNullOrWhiteSpace(result.SuccessMessage))
                {
                    SessionServiceObj.SetSessionValue("ForgotPasswordSuccess", result.SuccessMessage);
                }
                return Redirect(PageRouteTo.Login.GetDescription());
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result.Error))
                {
                    SessionServiceObj.SetSessionValue("ForgotPasswordError", result.Error);
                }
                return RedirectToPage();
            }
        }       
    }
}