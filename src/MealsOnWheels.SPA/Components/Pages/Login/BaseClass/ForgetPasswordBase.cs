using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Login;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Login.BaseClass
{
    public class ForgetPasswordBase : CommonLayoutComponentBase
    {
        [Inject] protected ICommonApi CommonApi { get; set; } = null!;
        protected ForgetPasswordRequest ForgetPasswordRequest = new();

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }

        protected async Task ResetPassword()
        {
            isDisabled = true;
            ServiceOperationResult<bool> result = await CommonApi.ForgetPassword(ForgetPasswordRequest);
            if (result.Success)
            {
                if (!string.IsNullOrWhiteSpace(result?.SuccessMessage))
                {
                    await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Success, result.SuccessMessage)));
                }
                await Task.Delay(1000);
                isDisabled = false;
                NavigateToLogin();
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Error))
                {
                    await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, result.Error)));
                }
                isDisabled = false;
            }
        }

        protected void NavigateToLogin()
        {
            if (!isDisabled)
            {
                Navigation.NavigateTo(PageRouteTo.Login.GetDescription(), true);
            }
        }
    }
}