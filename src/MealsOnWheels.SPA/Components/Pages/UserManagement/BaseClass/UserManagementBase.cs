using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.ApiIntegration.UserManagement;
using MealsOnWheels.SPA.Components.Models.UserManagement;

namespace MealsOnWheels.SPA.Components.Pages.UserManagement.BaseClass
{
    public class UserManagementBase: CommonComponentBase
    {
        protected string pageTitle = "User Management";
        [Inject] protected ILogger<UserManagementBase> logger { get; set; } = null!;
        [Inject] protected IMowUserApi mowUserApi { get; set; } = null!;
        protected List<UserDetailsData> userDataList { get; set; } = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        protected string searchInput { get; set; } = string.Empty;
        protected bool isActive = true;
        protected bool isAscending = true;
        protected int pageCount = 1;
        protected int totalRecords = 0;
        protected CustomDialog? confirmDialogRef;
        protected UserDetailsData? selectedDeactivateUser;
        protected List<MowRoleData> roleDataList = [];
        protected Timer? debounceTimer;
        protected int debounceDelay = 100;
        [Inject] protected IEntityTransferService tServices { get; set; } = null!;
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                try
                {
                    SessionServiceObj.RemoveSessionValue("ControlFilterData");
                    await LoadUserData();
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error occurred in User Management during OnAfterRenderAsync: {Exception}", MethodHelper.FormatException(exception));
                }
                finally
                {
                    LoadingService.HideLoader();
                }
            }
        }
        private async Task LoadUserData()
        {
            try
            {
                LoadingService.ShowLoader();
                var searchRequest = new SearchPaginationRequest
                {
                    PaginationRequestDto = new PaginationRequest(),
                    Search = searchInput,
                    IsActive = isActive,
                };
                var userDataTask = GetUserData(searchRequest);
                var rolesDataTask = GetRoleList();
                await Task.WhenAll(userDataTask, rolesDataTask);
                StateHasChanged();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while loading user data and role list in User Management: {Exception}", MethodHelper.FormatException(exception));
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }
        private async Task GetRoleList()
        {
            try
            {
                var result = await mowUserApi.GetRolesAsync();
                if (result.Success)
                {
                    roleDataList = result.Payload ?? new List<MowRoleData>();
                }
                else
                {
                    logger.LogError("Error occurred while fetching roles: {Error}", result.Error);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while fetching roles: {Exception}", MethodHelper.FormatException(exception));
            }
        }

        private async Task GetUserData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                LoadingService.ShowLoader();
                var result = await FetchUserListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        userDataList.AddRange(result.Payload);
                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                    else
                    {
                        userDataList = new List<UserDetailsData>();
                    }
                    StateHasChanged();
                }
                else
                {
                    logger.LogError("Error occurred while fetching user data in User Management. API Error: {Error}", result.Error);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while fetching user data in User Management: {Exception}", MethodHelper.FormatException(exception));
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }
        protected async Task<ServiceOperationPaginatedResult<List<UserDetailsData>, PaginationInformation>> FetchUserListData(SearchPaginationRequest userListRequest)
        {

            return await mowUserApi.GetPaginatedUsers(userListRequest ?? new SearchPaginationRequest());
        }
        protected async Task SelectedPage()
        {
            if (totalRecords <= userDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            pageCount = pageCount + 1;
            paginationRequest.PageNo = pageCount;
            var searchRequest = new SearchPaginationRequest
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput,
                IsActive = isActive
            };
            await GetUserData(searchRequest);
        }
        protected async Task SelectedPageSize(int pageSize)
        {
            LoadingService.ShowLoader();
            paginationRequest = new PaginationRequest
            {
                PageSize = pageSize
            };
            var searchRequest = new SearchPaginationRequest
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput
            };
            await GetUserData(searchRequest);
            LoadingService.HideLoader();
        }
        protected void HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                debounceTimer?.Dispose();
                InvokeAsync(Search);
                return;
            }
            if (searchInput.Length % 3 == 0)
            {
                debounceTimer?.Dispose();
                debounceTimer = new Timer(async _ =>
                {
                    await InvokeAsync(Search);
                }, null, debounceDelay, Timeout.Infinite);
            }
        }
        protected async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                if (debounceTimer is IAsyncDisposable asyncDisposableTimer)
                {
                    await asyncDisposableTimer.DisposeAsync();
                }
                await Search();
            }
        }
        public async Task Search()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                userDataList = new List<UserDetailsData>();
                await GetUserData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while searching user data in User Management: {Exception}", MethodHelper.FormatException(exception));
            }
        }
        protected async Task CreateUser()
        {
            await tServices.ClearAsync<UserDetailsData>();
            Navigation.NavigateTo(PageRouteTo.AddUserManagement.GetDescription());
        }
        protected async Task EditUser(UserDetailsData userData)
        {
            await tServices.SetAsync(userData);
            Navigation.NavigateTo($"/add-usermanagement/0");
        }
        protected async Task ViewUser(UserDetailsData userData)
        {
            await tServices.SetAsync(userData);
            Navigation.NavigateTo($"/add-usermanagement/1");
        }
        protected void ShowDeleteConfirm(UserDetailsData userData)
        {
            if (confirmDialogRef != null)
            {
                selectedDeactivateUser = userData;
                confirmDialogRef.Show();
            }
        }
        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed && selectedDeactivateUser != null)
            {
                await ChangeUserStatus(selectedDeactivateUser);
                StateHasChanged();
            }
        }
        protected async Task ChangeUserStatus(UserDetailsData userData)
        {
            try
            {
                if (userData.IsActive != null && userData.IsActive == true)
                {
                    LoadingService.ShowLoader();
                    var result = await mowUserApi.DeactivateUser(new RequestIdModel { Id = userData.Id });
                    if (result.Success)
                    {
                        userDataList = new List<UserDetailsData>();
                        searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                        searchPaginationRequest.IsActive = isActive;
                        await GetUserData(searchPaginationRequest);
                        string successMessage = ToastMessagesList.UserDeactivated.GetDescription();
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                        });
                        logger.LogInformation("User Deactivated successfully.");
                    }
                    else
                    {
                        logger.LogError("Failed to deactivate user. Error: {Error}", result.Error);
                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while deactivating user.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        public async Task ToggleActive(ChangeEventArgs e)
        {
            pageCount = 1;
            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            bool.TryParse(e.Value?.ToString(), out isActive);
            searchPaginationRequest.IsActive = isActive;
            userDataList = [];
            await GetUserData(searchPaginationRequest);
        }
    }
}
