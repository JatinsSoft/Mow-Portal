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

namespace MealsOnWheels.SPA.Components.Pages.Masters.SpecialInstruction.BaseClass
{

    public class SpecialInstructionBase : CommonComponentBase
    {
        protected string pageTitle = "Special Instruction Management";
        [Inject] protected ILogger<SpecialInstructionBase> logger { get; set; } = null!;

        [Inject] protected ISpecialInstructionApi specialInstructionApi { get; set; } = null!;
        protected List<SpecialInstructionResponseDto> specialInstructionList { get; set; } = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> specialInstructionStateContainer { get; set; } = null!;
        protected CustomDialog? confirmDialogRef;
        protected long deActiveSpecialInstructionId;
        protected int pageCount = 1;
        protected int totalRecords = 0;


        protected string searchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = true;
        [Inject] protected IEntityTransferService tService { get; set; } = null!;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            isAuthorized = HasPermission(PermissionEnums.ReadWrite.GetDescription(), ModuleSectionEnums.PageSettings.GetDescription());

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await base.OnAfterRenderAsync(firstRender);
                try
                {
                    await LoadSpecialInstructionData();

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
        private async Task LoadSpecialInstructionData()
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
                await GetSpecialInstructionData(searchPaginationRequest);

            }
            catch(Exception exception)
            {
                logger.LogError(exception, "Error Occurred while fething special instruction data");

            }
            finally
            {
                StateHasChanged();
            }
        }
        private async Task GetSpecialInstructionData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchSpecialInstructionListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            specialInstructionList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            specialInstructionList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                 
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while GetSpecialInstructionData");

            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }

        protected async Task<ServiceOperationPaginatedResult<List<SpecialInstructionResponseDto>, PaginationInformation>> FetchSpecialInstructionListData(SearchPaginationRequest specialInsListRequest)
        {
            return await specialInstructionApi.GetSpecialInstructionListWithFilter(specialInsListRequest ?? new SearchPaginationRequest());
        }
        
        protected async Task SelectedPage()
        {
            if (totalRecords == specialInstructionList.Count)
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
            await GetSpecialInstructionData(searchPaginationRequest!);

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
            await GetSpecialInstructionData(searchPaginationRequest);
        }
        protected async Task HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? string.Empty;
            await SearchSpecialInstructionByName();
        }

        protected async Task SearchSpecialInstructionByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetSpecialInstructionData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");
            }
        }

        protected async Task Edit(SpecialInstructionResponseDto data)
        {
            await tService.SetAsync(data);
            Navigation.NavigateTo(PageRouteTo.AddSpecialInstruction.GetDescription() + "/0");
        }
        protected async Task ViewSpecialInstructorOnly(SpecialInstructionResponseDto data)
        {
            await tService.SetAsync(data);
            Navigation.NavigateTo(PageRouteTo.AddSpecialInstruction.GetDescription() + "/1");
        }
        protected async Task CreateSpecialInstruction()
        {
            await tService.ClearAsync<SpecialInstructionResponseDto>();
            Navigation.NavigateTo(PageRouteTo.AddSpecialInstruction.GetDescription());
        }

        protected void ShowDeleteConfirm(long specialInsId)
        {
            deActiveSpecialInstructionId = specialInsId;
            var specialInstruction = specialInstructionList.FirstOrDefault(x => x.Id == deActiveSpecialInstructionId);
            if (specialInstruction != null && specialInstruction.Status == StatusType.InActiveStatus.GetDescription())
            {
                return;
            }
            confirmDialogRef!.Show();
        }

        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                await DeActiveSpecialInstruction(deActiveSpecialInstructionId);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                searchPaginationRequest.IsActive = isActive;
                specialInstructionList = [];
                await GetSpecialInstructionData(searchPaginationRequest);
                StateHasChanged();
            }
        }
        protected async Task DeActiveSpecialInstruction(long specialInsId)
        {
            try
            {
                LoadingService.ShowLoader();
                var data = await specialInstructionApi.DeactivateSpecialInstruction(new Models.Common.RequestIdModel() { Id = specialInsId });
                if (data.Success)
                {
                    string successMessage = ToastMessagesList.SpecialInstructionDeactived.GetDescription();
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                    });
                }
            }catch(Exception exception)
            {
                logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");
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
            specialInstructionList = [];
            await GetSpecialInstructionData(searchPaginationRequest);
        }
    }
}
