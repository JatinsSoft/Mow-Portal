using BlazorBootstrap;
using MealsOnWheels.SPA.ApiIntegration.Client;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Client.BaseClass
{
    public class ClientBase : CommonComponentBase
    {
        protected string pageTitle = "Client Management";
        [Inject] protected ILogger<ClientBase> logger { get; set; } = null!;

        [Inject] protected IClientApi clientApi { get; set; } = null!;
        protected List<ClientDetailResponeDto> clientDataList { get; set; } = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected StateContainer<int> clientStateContainer { get; set; } = null!;

        protected string searchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = false;
        protected CustomDialog? confirmDialogRef;
        protected int pageCount = 1;
        protected int totalRecords = 0;
        [Inject] protected IEntityTransferService tServices { get; set; } = null!;

        protected Timer? debounceTimer;
        protected int debounceDelay = 100;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    await LoadClientData();

                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");
                }
                finally
                {
                    StateHasChanged();
                }
            }
        }
        private async Task LoadClientData()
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
                await GetClientData(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");

            }
            finally
            {
                StateHasChanged();
            }
        }
        private async Task GetClientData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchClientListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {

                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            clientDataList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            clientDataList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while GetDhbData");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }
        protected void EditClient(ClientDetailResponeDto clientData)
        {
            tServices.SetAsync(clientData);
            Navigation.NavigateTo($"/add-client/0/0",forceLoad:true);
        }
        protected void MoreDetailsClient(ClientDetailResponeDto clientData)
        {
            tServices.SetAsync(clientData);
            Navigation.NavigateTo($"/add-client/1/0", forceLoad: true);
        }



        protected async Task<ServiceOperationPaginatedResult<List<ClientDetailResponeDto>, PaginationInformation>> FetchClientListData(SearchPaginationRequest clientListRequest)
        {
            return await clientApi.searchclients(clientListRequest ?? new SearchPaginationRequest());
        }

        protected async Task SelectedPage()
        {
            if (totalRecords == clientDataList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            paginationRequest.PageNo = pageCount + 1;
            pageCount = pageCount + 1;
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = paginationRequest,
                Search = searchInput,
                IsActive = isActive
            };
            if (searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = searchPaginationRequest.SearchParameterDto;
            }
            await GetClientData(searchPaginationRequest);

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
            await GetClientData(searchPaginationRequest);
        }
        protected async Task HandleInput(ChangeEventArgs e)
        {
            searchInput = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                debounceTimer?.Dispose();
                InvokeAsync(SearchClientByName);
                return;
            }
            if (searchInput.Length % 3 == 0)
            {
                debounceTimer?.Dispose();
                debounceTimer = new Timer(async _ =>
                {
                    await InvokeAsync(SearchClientByName);
                }, null, debounceDelay, Timeout.Infinite);
            }
        }

        protected void CreateClient()
        {
            tServices.ClearAsync<ClientDetailResponeDto>();
            Navigation.NavigateTo(PageRouteTo.AddClient.GetDescription());

        }

       
        protected async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                debounceTimer?.Dispose();
                await SearchClientByName();
            }
        }

        protected async Task SearchClientByName()
        {
            try
            {
                LoadingService.ShowLoader();
                searchPaginationRequest.PaginationRequestDto = paginationRequest;
                searchPaginationRequest.Search = searchInput;
                searchPaginationRequest.IsActive = isActive;
                await GetClientData(searchPaginationRequest);
                LoadingService.HideLoader();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while SearchClientByName");
                LoadingService.HideLoader();
            }
        }
    }
}

