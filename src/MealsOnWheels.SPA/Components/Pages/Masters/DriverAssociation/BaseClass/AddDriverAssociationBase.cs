using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;

namespace MealsOnWheels.SPA.Components.Pages.Masters.DriverAssociation.BaseClass

{
    public class AddDriverAssociationBase : CommonComponentBase
    {
        [Inject] protected IDriverAssociationApi driverAssicationApi { get; set; } = null!;
        [Inject] protected ILogger<AddDriverAssociationBase> logger { get; set; } = null!;
        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService transferService { get; set; } = default!;
        [Inject] protected IDriverAssociationApi driverApo { get; set; } = null!;
        [SupplyParameterFromForm]
        protected DriverAssociationRequestDto driverAssociationRequestData { get; set; } = new DriverAssociationRequestDto(){};
        long driverAssociationApplicationId;
        protected bool driverAssociationViewOnly = false;
        protected string driverAssociationStatusValue { get; set; } = "Inactive"; 
        protected string actionButtonVisibleCss = "";
        protected CustomDialog? confirmDialogRef;
        protected CustomDialog? confirmationDialog;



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
                    LoadingService.ShowLoader();

                    DriverAssociationResponseDto? selectedDriverAssociationRecord = await transferService.GetAsync<DriverAssociationResponseDto>();

                    if (selectedDriverAssociationRecord != null)
                    {
                        driverAssociationApplicationId = selectedDriverAssociationRecord.Id;
                    }

                    if (ViewOnly != null)
                    {
                        driverAssociationViewOnly = ViewOnly.Value == 1;
                    }
                   
                    driverAssociationRequestData.SystemChangedBy = UserIdFromSession;
                    SaveEditButton = Operation.Create;
                    if (driverAssociationViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }
                    if (driverAssociationApplicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                       
                    }
                    else
                    {
                        SaveEditButton = driverAssociationViewOnly ? Operation.View : Operation.Edit;
                        await GetApplicationDetail(driverAssociationApplicationId);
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

        protected void HandleNameChange(ChangeEventArgs e)
        {
            driverAssociationRequestData.Name = e.Value?.ToString();
        }
        private async Task GetApplicationDetail(long id)
        {
            try
            {
                var data = await driverAssicationApi.DriverAssociationDetailsById(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success)
                {
                    var payload = data.Payload!;
                    if (payload != null)
                    {
                        DriverAssociationRequestDto obj = new DriverAssociationRequestDto()
                        {
                            Id = id,
                            DaId = payload.DaId,
                            DeliveryCost = payload.DeliveryCost.HasValue ? Math.Round(payload.DeliveryCost.Value, 2) : 0,
                            Driver1ContactNo = payload.Driver1ContactNo!,
                            Driver1Name = payload.Driver1Name!,
                            Driver1Email = payload.Driver1Email!,
                            Driver2Cno = payload.Driver2Cno!,
                            Driver2Name = payload.Driver2Name!,
                            Driver2Email = payload.Driver2Email!,
                            Name = payload.Name!,
                            Status = payload.Status!,
                            SystemOwner = payload.SystemOwner,
                            CreatedDate = payload.CreatedDate
                        };
                        driverAssociationRequestData = obj;
                    }
                }
                else
                {
                    logger.LogError("Failed to fetch driver association details. Error: {ErrorMessage}", data.SuccessMessage);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while fetching driver association details for ID: {Id}", id);
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }




        protected async Task Save()
        {
            try
            {
                LoadingService.ShowLoader();
                var requestData = driverAssociationRequestData;
                var response = await driverAssicationApi.CreateOrUpdateDriverAssociation(requestData);

                if (!response.Success || response.Payload < 1)
                {
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, response.SuccessMessage ?? "Save failed."));
                    });
                    return;
                }

                string successMessage;
                if (SaveEditButton == Operation.Create)
                {
                    successMessage = ToastMessagesList.DriverAssociationCreated.GetDescription();
                }
                else
                {
                    successMessage = ToastMessagesList.DriverAssociationUpdated.GetDescription();
                }
                await HandlePostSave(successMessage);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving driver association details.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        protected void LimitDecimalPlaces(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out var value))
            {
                driverAssociationRequestData.DeliveryCost = Math.Round(value, 2);
            }
        }



        private async Task HandlePostSave(string successMessage)
        {
            await InvokeAsync( () =>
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

        protected void OnDeliveyCostChanged(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out var recipeAmount))
            {
                driverAssociationRequestData.DeliveryCost = Math.Round(recipeAmount, 2);
            }
            else
            {
                driverAssociationRequestData.DeliveryCost = 0.00m;
            }

        }

        protected void GoBack()
        {
            Navigation.NavigateTo(PageRouteTo.DriverAssociation.GetDescription());

        }
        protected void EditModeActive()
        {
            driverAssociationViewOnly = false;
            SaveEditButton = Operation.Edit;
            actionButtonVisibleCss = "";
        }

        protected void BackConfirmation()
        {
            if (SaveEditButton == Operation.Create)
            {
                GoBack();
            }
            else
            {
                confirmDialogRef!.Show();
            }
        }

        protected void OnBackConfirmed(bool confirmed)
        {
            if (confirmed)
            {
                GoBack();
            }

        }

        protected void OnDeliveryAmountChanged(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out var recipeAmount))
            {
                driverAssociationRequestData.DeliveryCost = Math.Round(recipeAmount, 2);
            }
            else
            {
                driverAssociationRequestData.DeliveryCost = 0.00m;
            }

        }




    }
}
