using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Login;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Login.BaseClass
{
    public class ResetPasswordBase : CommonLayoutComponentBase
    {
        [Inject] protected ICommonApi CommonApi { get; set; } = null!;
        protected ResetPasswordRequest ResetPasswordRequest = new();
        protected string PageHeading = "Reset Password";
        [Parameter][SupplyParameterFromQuery] public string Token { get; set; } = null!;
        [Parameter][SupplyParameterFromQuery] public string EmailId { get; set; } = null!;
        [Parameter][SupplyParameterFromQuery] public string IsFirstPassword { get; set; } = null!;
        [Parameter][SupplyParameterFromQuery] public string expiryDateTime { get; set; } = null!;
        protected bool IsLinkExpired = false;

        protected override async Task OnInitializedAsync()
        {
            if (!InValidLink() && (!await IsPasswordSuccess() || IsFirstPassword == "False" || IsFirstPassword == "false"))
            {
                ResetPasswordRequest.EmailId = EmailId;
                if (IsFirstPassword == "True" || IsFirstPassword == "true")
                {
                    PageHeading = "Create Password";
                }
            }
            else
            {
                IsLinkExpired = true;
                PageHeading = "Link Expired!";
                await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"Link Expired.")));
            }
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender && !IsLinkExpired)
            {
                await TriggerJS.InvokeVoidAsync("invokeTogglePassword");
                await TriggerJS.InvokeVoidAsync("invokeToggleConfirmPassword");
            }
        }

        protected async Task ResetPassword()
        {
            if (ResetPasswordRequest == null || string.IsNullOrWhiteSpace(ResetPasswordRequest.EmailId) || string.IsNullOrWhiteSpace(ResetPasswordRequest.Password) || string.IsNullOrWhiteSpace(ResetPasswordRequest.ConfirmPassword) || (ResetPasswordRequest.Password != ResetPasswordRequest.ConfirmPassword))
            {
                await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"Passwords are not matching.")));
            }
            else
            {
                ServiceOperationResult<bool> result = await CommonApi.ResetPassword(ResetPasswordRequest);
                if (result.Success)
                {
                    if (!string.IsNullOrWhiteSpace(result?.SuccessMessage))
                    {
                        await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Success, result.SuccessMessage)));
                        await Task.Delay(1000);
                    }
                    Navigation.NavigateTo(PageRouteTo.Login.GetDescription(), true);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(result?.Error))
                    {
                        await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, result.Error)));
                    }
                }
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
    }
}