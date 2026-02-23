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
namespace MealsOnWheels.SPA.Components.Pages.Masters.City.BaseClass
{

    public class CityBase : CommonComponentBase
    {
        protected string pageTitle = "City Management";
        [Inject] protected ILogger<CityBase> logger { get; set; } = null!;

        [Inject] protected ICityApi cityApi { get; set; } = null!;
        protected List<CityResponseDto> cityList { get; set; } = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> cityStateContainer { get; set; } = null!;
        protected CustomDialog confirmDialogRef;
        protected CityResponseDto? selectedCity;

        protected long deCityId;

        protected int PageCount = 1;
        protected int totalRecords = 0;

        [Inject] protected IEntityTransferService transferService { get; set; } = null!;

        protected string searchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected Timer? debounceTimer;
        protected int debounceDelay = 100;
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            isAuthorized = HasPermission(PermissionEnums.ReadWrite.GetDescription(), ModuleSectionEnums.PageSettings.GetDescription());

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                try
                {
                    SessionServiceObj.RemoveSessionValue("ControlFilterData");
                    await LoadCityData();

                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
                }
                finally
                {
                    StateHasChanged();

                }
            }
        }
        private async Task LoadCityData()
        {
            try
            {
                LoadingService.ShowLoader();
                SearchPaginationRequest searchPaginationRequest = new()
                {
                    PaginationRequestDto = new PaginationRequest(),
                    Search = searchInput,
                    IsActive = isActive
                };
                await GetCityData(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  LoadCityData {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");

            }
            finally
            {
                StateHasChanged();
            }
        }
        private async Task GetCityData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchCityListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            cityList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            cityList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                else
                {
                    logger.LogError(result.Error, "Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.City {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  MealsOnWheels.SPA.Components.Pages.Masters.City {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }

        protected async Task<ServiceOperationPaginatedResult<List<CityResponseDto>, PaginationInformation>> FetchCityListData(SearchPaginationRequest cityListRequest)
        {
            return await cityApi.GetCityListWithFilter(cityListRequest ?? new SearchPaginationRequest());
        }

        protected async Task SelectedPage()
        {
            if (totalRecords == cityList.Count)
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
            await GetCityData(searchPaginationRequest!);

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
            await GetCityData(searchPaginationRequest);
        }
        protected void HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                debounceTimer?.Dispose();
                InvokeAsync(SearchCityByName);
                return;
            }
            if (searchInput.Length % 3 == 0)
            {
                debounceTimer?.Dispose();
                debounceTimer = new Timer(async _ =>
                {
                    await InvokeAsync(SearchCityByName);
                }, null, debounceDelay, Timeout.Infinite);
            }
        }
        protected async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                debounceTimer?.Dispose();
                await SearchCityByName();
            }
        }

        protected async Task SearchCityByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetCityData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
        }

      
        protected async Task EditCity(CityResponseDto city)
        {
            await transferService.SetAsync(city);
            Navigation.NavigateTo($"/add-City/0");
        }
        protected async Task ViewCityOnly(CityResponseDto city)
        {
            await transferService.SetAsync(city);
            Navigation.NavigateTo($"/add-city/1");
        }
        protected async Task CreateCity()
        {
            await transferService.ClearAsync<CityResponseDto>();
            Navigation.NavigateTo(PageRouteTo.AddCity.GetDescription());

        }


     
        protected void ShowDeleteConfirm(long emp)
        {
            deCityId = emp;
            var city = cityList.FirstOrDefault(x => x.Id == deCityId);
            if (city != null && city.Status == StatusType.InActiveStatus.GetDescription())
            {
                return;
            }
            confirmDialogRef!.Show();
        }


        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                await DeActiveCity(deCityId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                cityList = [];
                await GetCityData(searchPaginationRequest);
                StateHasChanged();
            }
        }
     
        protected async Task DeActiveCity(long cityId)
        {
            try
            {
                var data = await cityApi.DeactivateCity(new Models.Common.RequestIdModel() { Id = cityId });
                if (data.Success)
                {
                    string successMessage = ToastMessagesList.CityUpdated.GetDescription();
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                    });
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in DeActiveCity  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");

            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }


        }


        public async Task ToggleActive(ChangeEventArgs e)
        {
            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            _ = bool.TryParse(e.Value?.ToString(), out isActive);
            searchPaginationRequest.IsActive = isActive;
            cityList = [];
            await GetCityData(searchPaginationRequest);
        }
    }

}
