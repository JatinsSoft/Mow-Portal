using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Masters.Kitchen.ExitReasons;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components;
namespace MealsOnWheels.SPA.Components.Pages.ExitReasons
{
    public class AddExitReasonsBase : ExitReasonsBase
    {
        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService transferService { get; set; } = default!;
        protected ExitReasonsData exitReasonsData = new ExitReasonsData();
        protected bool exitViewOnly = false;
        protected long applicationId = 0;
        protected string actionButtonVisibleCss = "";
        protected new CustomDialog? confirmDialogRef;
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
                    ExitReasonsData? selectedExitRecord = await transferService.GetAsync<ExitReasonsData>();

                    if (selectedExitRecord != null)
                    {
                        applicationId = selectedExitRecord.Id;
                    }
                    if (ViewOnly != null)
                    {
                        exitViewOnly = ViewOnly.Value == 1;
                    }
                    if (exitViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }
                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        exitReasonsData.Status = CommonEnums.StatusType.ActiveStatus.GetDescription(); 
                    }
                    else
                    {
                        exitReasonsData = selectedExitRecord ?? new ExitReasonsData();
                        SaveEditButton = Operation.Update;
                    }
                }
                catch (Exception exception)
                {
                    await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"Error: failed.")));
                    logger.LogError(exception, "Error Occured in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "AddExitReason", MethodHelper.FormatException(exception), "userEmail");
                }
                finally
                {
                    LoadingService.HideLoader();
                    StateHasChanged();
                }
            }
            if (!firstRender && ViewOnly != null)
            {
                exitViewOnly = ViewOnly.Value == 1;
                StateHasChanged();
            }
        }
        protected async Task Save()
        {
            try
            {
                LoadingService.ShowLoader();
                if (SaveEditButton == Operation.Create)
                {
                    SetEntityParameters(exitReasonsData);
                    var response = await exitReasonsApi.Post(exitReasonsData);
                    if (response.Success)
                    {
                        string successMessage = ToastMessagesList.ExitReasonCreated.GetDescription();
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                            GoBack();
                        });
                        return;
                    }
                    else
                    {
                        if (response.Payload < 1)
                        {
                            await InvokeAsync(() =>
                            {
                                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.DuplicateExitReason.GetDescription()));
                            });
                            return;
                        }
                        logger.LogError("Failed to save Exit Reasons. ");
                    }
                }
                else if (SaveEditButton == Operation.Update)
                {
                    await UpdateExitData(exitReasonsData);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving Exit Reasons details.");
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }
        protected async Task UpdateExitData(ExitReasonsData exitReasonsData)
        {
            try
            {
                UpdateEntityParameters(exitReasonsData);
                var result = await exitReasonsApi.Put(exitReasonsData);
                if (result.Success)
                {
                    confirmationDialog!.Show();
                }
                else
                {
                    if (result.Payload < 1)
                    {
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.DuplicateExitReason.GetDescription()));
                        });
                        return;
                    }
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.ExitReasons ExitReasons |UserEmail:{Email}", "userEmail");
                    Navigation.NavigateTo(PageRouteTo.ExitReasons.GetDescription());
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.ExitReasons ExitReasons |UserEmail:{Email}", "userEmail");
                Navigation.NavigateTo(PageRouteTo.ExitReasons.GetDescription());
            }
        }
        protected void GoBack()
        {
            Navigation.NavigateTo(PageRouteTo.ExitReasons.GetDescription());
        }
        protected void SetEntityParameters(ExitReasonsData exitReason)
        {
            exitReason.SystemChangedBy = UserIdFromSession;
            exitReason.SystemOwner = UserIdFromSession;
            exitReason.CreatedDate = DateTime.Now;
            exitReason.ChangedDate = DateTime.Now;
        }
        protected void UpdateEntityParameters(ExitReasonsData exitReason)
        {
            exitReason.SystemChangedBy = UserIdFromSession;
            exitReason.ChangedDate = DateTime.Now;
        }
        protected void BackConfirmation()
        {
            confirmDialogRef!.Show();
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
