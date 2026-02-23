using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.ApiIntegration.PageSetting.Referrer;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using BlazorBootstrap;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Services;

namespace MealsOnWheels.SPA.Components.Pages.pagesetting.Referrer.BaseClass
{
    public class AddReferrersBase : CommonComponentBase
    {

        [Inject] protected IReferrerApi referrerApi { get; set; } = null!;
        [Inject] protected ILogger<AddReferrersBase> logger { get; set; } = null!;
        [Inject] protected ICityApi cityApi { get; set; } = null!;
        [SupplyParameterFromForm]
        protected ReferrerRequestDto referrerRequestData { get; set; } = new ReferrerRequestDto(){};
        protected long referrerApplicationId;
        protected bool referrerViewOnly = false;
        protected string referrerStatusValue { get; set; } = "Inactive"; // Default to Inactive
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

            if (!firstRender)
                return;

            try
            {
                LoadingService.ShowLoader();
                await InitializeReferrerFormAsync();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while OnAfterRenderAsync.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        private async Task InitializeReferrerFormAsync()
        {
            referrerRequestData.CreatedBy = UserIdFromSession;
            SaveEditButton = Operation.Create;

            var selectedReferralData = await entityTransferService.GetAsync<ReferrerResponseDto>();
            referrerApplicationId = selectedReferralData?.Id ?? 0;

            SetViewOnlyMode();

            if (referrerApplicationId == 0)
            {
                await InitializeNewReferrerAsync();
            }
            else
            {
                await LoadExistingReferrerAsync();
            }
        }

        private void SetViewOnlyMode()
        {
            if (ViewOnly.HasValue)
            {
                referrerViewOnly = ViewOnly.Value == 1;
            }

            if (referrerViewOnly)
            {
                actionButtonVisibleCss = "custom-dialog";
            }
        }

        private async Task InitializeNewReferrerAsync()
        {
            SaveEditButton = Operation.Create;
            referrerRequestData.Status = "Active";
            referrerRequestData.CreatedOn = DateTime.Now;
            await GetMaxReferralId();
        }

        private async Task LoadExistingReferrerAsync()
        {
            SaveEditButton = referrerViewOnly ? Operation.View : Operation.Edit;
            await GetApplicationDetail(referrerApplicationId);
        }

        private async Task GetApplicationDetail(long id)
        {
            var data = await referrerApi.ReferrerDetailsById(new Models.Common.RequestIdModel() { Id = id });
            if (data.Success)
            {
                var payload = data.Payload!;
                if (payload != null)
                {
                    ReferrerRequestDto obj = new ReferrerRequestDto()
                    {
                        Id = id,
                        CreatedBy = payload.SystemOwner,
                        CreatedOn = payload.CreatedDate,
                        ReferrerName = payload.ReferrerName!,
                        Status = payload.Status!,
                        ReferrerId = payload.ReferrerId ?? 0,

                    };
                    referrerRequestData = obj;
                }
            }
            LoadingService.HideLoader();
            StateHasChanged();

        }
        protected async Task Save()
        {
            try
            {
                LoadingService.ShowLoader();
                var requestData = BuildReferrerRequest();
                var response = await referrerApi.CreateOrUpdateReferrer(requestData);

                if (!response.Success)
                    return;

                if (response.Payload < 1)
                {
                    await ShowToast(ToastType.Warning, ToastMessagesList.ReferrerNameExists.GetDescription());
                    return;
                }

                logger.LogInformation("Referrer details saved successfully.");
                var successMessage = GetSuccessMessage(response.SuccessMessage);

                await InvokeAsync(() =>
                {
                    if (referrerApplicationId == 0)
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
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving referral details.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        private ReferrerRequestDto BuildReferrerRequest()
        {
            return new ReferrerRequestDto
            {
                CreatedBy = UserIdFromSession,
                CreatedOn = DateTime.Now,
                ReferrerName = referrerRequestData.ReferrerName,
                Status = referrerRequestData.Status,
                Id = referrerRequestData.Id
            };
        }

        private string GetSuccessMessage(string? apiMessage)
        {
            if (!string.IsNullOrWhiteSpace(apiMessage))
                return apiMessage;

            return SaveEditButton == Operation.Create
                ? ToastMessagesList.ReferrerCreated.GetDescription()
                : ToastMessagesList.ReferrerUpdated.GetDescription();
        }

        private async Task ShowToast(ToastType type, string message)
        {
            await InvokeAsync(() =>
            {
                TriggerToastMessage.Notify(new ToastMessage(type, message));
            });
        }


        protected void GoBack()
        {
            // Navigates to the previous page
            Navigation.NavigateTo(PageRouteTo.Referrers.GetDescription());

        }
        protected void EditModeActive()
        {
            referrerViewOnly = false;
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

        private async Task GetMaxReferralId()
        {
            try {
                var data = await referrerApi.GetMaxReferralId();
                if (data.Success)
                {
                    var maxId = data.Payload!;
                    referrerRequestData.ReferrerId = maxId+1;
                }
            } catch(Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");

            }
            finally
            {
                StateHasChanged();

            }
        }
    }
}
