using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
namespace MealsOnWheels.SPA.Components.Pages.Masters.Routes.BaseClass
{
    public class AddRoutesBase : CommonComponentBase
    {
        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService transferService { get; set; } = default!;

        protected DriverAssociationResponseDto driverData = new();
        protected KitchenData kitchenData = new();
        protected string searchKitchenInput { get; set; } = string.Empty;
        [Inject] protected ILogger<RoutesBase> logger { get; set; } = null!;
        protected List<DriverAssociationResponseDto> itemsDriver = new();
        protected List<KitchenData> itemKitchen = new();
        protected string actionButtonVisibleCss = "";
        [Inject] protected IRoutesApi routeApi { get; set; } = null!;
        [Inject] protected IDriverAssociationApi driverAssociationApi { get; set; } = null!;
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        [SupplyParameterFromForm] protected RoutesDto routeData { get; set; } = new RoutesDto();

        [Inject] protected StateContainer<int> applicationStateContainer { get; set; } = null!;

        long applicationId;

        protected bool routeViewOnly = false;
        protected CustomDialog? confirmDialogRef;
        protected CustomDialog? confirmationDialog;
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

                    RoutesResponseDto? selectedRouteData = await transferService.GetAsync<RoutesResponseDto>();
                    
                    if (selectedRouteData != null)
                    {
                        applicationId = selectedRouteData.Id;
                    }

                    if (ViewOnly != null)
                    {
                        routeViewOnly = ViewOnly.Value == 1;
                    }

                    await LoadDriverDatandKitchenData();
                    routeData.SystemOwner = UserIdFromSession;
                    SaveEditButton = Operation.Create;

                    if (routeViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }
                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        routeData.Status = CommonEnums.StatusType.ActiveStatus.GetDescription();
                    }
                    else
                    {
                        SaveEditButton = routeViewOnly ? Operation.View : Operation.Edit;
                        await GetApplicationDetail(applicationId);
                    }
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
                }
                finally
                {
                    LoadingService.HideLoader();
                    StateHasChanged();

                }
            }
        }
        private async Task GetApplicationDetail(long id)
        {
            try
            {
                var data = await routeApi.RouteDetailsById(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success && data.Payload != null)
                {
                    routeData = new RoutesDto
                    {
                        Id = id,
                        RouteName = data.Payload.RouteName,
                        RouteId = data.Payload.RouteId,
                        Status = data.Payload.Status,
                        DriverAssciationId = data.Payload.DriverAssciationId,
                        KitchenId = data.Payload.KitchenId,
                        CreatedDate = data.Payload.CreatedDate,
                    };
                }
                else
                {
                    logger.LogWarning("Failed to fetch route details. Error: {ErrorMessage}", data.SuccessMessage);
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "Failed to fetch route details."));
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while fetching route details for ID: {Id}", id);
                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "An error occurred while fetching route details."));
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }


        protected void OnChangedDriver(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = itemsDriver.Find(x => x.Id == selectedId);
                if (owner != null)
                {
                    driverData.Name = owner.Name;
                    routeData.DriverAssciationId = owner.Id;
                }
                else
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "Invalid Driver Association selected."));
                }
            }
            else
            {
                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "Please select a valid Driver Association."));
            }
        }


        protected void OnChangedKitchen(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = itemKitchen.Find(x => x.Id == selectedId);
                if (owner != null)
                {
                    kitchenData.KitName = owner.KitName;
                    routeData.KitchenId = owner.Id;
                }
                else
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "Invalid Kitchen selected."));
                }
            }
            else
            {
                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, "Please select a valid Kitchen."));
            }
        }

        private async Task LoadDriverDatandKitchenData()
        {
            try
            {
                await LoadKitchenData();
                var result = await driverAssociationApi.GetDriverAssociationList();
                if (result.Success && result.Payload != null)
                {
                    itemsDriver = result.Payload;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            StateHasChanged();
        }


        private async Task LoadKitchenData()
        {
            try
            {
                var result = await kitchenApi.GetKitchenDetailsforReport();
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

        protected async Task Save()
        {

            try
            {
                LoadingService.ShowLoader();
                RoutesDto requestData = new()
                {
                    Id = routeData.Id,
                    RouteId = routeData.RouteId ?? 0,
                    Status = SaveEditButton == Operation.Create ? "Active" : routeData.Status,
                    KitchenId = routeData.KitchenId,
                    DriverAssciationId = routeData.DriverAssciationId,
                    RouteName = routeData.RouteName,
                    SystemOwner = UserIdFromSession,
                };
                var response = await routeApi.CreateOrUpdateRoute(requestData);
                if (response.Success)
                {
                    if (response.Payload < 1 )
                    {
                        await ShowWarningToast(response.SuccessMessage);
                        return;
                    }
                    string successMessage;
                    if (SaveEditButton == Operation.Create)
                    {
                        successMessage = ToastMessagesList.RoutesCreated.GetDescription();
                    }
                    else
                    {
                        successMessage = ToastMessagesList.RoutesUpdated.GetDescription();
                    }
                    await HandlePostSave(successMessage);

                }
               
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving routes details details.");
            }
            finally {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        private async Task HandlePostSave(string successMessage)
        {
            await InvokeAsync(() =>
            {
                if (SaveEditButton == Operation.Create)
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                  
                    GoBack();
                }
                else
                {
                    confirmationDialog?.Show();
                }
            });
        }


        private async Task ShowWarningToast(string? message)
        {
            await InvokeAsync(() =>
            {
                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, message!));
            });
        }

      


        protected void GoBack()
        {
            Navigation.NavigateTo(PageRouteTo.Route.GetDescription());

        }

        protected void BackConfirmation()
        {
            confirmDialogRef?.Show();
        }
        protected void OnBackConfirmed(bool confirmed)
        {
            if (confirmed)
            {
                GoBack();
            }

        }

        protected void EditModeActive()
        {
            routeViewOnly = false;
            SaveEditButton = Operation.Edit;
            actionButtonVisibleCss = "";
        }
    
    }
}