using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Config;
using MealsOnWheels.SPA.Middlewares;
using MealsOnWheels.SPA.OperationResult;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using System.Text.Json;

namespace MealsOnWheels.SPA.Components
{
    public class CommonComponentBase : ComponentBase
    {
        [Inject] protected NavigationManager Navigation { get; set; } = null!;
        [Inject] protected ConfigurationOptions Config { get; set; } = null!;
        [Inject] protected IJSRuntime TriggerJS { get; set; } = null!;
        [Inject][Parameter] public ToastService TriggerToastMessage { get; set; } = default!;
        [Inject] protected LoadingService LoadingService { get; set; } = null!;
        protected Operation SaveEditButton { get; set; }
        protected Operation ResetButton { get; set; }
        protected bool isDisabled = false;
        [Inject] protected SessionService SessionServiceObj { get; set; } = null!;
        [Inject] protected AuthorizationService AuthService { get; set; } = null!;
        [Inject] protected IPermissionService PermissionService { get; set; } = null!;
        protected bool isAddPermission { get; set; } = false;
        protected bool isEditPermission { get; set; } = false;
        protected bool isViewPermission { get; set; } = false;
        protected bool isAllActionDisabled { get; set; } = false;
        protected string SessionToastMessage { get; set; } = null!;
        protected long UserIdFromSession { get; set; } = 0!;
        protected int RoleIdFromSession { get; set; } = 0!;
        protected UserResponseData SessionUserData { get; set; } = null!;  
        protected bool isAuthorized { get; set; }
        protected override async Task OnInitializedAsync()
        {
            LoadingService.ShowLoader();
            var IsUserValidated = SessionServiceObj.GetSessionValue("IsUserValidated");
        
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var data = SessionServiceObj.GetSessionValue("UserData");
                if (!string.IsNullOrEmpty(data))
                {
                    SessionUserData = JsonSerializer.Deserialize<UserResponseData>(data) ?? new UserResponseData();
                    UserIdFromSession = SessionUserData.UserId!;
                }
                else
                {
                    SessionUserData = new UserResponseData();
                }

         //       await TriggerJS.InvokeVoidAsync("preventDoubleClick");
                SessionToastMessage = SessionServiceObj.GetSessionValue("SessionToastMessage");
                if (!string.IsNullOrWhiteSpace(SessionToastMessage))
                {
                    await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Success, SessionToastMessage)));
                    SessionServiceObj.RemoveSessionValue("SessionToastMessage");
                }
            }
        }

        protected bool HasPermission(string Permission, string ModuleSectionName)
        {
            return PermissionService.GetPermissions(Permission, ModuleSectionName);
        }

        protected async Task DownloadFileFromURL(string fileURL)
        {
            string baseURl = Directory.GetCurrentDirectory();
            fileURL = fileURL.Replace("\\", "/").Substring(baseURl.Length + 8);
            await TriggerJS.InvokeVoidAsync("FileUtil.downloadFile", fileURL);
        }
        protected async Task DownloadFileAsCsv<T>(T fileData, string fileName)
        {
            var base64Csv = await TriggerJS.InvokeAsync<string>("FileUtil.jsonToCsv", fileData);
            await TriggerJS.InvokeVoidAsync("FileUtil.saveAsFile", fileName, base64Csv);
        }
    }
}