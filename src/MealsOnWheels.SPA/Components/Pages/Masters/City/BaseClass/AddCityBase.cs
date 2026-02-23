using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;

namespace MealsOnWheels.SPA.Components.Pages.Masters.City.BaseClass
{
    public class AddCityBase : CommonComponentBase
    {

        [Inject] protected ICityApi cityApi { get; set; } = null!;

        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService transferService { get; set; } = default!;
        [Inject] protected ILogger<AddCityBase> logger { get; set; } = null!;

        [SupplyParameterFromForm]
        protected CityResponseDto cityRequestData { get; set; } = new CityResponseDto()
        {

        };
        protected CustomDialog? confirmationDialog;

        protected long cityApplicationId;
        protected bool cityViewOnly = false;
        protected string cityStatusValue { get; set; } = "Inactive"; 
        protected string actionButtonVisibleCss = "";
        protected CustomDialog? confirmDialogRef;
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

                    CityResponseDto? selectedCityRecord = await transferService.GetAsync<CityResponseDto>();

                    if (selectedCityRecord != null)
                    {
                        cityApplicationId = selectedCityRecord.Id;
                    }
                    
                    if (ViewOnly != null)
                    {
                        cityViewOnly = ViewOnly.Value == 1;
                    }
                    
                    cityRequestData.SystemOwner = UserIdFromSession;
                    SaveEditButton = Operation.Create;
                    
                    if (cityViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }

                    if (cityApplicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        cityRequestData.Status = CommonEnums.StatusType.ActiveStatus.GetDescription();

                    }
                    else
                    {
                        SaveEditButton = cityViewOnly ? Operation.View : Operation.Edit;
                        await GetApplicationDetail(cityApplicationId);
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
                // Fetch city details by ID
                var data = await cityApi.CityDetailsById(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success)
                {
                    var payload = data.Payload!;
                    if (payload != null)
                    {
                        
                        logger.LogInformation("Fetched city details: {@Payload}", payload); // <-- Added logging for debugging

                        CityResponseDto obj = new CityResponseDto()
                        {
                            Id = id,
                            Status = payload.Status!,
                            CreatedDate = payload.CreatedDate,
                            Name = payload.Name,
                        };
                        cityRequestData = obj;

                        StateHasChanged();
                    }
                    else
                    {
                        logger.LogWarning("Payload is null for city ID: {Id}", id); // <-- Added warning if payload is null
                    }
                }
                else
                {
                  
                    logger.LogError("Failed to fetch city details. Error: {Error}", data.Error); // <-- Added error logging
                }
            }
            catch (Exception ex)
            {
           
                logger.LogError(ex, "An exception occurred while fetching city details for ID: {Id}", id); // <-- Added exception logging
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
                CityRequestDto requestData = new()
                {
                    Id = SaveEditButton == Operation.Create ? 0 : cityRequestData.Id,
                    Status = SaveEditButton == Operation.Create ? StatusType.ActiveStatus.GetDescription() : cityRequestData.Status,
                    Name = cityRequestData.Name,
                 
                   
                };
                var response = await cityApi.CreateOrUpdateCity(requestData);
                if (response.Success)
                {
                    if (response.Payload < 1)
                    {
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, response.SuccessMessage!));
                        });
                        return;
                    }
                
                    string successMessage;
                    if (SaveEditButton == Operation.Create)
                    {
                        successMessage = !string.IsNullOrWhiteSpace(response.SuccessMessage) ? response.SuccessMessage : ToastMessagesList.CityCreated.GetDescription();
                    }
                    else
                    {
                        successMessage = !string.IsNullOrWhiteSpace(response.SuccessMessage) ? response.SuccessMessage : ToastMessagesList.CityUpdated.GetDescription();
                    }
                    await HandlePostSave(successMessage);

                }
               
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving city details.");
            }
            finally
            {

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
        protected void GoBack()
        {
            
            Navigation.NavigateTo(PageRouteTo.City.GetDescription());

        }


        protected void BackConfirmation()
        {
            confirmDialogRef!.Show();
        }
        protected void EditModeActive()
        {
            cityViewOnly = false;
            SaveEditButton = Operation.Edit;
            actionButtonVisibleCss = "";
        }

        protected void OnBackConfirmed(bool confirmed)
        {
            if (confirmed)
            {
                GoBack();
            }

        }
    }
}
