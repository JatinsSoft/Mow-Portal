using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.Middlewares;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.UserManagement;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;


namespace MealsOnWheels.SPA.Components.Layout
{
    partial class NavMenu
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;
        [Inject] protected IRoleApi RoleApi { get; set; } = null!;
        [Inject] SessionService SessionServiceObj { get; set; } = null!;
        [Inject] public ILogger<NavMenu> Logger { get; set; } = null!;
        private SwitchRoleDataDto SelectedUserRole { get; set; } = null!;
        protected RoleModulePermissionResponse RoleModulePermissionResponse { get; set; } = new RoleModulePermissionResponse();
        [Parameter] public EventCallback OnLayoutChanged { get; set; }
        private List<SwitchRoleDataDto> SelectedUserRoles { get; set; } = null!;
        private string clientClass = "";
        protected override void OnInitialized()
        {
            GetSessionValues();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                GetSessionValues();
                GetModulePermissionByRole();
                var isUserValidatedRaw = SessionServiceObj.GetSessionValue("JustLoggined");
                bool justLoggedIn = string.Equals(isUserValidatedRaw, "true", StringComparison.OrdinalIgnoreCase);

                var currentUrl = NavigationManager.Uri.ToLower();

                if (justLoggedIn)
                {
                    if (!currentUrl.Contains("/client"))
                    {
                        if (!SelectedUserRoles.Any(x => x?.Name.ToLower() == "dhb"))
                        {
                            // Redirect only if NOT already on /client
                            NavigationManager.NavigateTo("/client", forceLoad: true);
                        }
                        return; // Stop further code on this render
                    }
                    else
                    {
                        clientClass = "active";

                        // Clear it so it's not active on refresh
                        SessionServiceObj.RemoveSessionValue("JustLoggined");

                        StateHasChanged();
                    }
                }
                
            }
        }

        private bool IsParentActive(IEnumerable<string> routes)
        {
            var currentUri = Navigation.Uri.ToLowerInvariant().TrimEnd('/');
            return routes.Any(route =>
            {
                var targetRoute = Navigation.BaseUri.TrimEnd('/') + "/" + route.ToLowerInvariant().TrimStart('/');
                return currentUri.StartsWith(targetRoute, StringComparison.OrdinalIgnoreCase);
            });
        }

        private bool IsActiveRoute(string route)
        {
            var currentUri = Navigation.Uri.ToLowerInvariant().TrimEnd('/');
            var targetRoute = Navigation.BaseUri.TrimEnd('/') + "/" + route.ToLowerInvariant().TrimStart('/');
            return currentUri.StartsWith(targetRoute, StringComparison.OrdinalIgnoreCase);
        }

        public async Task HandleLayoutChange()
        {
            // Trigger any logic here if needed and then re-render
            if (SelectedUserRole != null && SelectedUserRole.Id != 0)
            {
                await GetModulePermissionByRole();
                StateHasChanged();
            }
        }

        private async Task GetModulePermissionByRole()
        {
            try
            {
                var roleModulePermissionRequest = new RoleModulePermissionRequest()
                {
                    RoleId = Convert.ToInt64(SessionServiceObj.GetSessionValue("RoleId"))//SelectedUserRole.Id
                };
                var ModulePermissionByRoleResult = await RoleApi.GetModulePermissionByRole(roleModulePermissionRequest) ?? new ServiceOperationResult<RoleModulePermissionResponse>();
                if (ModulePermissionByRoleResult.Success)
                {
                    RoleModulePermissionResponse = ModulePermissionByRoleResult.Payload ?? new RoleModulePermissionResponse();
                    if (RoleModulePermissionResponse.Modules != null && RoleModulePermissionResponse.Modules.Count > 0)
                    {
                        RoleModulePermissionResponse.Modules = RoleModulePermissionResponse.Modules
                            .Select(item =>
                            {
                                item.Permissions = item.Permissions?.Where(p => p.IsPermissionSelected).ToList() ?? [];
                                return item;
                            }).ToList();

                        SessionServiceObj.RemoveSessionValue("UserPermission");
                        var SelectedUserRolePermissionStr = JsonConvert.SerializeObject(RoleModulePermissionResponse);
                        SessionServiceObj.SetSessionValue("UserPermission", SelectedUserRolePermissionStr);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error Occured in MealsOnWheels.SPA.Component {Component} | {Exception}", "NavMenu", MethodHelper.FormatException(ex));
            }
        }

        private void GetSessionValues()
        {
            var UserRoleDataFromSession = SessionServiceObj.GetSessionValue("UserRoleData");
            SelectedUserRoles = JsonConvert.DeserializeObject<List<SwitchRoleDataDto>>(UserRoleDataFromSession) ?? new List<SwitchRoleDataDto>();
        }
    }
}