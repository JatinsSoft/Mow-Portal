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
using MealsOnWheels.SPA.Components.Models.Common;
namespace MealsOnWheels.SPA.Components.Pages.Masters.MealType.BaseClass
{
    public class MealTypeBase : CommonComponentBase
    {
        protected string pageTitle = "Meal Type Management";
        [Inject] protected ILogger<MealTypeBase> logger { get; set; } = null!;

        [Inject] protected IMealTypeApi mealTypeApi { get; set; } = null!;
        protected List<MealTypeResponseDto> mealTypeDataList { get; set; } = [];
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> referrerStateContainer { get; set; } = null!;

        protected string searchInput { get; set; } = string.Empty;
        protected string currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected int totalRecords = 0;
        protected long deActiveMealTypeId;
        protected int PageCount = 1;
        protected MealTypeResponseDto? selectedMealType;
        [Inject] protected IEntityTransferService transferService { get; set; } = null!;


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
                    await LoadMealTypeData();
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
                }
                finally
                {
                    LoadingService.HideLoader();
                }
            }
        }
        private async Task LoadMealTypeData()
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
                await GetMealTypeData(searchPaginationRequest);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in LoadMealTypeData: {Exception}", MethodHelper.FormatException(exception));
            }
            finally
            {
                StateHasChanged();
            }
        }


        private async Task GetMealTypeData(SearchPaginationRequest paginationRequest)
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
                            mealTypeDataList.AddRange(result.Payload);
                        }
                        else
                        {
                            mealTypeDataList = result.Payload;
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                else
                {
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.MealType {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.MealType {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        protected async Task<ServiceOperationPaginatedResult<List<MealTypeResponseDto>, PaginationInformation>> FetchIndustriesListData(SearchPaginationRequest dhbListRequest)
        {
            return await mealTypeApi.MealTypeListWithFilter(dhbListRequest ?? new SearchPaginationRequest());
        }

        protected async Task EditMeal(MealTypeResponseDto mealType)
        {
            await transferService.SetAsync(mealType);
            Navigation.NavigateTo($"/add-mealtype/0");
        }
      
        protected async Task ViewMealTypeOnly(MealTypeResponseDto mealType)
        {

            await transferService.SetAsync(mealType);
            Navigation.NavigateTo($"/add-mealtype/1");
           
        }

        protected async Task CreateMealType()
        {
            await transferService.ClearAsync<MealTypeResponseDto>();
            Navigation.NavigateTo(PageRouteTo.AddMealType.GetDescription());
        }
        public async Task ToggleActive(ChangeEventArgs e)
        {
            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            _ = bool.TryParse(e.Value?.ToString(), out isActive);
            searchPaginationRequest.IsActive = isActive;
            mealTypeDataList = [];
            await GetMealTypeData(searchPaginationRequest);
        }
        protected CustomDialog? confirmDialogRef;
       

        protected void ShowDeleteConfirm(long refId)
        {
                deActiveMealTypeId = refId;
                confirmDialogRef?.Show();
        }
       

        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                await DeleteMealType(deActiveMealTypeId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                mealTypeDataList = [];
                await GetMealTypeData(searchPaginationRequest);
            }
        }


        protected async Task DeleteMealType(long id)
        {
            var data = await mealTypeApi.DeleteMealType(new Models.Common.RequestIdModel() { Id = id });
            if (data.Success)
            {
                string successMessage = ToastMessagesList.MealTypeDeactivated.GetDescription();
                await InvokeAsync(() =>
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                });
            }

            LoadingService.HideLoader();
            StateHasChanged();

        }

        protected async Task HandleInput(ChangeEventArgs e)
        {
         searchInput = e.Value?.ToString() ?? string.Empty;
            await SearchMealTypeByName();
        }
        protected async Task SearchMealTypeByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetMealTypeData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
        }

        protected async Task SelectedPage()
        {
            if (totalRecords == mealTypeDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            PageCount++;
            paginationRequest.PageNo = PageCount;
            searchPaginationRequest = new SearchPaginationRequest
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput,
                IsActive = isActive
            };
            if (this.searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
            }
            await GetMealTypeData(searchPaginationRequest!);
        }
      

        protected List<DynamicButtonModel> feedBackButtonList = new()
                {
                    new DynamicButtonModel { LabelValue = "MN", LabelText = "Main", },
                    new DynamicButtonModel { LabelValue = "DS", LabelText = "Dessert" },
                    new DynamicButtonModel { LabelValue = "FDS", LabelText =  "Frozen Dessert" },
                    new DynamicButtonModel { LabelValue = "FMN", LabelText = "Frozen Main" },
                };

        protected static string GetMealCategoryName(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
            {
                return string.Empty;
            }
            return categoryName switch
            {
                "MN" => "Main",
                "DS" => "Dessert",
                "FDS" => "Frozen Dessert",
                "FMN" => "Frozen Main",
                _ => categoryName,
            };
        }
    }
}
