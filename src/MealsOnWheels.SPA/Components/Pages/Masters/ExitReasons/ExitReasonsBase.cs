using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
namespace MealsOnWheels.SPA.Components.Pages.Masters.Kitchen.ExitReasons
{
    public class ExitReasonsBase : CommonComponentBase
    {
        protected string pageTitle = "Exit Reasons Management";
        [Inject] protected ILogger<ExitReasonsBase> logger { get; set; } = null!;
        [Inject] protected IExitReasonsApi exitReasonsApi { get; set; } = null!;
        protected List<ExitReasonsData> exitReasonsList { get; set; } = [];
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> exitStateContainer { get; set; } = null!;
        protected string searchInput { get; set; } = string.Empty;
        protected bool isActive = true;
        protected bool isAscending = true;
        protected int pageCount = 1;
        protected int totalRecords = 0;
        protected CustomDialog? confirmDialogRef;
        protected ExitReasonsData? selectedExitReason;
        [Inject] protected IEntityTransferService tServices { get; set; } = null!;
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
                    await LoadExitReasonsData();
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component {Component} {Exception}", "ExitReasonsBase", exception);
                }
                finally
                {
                    LoadingService.HideLoader();
                    StateHasChanged();
                }
            }
        }
        private async Task LoadExitReasonsData()
        {
            try
            {
                LoadingService.ShowLoader();
                await Task.Delay(500);
                var searchRequest = new SearchPaginationRequest
                {
                    PaginationRequestDto = new PaginationRequest(),
                    Search = searchInput,
                    IsActive = isActive,
                };
                await GetExitReasonsData(searchRequest);
                StateHasChanged();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component {Component} {Exception}", "ExitReasonsBase", exception);
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        private async Task GetExitReasonsData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                LoadingService.ShowLoader();
                var result = await FetchExitReasonsDataList(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        exitReasonsList.AddRange(result.Payload);
                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                    else
                    {
                        exitReasonsList = new List<ExitReasonsData>();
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
        protected async Task<ServiceOperationPaginatedResult<List<ExitReasonsData>, PaginationInformation>> FetchExitReasonsDataList(SearchPaginationRequest ExitReasonsListRequest)
        {
            return await exitReasonsApi.GetPaginatedExitReasons(ExitReasonsListRequest ?? new SearchPaginationRequest());
        }
        protected async Task SelectedPage()
        {
            if (totalRecords <= exitReasonsList.Count)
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
            await GetExitReasonsData(searchRequest);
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
            await GetExitReasonsData(searchRequest);
            LoadingService.HideLoader();
        }

        protected async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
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
                await GetExitReasonsData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
        }
        protected async Task CreateExitReason()
        {
            await tServices.ClearAsync<ExitReasonsData>();
            Navigation.NavigateTo(PageRouteTo.ModifyExitReasons.GetDescription());
        }
        protected async Task EditExitReason(ExitReasonsData exitReason)
        {
            await tServices.SetAsync(exitReason);
            Navigation.NavigateTo($"/addexitreason/0");
        }
        protected async Task ViewExitReason(ExitReasonsData exitReason)
        {
            await tServices.SetAsync(exitReason);
            Navigation.NavigateTo($"/addexitreason/1");
        }
        protected void ShowDeleteConfirm(ExitReasonsData exitReasonsData)
        {
            if (confirmDialogRef != null)
            {
                selectedExitReason = exitReasonsData;
                confirmDialogRef.Show();
            }
        }
        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed && selectedExitReason != null)
            {
                await ChangeExitStatus(selectedExitReason);
                StateHasChanged();
            }
        }
        protected async Task ChangeExitStatus(ExitReasonsData exitReasonsData)
        {
            try
            {
                if (exitReasonsData.Status != null && exitReasonsData.Status.Equals(StatusType.ActiveStatus.GetDescription(), StringComparison.OrdinalIgnoreCase))
                {
                    LoadingService.ShowLoader();
                    var result = await exitReasonsApi.DeactivateExitReason(new RequestIdModel { Id = exitReasonsData.Id });
                    if (result.Success)
                    {
                        exitReasonsList = new List<ExitReasonsData>();
                        searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                        searchPaginationRequest.IsActive = isActive;
                        await GetExitReasonsData(searchPaginationRequest);
                        string successMessage = ToastMessagesList.ExitReasonDeactivated.GetDescription();
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                        });
                        logger.LogInformation("Exit Reason's status updated successfully.");
                    }
                    else
                    {
                        logger.LogError("Failed to deactivate exit reason. Error: {Error}", result.Error);
                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error occurred while deactivating exit reason.");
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
            if (bool.TryParse(e.Value?.ToString(), out bool isActiveResult))
            {
                isActive = isActiveResult;
            }
            else
            {
                // Handle the case where the conversion fails, if necessary
                isActive = true;
            }
            searchPaginationRequest.IsActive = isActive;
            exitReasonsList = [];
            await GetExitReasonsData(searchPaginationRequest);
        }
    }
}



