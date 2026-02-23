using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.ClientSequence;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using MealsOnWheels.SPA.Components.Models.Common;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Masters.EditClientSequence.BaseClass
{
    public class ClientSequenceBase : CommonComponentBase
    {
        protected string pageTitle = "Edit Client Sequence Management";
        [Inject] protected ILogger<ClientSequenceBase> logger { get; set; } = null!;

        [Inject] protected IClientSequenceApi clientBaseapi { get; set; } = null!;

        protected ClientDetailRequestDto clientData { get; set; } = new ClientDetailRequestDto() { };
        protected List<ClientSequenceResponseDto> clientSequenceDataList { get; set; } = [];
        protected List<ClientSequenceResponseDto> filteredClientSequenceDataList { get; set; } = [];
        protected Modal modal = default!;
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        [Inject] protected IRoutesApi routeApi { get; set; } = null!;
        protected KitchenData kitchenData = new();
        protected List<KitchenData> itemKitchen = new();
        protected List<RoutesData> routeList { get; set; } = [];
        protected List<RoutesData> filteredRouteList { get; set; } = [];
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;

        protected string SearchInput { get; set; } = string.Empty;
        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;
        protected bool isDataLoading = false;
        protected bool isActive = false;
        protected long selectedRouteId;
        protected bool IsSequenceNoEdited { get; set; } = false;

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
                    await LoadEditClientSequenceData();
                    await LoadKitchenData();
                    await LoadRouteData();
                    Sorting("SequenceNo", true);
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

        private async Task LoadEditClientSequenceData()
        {
            try
            {
                LoadingService.ShowLoader();
                SearchPaginationRequest searchPaginationRequest = new()
                {
                    PaginationRequestDto = new PaginationRequest(),
                    Search = SearchInput,
                    IsActive = isActive
                };
                await GetEditClientSequenceData(searchPaginationRequest);
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            finally
            {
                StateHasChanged();
            }
        }

        protected int totalRecords = 0;

        private async Task LoadKitchenData()
        {
            try
            {
                var result = await kitchenApi.GetAllKitchenDetailClient();
                if (result.Success && result.Payload != null)
                {
                    itemKitchen = result.Payload;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            StateHasChanged();
        }

        private async Task LoadRouteData()
        {
            try
            {
                var result = await routeApi.GetRouteData();
                if (result.Success && result.Payload != null)
                {
                    routeList = result.Payload
                        .Select(kitchenNameData => new RoutesData
                        {
                            RouteName = kitchenNameData.KitchenName
                        })
                        .ToList();
                }
                else
                {
                    logger.LogError("Failed to load route data. Error: {ErrorMessage}", result.Error);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while loading route data.");
            }
            StateHasChanged();
        }


        private async Task GetEditClientSequenceData(SearchPaginationRequest paginationRequest)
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
                            clientSequenceDataList.AddRange(result.Payload);
                        }
                        else
                        {
                            clientSequenceDataList = result.Payload;
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }
                else
                {
                    logger.LogError(result.Error, "Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.EditClient {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  MealsOnWheels.SPA.Components.Pages.Masters.EditClient {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        protected async void OnChangedKitchen(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = itemKitchen.Find(x => x.Id == selectedId);
                kitchenData.KitName = owner?.KitName ?? string.Empty;
                clientData.MowKitchenId = owner?.KitId ?? 0;

                await FilterRoutesByKitchen(selectedId);
            }
            else
            {
                logger.LogWarning("Invalid kitchen selection.");
                filteredRouteList = new List<RoutesData>();
                filteredClientSequenceDataList = new List<ClientSequenceResponseDto>();
            }
        }

        private async Task FilterRoutesByKitchen(long kitchenId)
        {
            try
            {
                var requestDto = new RequestIdModel { Id = kitchenId };

                var response = await clientBaseapi.GetRoutesByKitchenId(requestDto);

                if (response.Success && response.Payload != null)
                {
                    filteredRouteList = response.Payload;

                    filteredClientSequenceDataList = clientSequenceDataList
                        .Where(c => c.KitchenId == kitchenId)
                        .ToList();

                    logger.LogInformation("Filtered routes count: {Count}", filteredRouteList.Count);
                    logger.LogInformation("Filtered client sequence count: {Count}", filteredClientSequenceDataList.Count);
                }
                else
                {
                    logger.LogError("Failed to load routes for kitchen ID {KitchenId}. Error: {ErrorMessage}", kitchenId, response.Error);
                    filteredRouteList = new List<RoutesData>();
                    filteredClientSequenceDataList = new List<ClientSequenceResponseDto>();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while filtering routes for kitchen ID {KitchenId}", kitchenId);
                filteredRouteList = new List<RoutesData>();
                filteredClientSequenceDataList = new List<ClientSequenceResponseDto>();
            }
            finally
            {
                StateHasChanged();
            }
        }



        protected async Task OnChangedRoute(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long routeId))
            {
                selectedRouteId = routeId;

                try
                {
                    var requestDto = new RequestIdModel { Id = routeId };

                    var response = await clientBaseapi.GetClientsByKitchenAndRoute(requestDto);

                    if (response != null)
                    {
                        filteredClientSequenceDataList = response;

                        logger.LogInformation("Route selected: {RouteId}. Filtered client sequence data count: {Count}",
                                              routeId, filteredClientSequenceDataList.Count);
                    }
                    else
                    {
                        logger.LogWarning("No data found for the selected route: {RouteId}", routeId);
                        filteredClientSequenceDataList = new List<ClientSequenceResponseDto>();
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error occurred while fetching data for route ID {RouteId}", routeId);
                    filteredClientSequenceDataList = new List<ClientSequenceResponseDto>();
                }
                finally
                {
                    StateHasChanged();
                }
            }
            else
            {
                logger.LogWarning("Invalid route selection.");
                filteredClientSequenceDataList = new List<ClientSequenceResponseDto>();
                StateHasChanged();
            }
        }


        protected async Task<ServiceOperationPaginatedResult<List<ClientSequenceResponseDto>, PaginationInformation>> FetchIndustriesListData(SearchPaginationRequest editClientListRequest)
        {
            return await clientBaseapi.GetEditClientSequenceListWithFilter(editClientListRequest ?? new SearchPaginationRequest());
        }

        protected CustomDialog confirmDialogRef;

        protected int PageCount = 1;
        protected async Task SelectedPage()
        {
            if (totalRecords == clientSequenceDataList.Count)
                return;

            PageCount++; // Increment page count
            paginationRequest.PageNo = PageCount;

            LoadingService.ShowLoader();

            SearchPaginationRequest searchPaginationRequest = new()
            {
                PaginationRequestDto = paginationRequest,
                Search = SearchInput,
                IsActive = isActive
            };

            if (this.searchPaginationRequest?.SearchParameterDto is not null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
            }

            await GetEditClientSequenceData(searchPaginationRequest);
        }



        protected void Sorting(string columnName, bool isAscending)
        {
            // Update the current sort column and order
            _currentSortColumn = columnName;
            this.isAscending = isAscending;

            // Perform in-memory sorting on the filteredClientSequenceDataList
            if (isAscending)
            {
                filteredClientSequenceDataList = filteredClientSequenceDataList
                    .OrderBy(x => x.GetType().GetProperty(columnName)?.GetValue(x, null))
                    .ToList();
            }
            else
            {
                filteredClientSequenceDataList = filteredClientSequenceDataList
                    .OrderByDescending(x => x.GetType().GetProperty(columnName)?.GetValue(x, null))
                    .ToList();
            }

            // Trigger UI update
            StateHasChanged();
        }

     
        public async Task UpdateSequenceNo(ClientSequenceResponseDto editClient)
        {
            try
            {

                if (editClient.SequenceNo < 1)
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, CommonEnums.FileUpload.SequnceUpdateValue.GetDescription()));
                    return;
                }

               
                var clientDto = new ClientDetailRequestDto
                {
                    Id = editClient.Id,
                    FirstName = editClient.FirstName,
                    Address1 = editClient.Address1,
                    Suburb = editClient.Suburb,
                    SequenceNo = editClient.SequenceNo,
                    SystemChangedBy = editClient.SystemChangedBy,
                    SystemOwner = editClient.SystemOwner
                };

                var response = await clientBaseapi.UpdateClientSequence(clientDto);
                if (response.Success)
                {
                    editClient.IsSequenceNoEdited = false; 

                    filteredClientSequenceDataList = filteredClientSequenceDataList
                        .OrderBy(x => x.SequenceNo)
                        .ToList();

                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, ToastMessagesList.SequenceNumber.GetDescription()));
                }
                else
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "Failed to update sequence number."));
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while updating sequence number.");
                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "An error occurred while updating sequence number."));
            }
            finally
            {
                StateHasChanged(); 
            }
        }


    }
}
