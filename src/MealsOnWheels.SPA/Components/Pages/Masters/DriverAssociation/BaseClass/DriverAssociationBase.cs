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

namespace MealsOnWheels.SPA.Components.Pages.Masters.DriverAssociation.BaseClass
{
    public class DriverAssociationBase : CommonComponentBase
    {
        protected string pageTitle = "Driver Association";
        [Inject] protected ILogger<DriverAssociationBase> logger { get; set; } = null!;

        [Inject] protected IDriverAssociationApi driverAssociationApi { get; set; } = null!;
        protected List<DriverAssociationResponseDto> driverAssociationDataList { get; set; } = [];
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> referrerStateContainer { get; set; } = null!;
        [Inject] protected IEntityTransferService transferService { get; set; } = null!;

        protected string searchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        protected int totalRecords = 0;
        protected long deActiveDriverAssociationId;
        protected CustomDialog? confirmDialogRef;
        protected int PageCount = 1;
        protected DriverAssociationResponseDto? selectedDriverAssociation;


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
                    await LoadDriverData();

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
        private async Task LoadDriverData()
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
                await GetDriverAssociationData(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in LoadReferrerData {ExceptionMessage}", MethodHelper.FormatException(exception));
            }
            finally
            {
                StateHasChanged();
            }
        }



        private async Task GetDriverAssociationData(SearchPaginationRequest paginationRequest)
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
                            driverAssociationDataList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            driverAssociationDataList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                else
                {
                    logger.LogError(result.Error, "Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.Template {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  MealsOnWheels.SPA.Components.Pages.Masters.Template {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }


        protected async Task<ServiceOperationPaginatedResult<List<DriverAssociationResponseDto>, PaginationInformation>> FetchIndustriesListData(SearchPaginationRequest dhbListRequest)
        {
           return await driverAssociationApi.GetDriverAssociationLIstWithFilter(dhbListRequest ?? new SearchPaginationRequest());

        }


        protected async Task Edit(DriverAssociationResponseDto driverAssociation)
        {
            await transferService.SetAsync(driverAssociation);
            Navigation.NavigateTo($"/add-driverAssociation/0");
        }

     
        protected async Task ViewDriverAssociationOnly(DriverAssociationResponseDto driverAssociation)
        {

            await transferService.SetAsync(driverAssociation);
            Navigation.NavigateTo($"/add-driverAssociation/1");
        }
        protected async Task CreateDriverAssociation()
        {
            await transferService.ClearAsync<DriverAssociationResponseDto>();
            Navigation.NavigateTo(PageRouteTo.AddDriverAssociation.GetDescription());
        }

      
        public async Task ToggleActive(ChangeEventArgs e)
        {
            searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
            _ = bool.TryParse(e.Value?.ToString(), out isActive);
            searchPaginationRequest.IsActive = isActive;
            driverAssociationDataList = [];
            await GetDriverAssociationData(searchPaginationRequest);
        }
     
        protected void ShowDeleteConfirm(long emp)
        {
            deActiveDriverAssociationId = emp;
            var driver = driverAssociationDataList.FirstOrDefault(x => x.Id == deActiveDriverAssociationId);
            if (driver != null && driver.Status == StatusType.InActiveStatus.GetDescription())
            {
                return;
            }
            confirmDialogRef?.Show();
        }
     


        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                await DeActiveDriverAssociation(deActiveDriverAssociationId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                driverAssociationDataList = [];
                await GetDriverAssociationData(searchPaginationRequest);
                StateHasChanged();
            }
        }

        protected async Task DeActiveDriverAssociation(long id)
        {
            var data = await driverAssociationApi.DeactivateDriverAssociation(new Models.Common.RequestIdModel() { Id = id });
            if (data.Success)
            {
                string successMessage = ToastMessagesList.DriverAssociationDeactivated.GetDescription();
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
            await SearchDriverAssociationByName();
        }

      
        protected async Task SearchDriverAssociationByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetDriverAssociationData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
        }


        protected async Task SelectedPage()
        {
            if (totalRecords == driverAssociationDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            paginationRequest.PageNo = PageCount + 1;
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
            await GetDriverAssociationData(searchPaginationRequest!);

        }
    }
}
