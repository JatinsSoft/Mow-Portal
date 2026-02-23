using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components.Web;


namespace MealsOnWheels.SPA.Components.Pages.Masters.Dhb.BaseClass
{
    public class DhbBase : CommonComponentBase
    {
        protected string pageTitle = "Dhb Management";
        [Inject] protected ILogger<DhbBase> logger { get; set; } = null!;

        [Inject] protected IDhbApi dhbApi { get; set; } = null!;
        protected List<DhbResponse> dhbDataList { get; set; } = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> dhbStateContainer { get; set; } = null!;
        [Inject] protected IEntityTransferService tService { get; set; } = null!;
        protected string searchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected CustomDialog? confirmDialogRef;
        protected long deActiveDhbId;
        protected int pageCount = 1;
        protected int totalRecords = 0;
        protected Timer? debounceTimer;
        protected int debounceDelay = 100;
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            isAuthorized = HasPermission(PermissionEnums.ReadWrite.GetDescription(), ModuleSectionEnums.SiteHandlers.GetDescription());
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                try
                {
                    await LoadDhbData();

                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");
                }
                finally
                {
                    StateHasChanged();
                }
            }
        }
        private async Task LoadDhbData()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest = new()
                {
                    PaginationRequestDto = new PaginationRequest(),
                    Search = searchInput,
                    IsActive = isActive
                };
                await GetDhbData(searchPaginationRequest);
            
            }
            catch(Exception exception)
            {
                logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");

            }
            finally
            {
                StateHasChanged();
            }
        }
        private async Task GetDhbData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchIndustriesListData(paginationRequest);
                totalRecords= result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            dhbDataList.AddRange([.. result.Payload]);
                        } else {
                            dhbDataList = [.. result.Payload];
                        }
                       
                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while GetDhbData");
            }
            finally {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }
          
        }

        protected async Task<ServiceOperationPaginatedResult<List<DhbResponse>, PaginationInformation>> FetchIndustriesListData(SearchPaginationRequest dhbListRequest)
        {
            return await dhbApi.GetDhbListWithFilter(dhbListRequest ?? new SearchPaginationRequest());
        }

        protected async Task SelectedPage()
        {
            if (totalRecords == dhbDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            paginationRequest.PageNo = pageCount+1;
            searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput,
                IsActive = isActive
            };
            if (searchPaginationRequest != null)
            {
                searchPaginationRequest!.SearchParameterDto = searchPaginationRequest.SearchParameterDto;
            }
            await GetDhbData(searchPaginationRequest!);
 
        }
        protected async Task Sorting(string property)
        {
            if (_currentSortColumn == property)
            {
                isAscending = !isAscending;
            }
            else
            {
                _currentSortColumn = property;
                isAscending = true;
            }
            string sortOrder = isAscending ? "ASC" : "DESC";
            string sortByColumns = $"{_currentSortColumn} {sortOrder}";
            if (searchPaginationRequest == null)
            {
                searchPaginationRequest = new SearchPaginationRequest
                {
                    PaginationRequestDto = new PaginationRequest()
                };
            }
            if (searchPaginationRequest.PaginationRequestDto == null)
            {
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest
                {
                    PageNo = 1,
                    PageSize = 20
                };
            }
            searchPaginationRequest.PaginationRequestDto.SortByColumns = sortByColumns;
            searchPaginationRequest.PaginationRequestDto.PageNo = 1;
            await GetDhbData(searchPaginationRequest);
        }
        protected void HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                debounceTimer?.Dispose();
                InvokeAsync(SearchDhbByName);
                return;
            }
            if (searchInput.Length % 2 == 0)
            {
                debounceTimer?.Dispose();
                debounceTimer = new Timer(async _ =>
                {
                    await InvokeAsync(SearchDhbByName);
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
                await SearchDhbByName();
            }
        }

        protected async Task SearchDhbByName()
        {
            try
            {
                if (string.IsNullOrEmpty(searchInput))
                {
                    LoadingService.ShowLoader();
                }
                searchPaginationRequest.PaginationRequestDto = paginationRequest; 
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetDhbData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while SearchDhbByName");
            }
        }

        protected async Task Edit(DhbResponse dhbData)
        {
            await tService.SetAsync(dhbData);
            Navigation.NavigateTo($"/add-district/0");
        }
        protected async Task ViewDHBOnly(DhbResponse dhbData)
        {
            await tService.SetAsync(dhbData);
            Navigation.NavigateTo($"/add-district/1");
        }
        protected async Task CreateDhb()
        {
            await tService.ClearAsync<DhbResponse>();
            Navigation.NavigateTo(PageRouteTo.AddDhb.GetDescription());
        }

        protected void ShowDeleteConfirm(long emp)
        {

            deActiveDhbId = emp;
            var dhb = dhbDataList.FirstOrDefault(x => x.Id == deActiveDhbId);
            if (dhb != null && dhb.Status == StatusType.InActiveStatus.GetDescription())
            {
                return;
            }
            confirmDialogRef!.Show();
        }

        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                await DeActiveDhb(deActiveDhbId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                dhbDataList = [];
                await GetDhbData(searchPaginationRequest);
                StateHasChanged();
            }
        }
        protected async Task DeActiveDhb(long dhbId)
        {
            LoadingService.ShowLoader();
            var data = await dhbApi.DeactivateDhb(new Models.Common.RequestIdModel() { Id = dhbId });
            if (data.Success)
            {
                string successMessage = ToastMessagesList.DhbDeactivated.GetDescription();
                await InvokeAsync(() =>
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                });
            }
            LoadingService.HideLoader();
            StateHasChanged();

        }
        public async Task ToggleActive(ChangeEventArgs e)
        {
            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            _ = bool.TryParse(e.Value?.ToString(), out isActive);
            searchPaginationRequest.IsActive = isActive;
            dhbDataList = [];
            await GetDhbData(searchPaginationRequest);
        }
    }

}
