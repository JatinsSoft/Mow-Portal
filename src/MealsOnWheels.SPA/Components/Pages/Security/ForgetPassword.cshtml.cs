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
    public class ForgetPasswordModel(ICommonApi CommonApi, SessionService SessionServiceObj) : PageModel
    {
        [BindProperty] public ForgetPasswordRequest ForgetPasswordRequest { get; set; } = new();
        public void OnGet()
        {
            var ForgotPasswordErrorStr = SessionServiceObj.GetSessionValue("ForgotPasswordError");
            if (!string.IsNullOrWhiteSpace(ForgotPasswordErrorStr))
            {
                ViewData["TriggerToastJS"] = "showToast('" + ForgotPasswordErrorStr + "', 'error');";
                SessionServiceObj.RemoveSessionValue("ForgotPasswordError");
            }
        }

        public async Task<IActionResult> OnPost()
        {
            if (Request.Form["action"] == "ForgetPassword")
            {
                return await ResetPassword();
            }
            else if (Request.Form["action"] == "NavigateToLogin")
            {
                return NavigateToLogin();
            }
            return RedirectToPage();
        }

        protected async Task<IActionResult> ResetPassword()
        {
            if (!ModelState.IsValid || ForgetPasswordRequest == null)
            {
                return Page();
            }
            ServiceOperationResult<bool> result = await CommonApi.ForgetPassword(ForgetPasswordRequest);
            if (result.Success)
            {
                if (!string.IsNullOrWhiteSpace(result.SuccessMessage))
                {
                    SessionServiceObj.SetSessionValue("ForgotPasswordSuccess", result.SuccessMessage);
                }
                return NavigateToLogin();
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

        protected IActionResult NavigateToLogin()
        {
            return Redirect(PageRouteTo.Login.GetDescription());
        }
    }
}