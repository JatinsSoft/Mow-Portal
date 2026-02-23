using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components; 
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.OperationResult;

namespace MealsOnWheels.SPA.Components.Pages.Masters.Ethnicity.BaseClass
{
    public class AddEthnicityBase : CommonComponentBase
    {

        [Inject] protected ILogger<AddEthnicityBase> logger { get; set; } = null!;

        [Inject] protected IEthnicityApi ethnicityApi { get; set; } = null!;

        [SupplyParameterFromForm]
        protected EthnicityResponseDto ethnicityRequestData { get; set; } = new EthnicityResponseDto(){};
        [Inject] protected StateContainer<int> applicationStateContainer { get; set; } = null!;
        protected long applicationId;
        protected bool ethencityViewOnly = false;
        protected string actionButtonVisibleCss = "";
        protected CustomDialog? confirmDialogRef;
        protected CustomDialog? confirmationDialog;
        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService entityTransferService { get; set; } = default!;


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
                    ethnicityRequestData.SystemOwner = UserIdFromSession;  // this will be used later on
                    SaveEditButton = Operation.Create;

                    EthnicityResponseDto? selectedDhbData = await entityTransferService.GetAsync<EthnicityResponseDto>();

                    if (selectedDhbData != null)
                    {
                        applicationId = selectedDhbData.Id;
                    }

                    if (ViewOnly != null)
                    {
                        ethencityViewOnly = ViewOnly.Value == 1;
                    }

                    if (ethencityViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }

                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                    }
                    else
                    {
                        SaveEditButton = ethencityViewOnly ? Operation.View : Operation.Edit;
                        await GetApplicationDetail(applicationId);

                    }
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred while AddEthnicity OnAfterRenderAsync ");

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
                var data = await ethnicityApi.EthnicityDetailById(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success)
                {
                    var payload = data.Payload!;
                    if (payload != null)
                    {
                        ethnicityRequestData = payload;
                    }
                }

            }
            catch (Exception exception) {
                logger.LogError(exception, "Error Occurred while AddEthnicity GetApplicationDetail ");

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

                var response = await SaveEthnicityAsync();

                if (response.Success)
                {
                    await HandleSuccessfulSaveAsync(response);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while AddEthnicity Save ");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        private async Task<ServiceOperationResult<long>> SaveEthnicityAsync()
        {
            var requestData = new EthnicityRequestDto
            {
                Id = applicationId,
                Name = ethnicityRequestData.Name,
                SystemOwner = ethnicityRequestData.SystemOwner
            };
            return await ethnicityApi.CreateOrUpdateEthnicity(requestData);
        }

        private async Task HandleSuccessfulSaveAsync(ServiceOperationResult<long> response)
        {
            if (response.Payload < 1)
            {
                await NotifyWarningAsync(response.SuccessMessage!);
                return;
            }
            logger.LogInformation("Ethnicity details saved successfully.");
            var successMessage = GetSuccessMessage(response.SuccessMessage);
            await NotifySuccessAndProceedAsync(successMessage);
        }

        private async Task NotifyWarningAsync(string message)
        {
            await InvokeAsync(() =>
            {
                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, message));
            });
        }

        private string GetSuccessMessage(string? messageFromApi)
        {
            if (!string.IsNullOrWhiteSpace(messageFromApi))
                return messageFromApi;

            return SaveEditButton != Operation.Create
                ? ToastMessagesList.EthnicityUpdated.GetDescription()
                : ToastMessagesList.EthnicityCreated.GetDescription();
        }

        private async Task NotifySuccessAndProceedAsync(string message)
        {
            await InvokeAsync(() =>
            {
                if (applicationId == 0)
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, message));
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
            // Navigates to the previous page
            Navigation.NavigateTo(PageRouteTo.Ethnicity.GetDescription());

        }
        protected void EditModeActive()
        {
            ethencityViewOnly = false;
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
    }
}
