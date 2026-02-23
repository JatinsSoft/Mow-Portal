using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Login;
using Microsoft.AspNetCore.Components;
using System.Security.Principal;
using System.DirectoryServices.AccountManagement;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using Microsoft.JSInterop;
using MealsOnWheels.SPA.Middlewares;

namespace MealsOnWheels.SPA.Components.Pages.Login.BaseClass
{
    public class LoginBase : CommonLayoutComponentBase
    {
        protected LoginModelDto loginModel = new();
        [Inject] ILoginApi LoginApi { get; set; } = null!;
        [Inject] StateContainer<UserLoginOtpResponse> UserLoginStateContainer { get; set; } = null!;
        [Inject] StateContainer<bool> IsFromLogin { get; set; } = null!;
        [Inject] SessionService LoginSuccessMessage { get; set; } = null!;
        [Inject] IHttpContextAccessor ContextAccessor { get; set; } = null!;

        protected override async Task OnInitializedAsync()
        {
            IsFromLogin.SetValue(true);
            StateHasChanged();
            await base.OnInitializedAsync();
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await TriggerJS.InvokeVoidAsync("invokeTogglePassword");
            }
        }

        protected async Task LoginExternalUser()
        {
            try
            {
                isDisabled = true;
                ServiceOperationResult<UserLoginOtpResponse> result = await LoginApi.Login(loginModel);
                if (result.Success)
                {
                    UserLoginOtpResponse UserLoginResponse = result.Payload ?? new UserLoginOtpResponse();

                    if (UserLoginResponse.EmailId != null && UserLoginResponse.LoginOtp != null && UserLoginResponse.LoginToken != null
                        && UserLoginResponse.UserData.Roles != null && UserLoginResponse.UserData.Roles.Count > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(result?.SuccessMessage))
                        {
                            LoginSuccessMessage.SetSessionValue("LoginResultSuccessMessage",result.SuccessMessage);
                        }
                        UserLoginStateContainer.SetValue(UserLoginResponse);
                        Navigation.NavigateTo(PageRouteTo.UserVerification.GetDescription());
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(result?.Error))
                    {
                        await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, result.Error)));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"An error occurred during login.")));
            }
            finally
            {
                isDisabled = false;
            }
        }

        protected async Task WinUserLogin()
        {
            isDisabled = true;
            await Task.Delay(1);
            string EmailId = "sjpkumar@q3tech.com";
            if (string.IsNullOrWhiteSpace(EmailId))
            {
                isDisabled = false;
                return;
            }
            var loginRequestModel = new LoginModelDto { EmailId = EmailId };
            var result = await LoginApi.LdapLogin(loginRequestModel);

            if (result.Success)
            {
                HandleSuccessfulLogin(result);
            }
            else if (!string.IsNullOrWhiteSpace(result?.Error))
            {
                await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, result.Error)));
            }

            isDisabled = false;
        }

        private async Task<string> GetEmailFromUsername()
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    string username = WindowsIdentity.GetCurrent().Name.Split('\\')[^1]; // Remove the domain part
                    using PrincipalContext context = new(ContextType.Machine);//ContextType.Domain
                    UserPrincipal user = UserPrincipal.FindByIdentity(context, username);
                    if (user != null)
                    {
                        return user.EmailAddress; // This may return null if no email found
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"An error occurred during login.")));
            }
            return string.Empty;
        }

        private void HandleSuccessfulLogin(ServiceOperationResult<UserLoginOtpResponse> result)
        {
            var UserLoginResponse = result.Payload ?? new UserLoginOtpResponse();
            if (IsValidUserLoginResponse(UserLoginResponse))
            {
                if (!string.IsNullOrWhiteSpace(result.SuccessMessage))
                {
                    LoginSuccessMessage.SetSessionValue("LoginResultSuccessMessage", result.SuccessMessage);
                }
                UserLoginStateContainer.SetValue(UserLoginResponse);
                Navigation.NavigateTo(PageRouteTo.Dashboard.GetDescription(), true);
            }
        }

        private static bool IsValidUserLoginResponse(UserLoginOtpResponse response)
        {
            return response.EmailId != null && response.LoginOtp != null && response.LoginToken != null
                && response.UserData.Roles != null && response.UserData.Roles.Count > 0;
        }

        protected void ForgotPassword()
        {
            if (!isDisabled)
            {
                Navigation.NavigateTo(PageRouteTo.ForgetPassword.GetDescription(), true);
            }
        }
    }
}