using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MealsOnWheels.SPA.Components.Models.Common.MultiSelectData;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
namespace MealsOnWheels.SPA.Components.Pages.Masters.Kitchen.BaseClass
{
    public class KitchenBase : CommonComponentBase
    {
        protected string pageTitle = "Kitchen Management";
        [Inject] protected ILogger<KitchenBase> logger { get; set; } = null!;
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        protected List<KitchenData> kitchenDataList { get; set; } = [];
        protected List<DhbNameData> dhbDataList { get; set; } = [];
        protected List<Item> dhbNamesList = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> kitchenStateContainer { get; set; } = null!;
        protected string searchInput { get; set; } = string.Empty;
        protected string searchDhbInput { get; set; } = string.Empty;
        protected bool isActive = true;
        protected bool isAscending = true;
        protected int pageCount = 1;
        protected int totalRecords = 0;
        protected CustomDialog? confirmDialogRef;
        protected KitchenData? selectedKitchen;
        protected Timer? debounceTimer;
        protected int debounceDelay = 100;

        [Inject] protected IEntityTransferService tServices { get; set; } = null!;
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
                    await LoadKitchenData();

                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
                }
                finally
                {
                    LoadingService.HideLoader();
                }
            }
        }
        private async Task LoadKitchenData()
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
                await Task.WhenAll(GetAllDhbDetails(), GetKitchenData(searchRequest));
                StateHasChanged();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
            LoadingService.HideLoader();
        }

        private async Task GetAllDhbDetails()
        {
            try
            {
                LoadingService.ShowLoader();
                var result = await kitchenApi.Get();
                if (result.Success && result.Payload != null)
                {
                    dhbDataList = result.Payload.Select(k => new DhbNameData { DhbName = k.DhbName }).ToList();

                }
                else
                {
                    dhbDataList = new List<DhbNameData>();
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.Template {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  MealsOnWheels.SPA.Components.Pages.Masters.Template {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        private async Task GetKitchenData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                LoadingService.ShowLoader();
                var result = await FetchKitchenListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        kitchenDataList.AddRange(result.Payload);
                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                    else
                    {
                        kitchenDataList = new List<KitchenData>();
                    }
                    StateHasChanged();
                }
                else
                {
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.Template {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  MealsOnWheels.SPA.Components.Pages.Masters.Template {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }
        protected async Task<ServiceOperationPaginatedResult<List<KitchenData>, PaginationInformation>> FetchKitchenListData(SearchPaginationRequest dhbListRequest)
        {

            return await kitchenApi.GetPaginatedKitchenList(dhbListRequest ?? new SearchPaginationRequest());
        }
        protected async Task SelectedPage()
        {
            if (totalRecords <= kitchenDataList.Count)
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
                SearchByEntity = searchDhbInput,
                IsActive = isActive
            };
            await GetKitchenData(searchRequest);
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
            await GetKitchenData(searchRequest);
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
            if (searchInput.Length % 3==0)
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
                kitchenDataList = new List<KitchenData>();
                await GetKitchenData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
        }
        public async Task SearchBydhb()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                kitchenDataList = [];
                searchPaginationRequest.SearchByEntity = searchDhbInput;
                await GetKitchenData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
        }
        protected async Task CreateKitchen()
        {
            await tServices.ClearAsync<KitchenData>();
            Navigation.NavigateTo(PageRouteTo.AddKitchen.GetDescription());
        }
        protected async Task EditKitchenAsync(KitchenData kitchen)
        {
            await tServices.SetAsync(kitchen);
            Navigation.NavigateTo($"/add-kitchen/0");
        }
        protected async Task ViewKitchen(KitchenData kitchen)
        {
            await tServices.SetAsync(kitchen);
            Navigation.NavigateTo($"/add-kitchen/1");
        }
        protected void ShowDeleteConfirm(KitchenData kitchenData)
        {
            if (confirmDialogRef != null)
            {
                selectedKitchen = kitchenData;
                confirmDialogRef.Show();
            }
        }
        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed && selectedKitchen != null)
            {
                await ChangeKitchenStatus(selectedKitchen);
                StateHasChanged();
            }
        }
        protected async Task ChangeKitchenStatus(KitchenData kitchenData)
        {
            try
            {
                if (kitchenData.Status != null && kitchenData.Status.Equals(StatusType.ActiveStatus.GetDescription(), StringComparison.OrdinalIgnoreCase))
                {
                    LoadingService.ShowLoader();
                    var result = await kitchenApi.DeactivateKitchen(new RequestIdModel { Id = kitchenData.Id });
                    if (result.Success)
                    {
                        kitchenDataList = new List<KitchenData>();
                        searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                        searchPaginationRequest.IsActive = isActive;
                        await GetKitchenData(searchPaginationRequest);
                        string successMessage = ToastMessagesList.KitchenDeactivated.GetDescription();
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                        });
                        logger.LogInformation("Kitchen ID status updated successfully.");
                    }
                    else
                    {
                        logger.LogError("Failed to deactivate kitchen. Error: {Error}", result.Error);
                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while deactivating kitchen.");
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
            kitchenDataList = [];
            await GetKitchenData(searchPaginationRequest);
        }
    }
}


