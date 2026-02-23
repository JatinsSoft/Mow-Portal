using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.OperationResult;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Services;
namespace MealsOnWheels.SPA.Components.Pages.Masters.Routes.BaseClass
{
    public class RoutesBase : CommonComponentBase
    {
        protected string pageTitle = "Route Management";
        [Inject] protected ILogger<RoutesBase> logger { get; set; } = null!;
        [Inject] protected IRoutesApi routesApi { get; set; } = null!;
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        protected List<RoutesResponseDto> routesDataList { get; set; } = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> routeStateContainer { get; set; } = null!;
        protected List<KitchenNameData> kitchenDataList { get; set; } = [];
        protected List<DhbNameData> dhbDataList { get; set; } = [];
        protected string searchInput { get; set; } = string.Empty;
        protected string searchKitchenInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected Timer? debounceTimer;
        protected int debounceDelay = 100;
        [Inject] protected IEntityTransferService transferService { get; set; } = null!;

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
                    SessionServiceObj.RemoveSessionValue("ControlFilterData");
                    await LoadRouteData();

                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
                }
               
            }
        }
        private async Task LoadRouteData()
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
                await GetAllKitchenDetails();
                await GetRouteData(searchPaginationRequest);

            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while loading route data.");

            }
          
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        private async Task GetAllKitchenDetails()
        {
            try
            {
                LoadingService.ShowLoader();
                var result = await kitchenApi.GetKitchenDetails(); 
                if (result.Success && result.Payload != null)
                {
                  
                    kitchenDataList = result.Payload
                        .Where(k => !string.IsNullOrEmpty(k.KitName)) 
                        .Select(k => new KitchenNameData { KitchenName = k.KitName! })
                        .DistinctBy(k => k.KitchenName) 
                        .ToList();
                }
                else
                {
                    kitchenDataList = new List<KitchenNameData>();
                    logger.LogError(result.Error, "Error occurred while fetching kitchen details.");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while fetching kitchen details.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }



        protected int totalRecords = 0;
        private async Task GetRouteData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchRouteListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                          
                            routesDataList.AddRange([.. result.Payload]);

                        }
                        else
                        {
                            routesDataList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                else
                {
                    logger.LogError(result.Error, "Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.Route {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  MealsOnWheels.SPA.Components.Pages.Masters.Route {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }

        public async Task SearchBykitchen()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                routesDataList = [];
                searchPaginationRequest.SearchByEntity = searchKitchenInput; 
                await GetRouteData(searchPaginationRequest);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while filtering routes by kitchen.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        protected async Task<ServiceOperationPaginatedResult<List<RoutesResponseDto>, PaginationInformation>> FetchRouteListData(SearchPaginationRequest routeListRequest)
        {
            return await routesApi.GetRouteListWithFilter(routeListRequest ?? new SearchPaginationRequest());
        }
        protected CustomDialog? ConfirmDialogRef;

        protected long deActiveRouteId;

        protected int PageCount = 1;
        protected async Task SelectedPage()
        {
            if (totalRecords == routesDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            PageCount++; 
            paginationRequest.PageNo = PageCount;
            searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput,
                IsActive = isActive
            };
            if (this.searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
            }
            await GetRouteData(searchPaginationRequest!);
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
            await GetRouteData(searchPaginationRequest);
        }
        protected void HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                debounceTimer?.Dispose();
                InvokeAsync(SearchRouteByName);
                return;
            }
            if (searchInput.Length % 3 == 0)
            {
                debounceTimer?.Dispose();
                debounceTimer = new Timer(async _ =>
                {
                    await InvokeAsync(SearchRouteByName);
                }, null, debounceDelay, Timeout.Infinite);
            }
        }
        protected async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                debounceTimer?.DisposeAsync();
                await SearchRouteByName();
            }
        }
        protected async Task SearchRouteByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetRouteData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
        }
        protected async Task Edit(RoutesResponseDto route)
        {
            await transferService.SetAsync(route);
            Navigation.NavigateTo($"/add-route/0");
          
        }
        protected async Task ViewRoute(RoutesResponseDto route)
        {
            await transferService.SetAsync(route);
            Navigation.NavigateTo($"/add-route/1");
        }
        protected async Task CreateRoute()
        {

            await transferService.ClearAsync<RoutesResponseDto>();
            Navigation.NavigateTo(PageRouteTo.AddRoute.GetDescription());

        }
        protected void ShowDeleteConfirm(long emp)
        {
            deActiveRouteId = emp;
            var route = routesDataList.FirstOrDefault(x => x.Id == deActiveRouteId);
            if (route != null && route.Status == StatusType.InActiveStatus.GetDescription())
            {
                return;
            }
            ConfirmDialogRef?.Show();
        }


        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                await DeActiveRoute(deActiveRouteId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                routesDataList = [];
                await GetRouteData(searchPaginationRequest);
                StateHasChanged();
            }
        }
        protected async Task DeActiveRoute(long routeId)
        {
            var data = await routesApi.DeactivateRoute(new Models.Common.RequestIdModel() { Id = routeId });
            if (data.Success)
            {
                string successMessage = ToastMessagesList.RoutesDeactivate.GetDescription();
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
            routesDataList = [];
            await GetRouteData(searchPaginationRequest);
        }
    }

}

