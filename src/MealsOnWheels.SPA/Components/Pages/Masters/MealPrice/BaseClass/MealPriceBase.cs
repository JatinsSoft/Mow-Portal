using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters.MealPrice;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.Common;

namespace MealsOnWheels.SPA.Components.Pages.Masters.MealPrice.BaseClass
{
    public class MealPriceBase : CommonComponentBase
    {
        protected string pageTitle = "Meal Price Management";

        [Inject] protected ILogger<MealPriceBase> logger { get; set; } = null!;
        [Inject] protected IMealPriceApi mealPriceApi { get; set; } = null!;

        protected List<MealPriceResponseDto> mealPriceDataList { get; set; } = [];
        protected PaginationInformation pagination { get; set; } = new();
        protected PaginationRequest paginationRequest { get; set; } = new();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new();

        [Inject] protected StateContainer<int> mealPriceStateContainer { get; set; } = null!;
        [Inject] protected IEntityTransferService tService { get; set; } = null!;

        protected string searchInput { get; set; } = string.Empty;
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected int totalRecords = 0;
        protected long recordIdForDelete;
        protected int pageCount = 1;

        protected CustomDialog? confirmDialogRef;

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
                    await LoadMealPriceData();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error in OnAfterRenderAsync");
                }
                finally
                {
                    LoadingService.HideLoader();
                }
            }
        }

        private async Task LoadMealPriceData()
        {
            try
            {
                LoadingService.ShowLoader();

                searchPaginationRequest = new SearchPaginationRequest
                {
                    PaginationRequestDto = new PaginationRequest(),
                    Search = searchInput,
                    IsActive = isActive
                };

                await GetMealPriceData(searchPaginationRequest);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in LoadMealPriceData");
            }
            finally
            {
                StateHasChanged();
            }
        }

        private async Task GetMealPriceData(SearchPaginationRequest paginationReq)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();

                var result = await FetchIndustriesListData(paginationReq);

                totalRecords = result.Pagination?.TotalCount ?? 0;

                if (result.Success && result.Payload != null)
                {
                    if (paginationReq.PaginationRequestDto!.PageNo > 1)
                        mealPriceDataList.AddRange(result.Payload);
                    else
                        mealPriceDataList = result.Payload;

                    pagination = result.Pagination ?? new PaginationInformation();
                }
                else
                {
                    logger.LogError("Failed to fetch Meal Price list");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in GetMealPriceData");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        protected async Task<ServiceOperationPaginatedResult<List<MealPriceResponseDto>, PaginationInformation>>FetchIndustriesListData(SearchPaginationRequest request)
        {
            return await mealPriceApi.MealPriceListWithFilter(request);
        }

        protected async Task Edit(MealPriceResponseDto row)
        {
            await tService.SetAsync(row);
            Navigation.NavigateTo("/add-mealprice/0");
        }

        protected async Task ViewMealPriceOnly(MealPriceResponseDto row)
        {
            await tService.SetAsync(row);
            Navigation.NavigateTo("/add-mealprice/1");
        }

        protected async Task CreateMealPrice()
        {
            await tService.ClearAsync<MealPriceResponseDto>();
            Navigation.NavigateTo("/add-mealprice");
        }

        public async Task ToggleActive(ChangeEventArgs e)
        {
            bool.TryParse(e.Value?.ToString(), out isActive);

            searchPaginationRequest = new SearchPaginationRequest
            {
                PaginationRequestDto = new PaginationRequest(),
                Search = searchInput,
                IsActive = isActive
            };

            mealPriceDataList = [];
            await GetMealPriceData(searchPaginationRequest);
        }

        protected void ShowDeleteConfirm(long id)
        {
            recordIdForDelete = id;
            confirmDialogRef!.Show();
        }

        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (!confirmed)
                return;

            LoadingService.ShowLoader();

            await DeleteMealPrice(recordIdForDelete);

            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            mealPriceDataList = [];

            await GetMealPriceData(searchPaginationRequest);
        }

        protected async Task DeleteMealPrice(long id)
        {
            var result = await mealPriceApi.DeleteMealPrice(new RequestIdModel { Id = id });

            if (result.Success)
            {
                TriggerToastMessage.Notify(
                    new ToastMessage(ToastType.Success,
                    ToastMessagesList.MealPriceDeleted.GetDescription())
                );
            }

            LoadingService.HideLoader();
            StateHasChanged();
        }

        protected async Task HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? "";
            await SearchMealPriceByName();
        }

        protected async Task SearchMealPriceByName()
        {
            try
            {
                LoadingService.ShowLoader();

                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;

                await GetMealPriceData(searchPaginationRequest);

                LoadingService.HideLoader();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error searching Meal Price");
            }
        }

        protected async Task SelectedPage()
        {
            if (totalRecords == mealPriceDataList.Count)
                return;

            LoadingService.ShowLoader();

            paginationRequest.PageNo = pageCount + 1;

            searchPaginationRequest = new SearchPaginationRequest
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput,
                IsActive = isActive
            };

            await GetMealPriceData(searchPaginationRequest);
        }
    }
}
