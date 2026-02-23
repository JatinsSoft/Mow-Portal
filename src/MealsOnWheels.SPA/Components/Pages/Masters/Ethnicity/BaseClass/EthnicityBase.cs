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

namespace MealsOnWheels.SPA.Components.Pages.Masters.Ethnicity.BaseClass
{
    public class EthnicityBase : CommonComponentBase
    {
        protected string pageTitle = "Ethnicty Management";
        [Inject] protected ILogger<EthnicityBase> logger { get; set; } = null!;

        [Inject] protected IEthnicityApi ethnicityApi { get; set; } = null!;
        protected List<EthnicityResponseDto> ethnicityDataList { get; set; } = [];
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> ethnicityStateContainer { get; set; } = null!;

        protected string searchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected int totalRecords = 0;
        protected long deActiveEthencityId;
        protected CustomDialog? confirmDialogRef;
        protected int pageCount = 1;
        protected Timer? debounceTimer;
        protected int debounceDelay = 100;
        [Inject] protected IEntityTransferService tService { get; set; } = null!;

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
                    await LoadEthnicityData();

                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in OnAfterRenderAsync Data {Exception}", MethodHelper.FormatException(exception));
                }
                finally
                {
                    LoadingService.HideLoader();
                }
            }
        }

        private async Task LoadEthnicityData()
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
                await GetEthnicityData(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in Load Ethnicity Data {Exception}", MethodHelper.FormatException(exception));
            }
            finally
            {
                StateHasChanged();
            }
        }

        private async Task GetEthnicityData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchEthnicityListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            ethnicityDataList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            ethnicityDataList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                else
                {
                    logger.LogError("Error Occurred in GetEthnicityData Data");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in GetEthnicityData Data {Exception}", MethodHelper.FormatException(exception));
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }

        protected async Task<ServiceOperationPaginatedResult<List<EthnicityResponseDto>, PaginationInformation>> FetchEthnicityListData(SearchPaginationRequest ethnicityListRequest)
        {
            return await ethnicityApi.EthnicityListWithFilter(ethnicityListRequest ?? new SearchPaginationRequest());
        }

        protected async Task Edit(EthnicityResponseDto data)
        {
           await tService.SetAsync(data);

            Navigation.NavigateTo("/add-ethnicity/0");
        }
        protected async Task ViewEthnicityOnly(EthnicityResponseDto data)
        {
            await tService.SetAsync(data);
        
            Navigation.NavigateTo("/add-ethnicity/1");
        }
        protected async Task CreateEthnity()
        {
            await tService.ClearAsync<EthnicityResponseDto>();
            Navigation.NavigateTo("/add-ethnicity");
        }
        public async Task ToggleActive(ChangeEventArgs e)
        {
            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            _ = bool.TryParse(e.Value?.ToString(), out isActive);
            searchPaginationRequest.IsActive = isActive;
            ethnicityDataList = [];
            await GetEthnicityData(searchPaginationRequest);
        }
        protected void ShowDeleteConfirm(long refId)
        {
            deActiveEthencityId = refId;
            confirmDialogRef!.Show();
        }

        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                LoadingService.ShowLoader();
                await DeleteEthnicity(deActiveEthencityId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                ethnicityDataList = [];
                await GetEthnicityData(searchPaginationRequest);
            }
        }

        protected async Task DeleteEthnicity(long id)
        {
            try
            {
                var data = await ethnicityApi.DeleteEthnicity(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success)
                {
                    string successMessage = ToastMessagesList.EthnicityDeleted.GetDescription();
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                    });
                }
            }
            catch (Exception exception) {
                logger.LogError(exception, "Error Occurred in SearchEthnicityByName Data {Exception}", MethodHelper.FormatException(exception));
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }

        protected void HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                debounceTimer?.Dispose();
                InvokeAsync(SearchEthnicityByName);
                return;
            }
            if (searchInput.Length % 3 == 0)
            {
                debounceTimer?.Dispose();
                debounceTimer = new Timer(async _ =>
                {
                    await InvokeAsync(SearchEthnicityByName);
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
                await SearchEthnicityByName();
            }
        }
        protected async Task SearchEthnicityByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetEthnicityData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in SearchEthnicityByName Data {Exception}", MethodHelper.FormatException(exception));
            }
        }

        protected async Task SelectedPage()
        {
            if (totalRecords == ethnicityDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            paginationRequest.PageNo = pageCount + 1;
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
            await GetEthnicityData(searchPaginationRequest!);

        }
    }
}
