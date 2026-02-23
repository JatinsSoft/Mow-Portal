using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.UserManagement;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.UserManagement.BaseClass
{
    public class RoleBase : CommonComponentBase
    {
        [Inject] protected IRoleApi RoleApi { get; set; } = null!;
        protected List<RoleData> lstRoleData { get; set; } = [];
        [Inject] StateContainer<RoleData> RoleDataStateContainer { get; set; } = null!;
        [Inject] StateContainer<bool> IsViewRole { get; set; } = null!;
        protected string SearchValue { get; set; } = string.Empty;
        public PaginationInformation Pagination { get; set; } = new PaginationInformation();
        public PaginationRequest PaginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest SearchPaginationRequest { get; set; } = new SearchPaginationRequest();

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            isAddPermission = HasPermission(PermissionEnums.Add.GetDescription(), ModuleSectionEnums.RoleManagement.GetDescription());
            isEditPermission = HasPermission(PermissionEnums.Edit.GetDescription(), ModuleSectionEnums.RoleManagement.GetDescription());
            isViewPermission = HasPermission(PermissionEnums.View.GetDescription(), ModuleSectionEnums.RoleManagement.GetDescription());
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                SessionServiceObj.RemoveSessionValue("ControlFilterData");
                SearchPaginationRequest = new SearchPaginationRequest()
                {
                    PaginationRequestDto = PaginationRequest,
                    Search = SearchValue
                };
                await GetPaginatedRoleData(SearchPaginationRequest);
                LoadingService.HideLoader();
            }
        }

        protected async Task GetPaginatedRoleData(SearchPaginationRequest SearchPaginationRequest)
        {
            var response = await RoleApi.GetPaginatedRoleList(SearchPaginationRequest) ?? new ServiceOperationPaginatedResult<List<RoleData>, PaginationInformation>();
            if (response.Success)
            {
                lstRoleData = response.Payload ?? [];
                Pagination = response.Pagination ?? new PaginationInformation();

                StateHasChanged();
            }
            else
            {
                Console.WriteLine(response.Error);
            }
        }

        protected async Task SelectedPage(int page)
        {
            LoadingService.ShowLoader();
            PaginationRequest.PageNo = page;
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = PaginationRequest,
                Search = SearchValue,
            };
            await GetPaginatedRoleData(searchPaginationRequest);
            LoadingService.HideLoader();
        }

        protected async Task SelectedPageSize(int pageSize)
        {
            LoadingService.ShowLoader();
            PaginationRequest = new PaginationRequest
            {
                PageSize = pageSize
            };
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = PaginationRequest,
                Search = SearchValue
            };
            await GetPaginatedRoleData(searchPaginationRequest);
            LoadingService.HideLoader();
        }

        protected void Create()
        {
            RoleDataStateContainer.ClearValue();
            IsViewRole.SetValue(false);
            Navigation.NavigateTo(PageRouteTo.AddEditRole.GetDescription(), true);
        }

        protected void Edit(RoleData RoleDataParam)
        {
            RoleDataStateContainer.SetValue(RoleDataParam);
            IsViewRole.SetValue(false);
            Navigation.NavigateTo(PageRouteTo.AddEditRole.GetDescription());
        }

        protected void View(RoleData RoleDataParam)
        {
            RoleDataStateContainer.SetValue(RoleDataParam);
            IsViewRole.SetValue(true);
            Navigation.NavigateTo(PageRouteTo.ViewRole.GetDescription());
        }

        protected async Task SearchRole()
        {
            LoadingService.ShowLoader();
            SearchPaginationRequest.PaginationRequestDto = PaginationRequest;
            SearchPaginationRequest.Search = SearchValue;
            await GetPaginatedRoleData(SearchPaginationRequest);
            LoadingService.HideLoader();
        }

        protected async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await SearchRole();
            }
        }
    }
}
