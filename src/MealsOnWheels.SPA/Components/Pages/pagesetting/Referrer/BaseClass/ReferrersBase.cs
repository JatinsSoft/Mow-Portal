using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.PageSetting.Referrer;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components.Web;
using DocumentFormat.OpenXml.Wordprocessing;

namespace MealsOnWheels.SPA.Components.Pages.pagesetting.Referrer.BaseClass
{
    public class ReferrersBase : CommonComponentBase
    {
        protected string pageTitle = "Referrer Management";
        [Inject] protected ILogger<ReferrersBase> logger { get; set; } = null!;
        [Inject] protected IReferrerApi referrerApi { get; set; } = null!;
        protected List<ReferrerResponseDto> referrerDataList { get; set; } = [];
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> referrerStateContainer { get; set; } = null!;

        protected string searchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected int totalRecords = 0;
        protected long deActiveReferrerId;
        protected CustomDialog? confirmDialogRef;
        protected int pageCount = 1;
        [Inject] protected IEntityTransferService tService { get; set; } = null!;
        protected Timer? debounceTimer;
        protected int debounceDelay = 100;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            isAuthorized = HasPermission(PermissionEnums.ReadWrite.GetDescription(), ModuleSectionEnums.PageSettings.GetDescription());

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    await LoadReferrerData();

                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred while OnAfterRenderAsync .");
                }
                finally
                {
                      LoadingService.HideLoader();
                }
            }
        }
        private async Task LoadReferrerData()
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
                await GetReferrerData(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in LoadReferrerData ", "Application", MethodHelper.FormatException(exception));
            }
            finally
            {
                StateHasChanged();
            }
        }

        private async Task GetReferrerData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchIndustriesListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            referrerDataList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            referrerDataList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                } 
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Occurred while GetReferrerData.");

            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }
        protected async Task<ServiceOperationPaginatedResult<List<ReferrerResponseDto>, PaginationInformation>> FetchIndustriesListData(SearchPaginationRequest referralListRequest)
        {
            return await referrerApi.GetReferrerListWithFilter(referralListRequest ?? new SearchPaginationRequest());
        }

        protected async Task Edit(ReferrerResponseDto data)
        {
            await tService.SetAsync(data);
            Navigation.NavigateTo(PageRouteTo.AddReferrer.GetDescription() + "/0");

        }
        protected async Task ViewReferrerOnly(ReferrerResponseDto data)
        {
            await tService.SetAsync(data);
            Navigation.NavigateTo(PageRouteTo.AddReferrer.GetDescription() + "/1");
        }
        protected async Task CreateReferrer()
        {
            await tService.ClearAsync<ReferrerResponseDto>();
            Navigation.NavigateTo(PageRouteTo.AddReferrer.GetDescription());

        }
        public async Task ToggleActive(ChangeEventArgs e)
        {
            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            _ = bool.TryParse(e.Value?.ToString(), out isActive);
            searchPaginationRequest.IsActive = isActive;
            referrerDataList = [];
            await GetReferrerData(searchPaginationRequest);
        }
        protected void ShowDeleteConfirm(long refId)
        {
            deActiveReferrerId = refId;
            var referral = referrerDataList.FirstOrDefault(x => x.Id == deActiveReferrerId);
            if (referral != null && referral.Status == StatusType.InActiveStatus.GetDescription())
            {
                return;
            }
            confirmDialogRef!.Show();
        }

        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                LoadingService.ShowLoader();
                await DeActiveReferrer(deActiveReferrerId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                referrerDataList = [];
                await GetReferrerData(searchPaginationRequest);
            }
        }

        protected async Task DeActiveReferrer(long id)
        {
            try
            {
                var data = await referrerApi.DeactivateReferrer(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success)
                {
                    string successMessage = ToastMessagesList.ReferrerDeactivated.GetDescription();
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                    });
                }
            }catch(Exception ex)
            {
                logger.LogError(ex, "Error Occurred while DeActiveReferrer.");

            }

            LoadingService.HideLoader();
            StateHasChanged();

        }

        protected async Task HandleInput(ChangeEventArgs e)
        {

            searchInput = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                debounceTimer?.Dispose();
                InvokeAsync(SearchReferrerByName);
                return;
            }
            if (searchInput.Length % 2 == 0)
            {
                debounceTimer?.Dispose();
                debounceTimer = new Timer(async _ =>
                {
                    await InvokeAsync(SearchReferrerByName);
                }, null, debounceDelay, Timeout.Infinite);
            }


        }
        protected async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                debounceTimer?.Dispose();
                await SearchReferrerByName();
            }
        }
        protected async Task SearchReferrerByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetReferrerData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while SearchReferrerByName.");

            }
        }

        protected async Task SelectedPage()
        {
            if (totalRecords == referrerDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            paginationRequest.PageNo = pageCount + 1;
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput,
                IsActive = isActive
            };
            if (this.searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
            }
            await GetReferrerData(searchPaginationRequest);

        }
    }
}
