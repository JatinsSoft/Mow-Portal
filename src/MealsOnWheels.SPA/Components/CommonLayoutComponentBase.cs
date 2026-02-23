using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.Middlewares;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components
{
    public class CommonLayoutComponentBase : LayoutComponentBase
    {
        [Inject] protected NavigationManager Navigation { get; set; } = null!;
        [Inject] protected ConfigurationOptions Config { get; set; } = null!;
        [Inject] protected IJSRuntime TriggerJS { get; set; } = null!;
        [Inject][Parameter] public ToastService TriggerToastMessage { get; set; } = default!;
        protected bool isDisabled = false;
        [Inject] protected SessionService SessionServiceObj { get; set; } = null!;
        [Inject] protected AuthorizationService AuthService { get; set; } = null!;

        protected override async Task OnInitializedAsync()
        {
            var IsUserValidated = SessionServiceObj.GetSessionValue("IsUserValidated");
            if ((!await AuthService.IsUserAuthenticated()) || string.IsNullOrEmpty(IsUserValidated) || !Convert.ToBoolean(IsUserValidated))
            {
                Navigation.NavigateTo(PageRouteTo.Logout.GetDescription(), true);
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await TriggerJS.InvokeVoidAsync("preventDoubleClick");
            }
        }
    }
}