using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Dashboard;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.ApiIntegration.Dashboard;
using Microsoft.AspNetCore.Components;
using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Services;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Dashboard.BaseClass
{
    public class DashboardBase : CommonComponentBase
    {
        [Inject] protected ILogger<DashboardBase> logger { get; set; } = null!;
        [Inject] protected IDashboardApi dashboardApi { get; set; } = null!;
        [Inject] protected StateContainer<int> dashboardStateContainer { get; set; } = null!;
        protected CustomDialog? confirmDialogRef;
        protected ClientSummaryData clientSummary { get; set; } = new();
        protected MealSummaryData mealSummary { get; set; } = new();
        protected List<ClientDetailResponeDto> recentClients { get; set; } = new();
        protected List<KitchenData> kitchenDataList { get; set; } = new();
        protected string today = DateTime.Now.ToString("dd MMM, yyyy");
        protected long selectedKitchenId { get; set; } = 0;
        [Inject] protected IEntityTransferService tServices { get; set; } = null!;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
           
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                try
                {
                    LoadingService.ShowLoader();
                    SessionServiceObj.RemoveSessionValue("ControlFilterData");
                    await LoadDashboardData();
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
        private async Task LoadDashboardData()
        {
            var clientSummaryTask = LoadClientSummary();
            var kitchenDataTask = LoadKitchenData();
            var recentClientsTask = LoadRecentClients();
            await Task.WhenAll(clientSummaryTask, kitchenDataTask, recentClientsTask);
        }
        private async Task LoadClientSummary()
        {
            var result = await dashboardApi.GetClientSummary();
            if (result.Success)
            {
                if (result.Payload != null)
                {
                    clientSummary = result.Payload;
                }
                StateHasChanged();
            }
            else
            {
                logger.LogError("Failed to load client summary: {Error}", result.Error);
            }
        }
        protected async Task HandleKitchenSelection(ChangeEventArgs e)
        {
            if (long.TryParse(e.Value?.ToString(), out var parsedId))
            {
                selectedKitchenId = parsedId;
                await LoadMealSummary();
            }
            else
            {
                selectedKitchenId = 0;
                logger.LogWarning("Invalid kitchen ID selected: {Value}", e.Value);
            }
        }
        private async Task LoadMealSummary()
        {
            LoadingService.ShowLoader();
            var request = new RequestIdModel { Id = selectedKitchenId};
            var result = await dashboardApi.GetMealSummary(request);
            if (result.Success)
            {
                if (result.Payload != null)
                {
                    mealSummary = result.Payload;
                }
                StateHasChanged();
            }
            else
            {
                logger.LogError("Failed to load meal summary: {Error}", result.Error);
            }
            LoadingService.HideLoader();
        }
        private async Task LoadKitchenData()
        {
            var result = await dashboardApi.GetKitchenDetails();
            if (result.Success)
            {
                if (result.Payload != null)
                {
                    kitchenDataList = result.Payload;
                    kitchenDataList.RemoveAll(k => string.Equals(k.KitName, "All", StringComparison.OrdinalIgnoreCase));
                }
                StateHasChanged();
            }
            else
            {
                logger.LogError("Failed to load kitchen details: {Error}", result.Error);
            }
        }

        private async Task LoadRecentClients()
        {
            var result = await dashboardApi.GetRecentClients();
            if (result.Success)
            {
                if (result.Payload != null)
                {
                    recentClients = result.Payload;
                }
                StateHasChanged();
            }
            else
            {
                logger.LogError("Failed to load recent clients: {Error}", result.Error);
            }
        }
        protected async Task EditClient(ClientDetailResponeDto clientData)
        {
            await tServices.SetAsync(clientData);
            Navigation.NavigateTo($"/add-client/0/1");
        }
        protected async Task ViewClient(ClientDetailResponeDto clientData)
        {
            await tServices.SetAsync(clientData);
            Navigation.NavigateTo($"/add-client/1/1");
        }
    }
}