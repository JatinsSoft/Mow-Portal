using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.Common;

namespace MealsOnWheels.SPA.Components.Pages.Masters.MealType.BaseClass
{
    public class AddMealTypeBase : CommonComponentBase
    {
        [Inject] protected ILogger<AddMealTypeBase> logger { get; set; } = null!;

        [Inject] protected IMealTypeApi mealTypeApi { get; set; } = null!;
        [Inject] protected IEntityTransferService transferService { get; set; } = null!;

        [Parameter] public int? ViewOnly { get; set; }

        [SupplyParameterFromForm]
        protected MealTypeRequestDto mealTypeRequestData { get; set; } = new MealTypeRequestDto()
        {};
        [Inject] protected StateContainer<int> applicationStateContainer { get; set; } = null!;
        protected List<MealTypeRequestDto> mealType { get; set; } = [];
        long applicationId;
        protected bool mealTypeViewOnly = false;
        protected string actionButtonVisibleCss = "";
        protected CustomDialog? confirmationDialog;
        protected string mealTypeStatusValue { get; set; } = "Inactive"; // Default to Inactive
        protected List<DynamicButtonModel> feedBackButtonList = new()
                {
                    new DynamicButtonModel { LabelValue = "MN", LabelText = "Main", },
                    new DynamicButtonModel { LabelValue = "DS", LabelText = "Dessert" },
                    new DynamicButtonModel { LabelValue = "FDS", LabelText =  "Frozen Dessert" },
                    new DynamicButtonModel { LabelValue = "FMN", LabelText = "Frozen Main" },
                };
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

                    MealTypeResponseDto? selectedMealTypeRecord = await transferService.GetAsync<MealTypeResponseDto>();

                    if (selectedMealTypeRecord != null)
                    {
                        applicationId = selectedMealTypeRecord.Id;
                        logger.LogInformation("Selected MealTypeRecord ID: {ApplicationId}", applicationId);
                    }

                    if (ViewOnly != null)
                    {
                        mealTypeViewOnly = ViewOnly.Value == 1;
                    }

                    await LoadMealTypeData();
                    mealTypeRequestData.SystemOwner = UserIdFromSession;
                    SaveEditButton = Operation.Create;
                    if (mealTypeViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }

                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        mealTypeRequestData.Status = CommonEnums.StatusType.ActiveStatus.GetDescription();
                    }
                   
                    else
                    {
                        SaveEditButton = mealTypeViewOnly ? Operation.View : Operation.Edit;
                        logger.LogInformation("Calling GetApplicationDetail with ID: {ApplicationId}", applicationId);
                        await GetApplicationDetail(applicationId);
                    }
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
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
                var data = await mealTypeApi.MealTypeDetailById(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success)
                {
                    var payload = data.Payload!;
                    if (payload != null)
                    {
                        MealTypeRequestDto obj = new()
                        {
                            Id = id,
                            MealCategory = payload.MealCategory,
                            MealName = payload.MealName,
                            MealId = payload.MealId,
                            ShortName = payload.ShortName,
                            IsSpl = payload.IsSpl,
                            Status = payload.Status,
                            CreatedDate=payload.CreatedDate,
                            
                        };
                        mealTypeRequestData = obj;
                    }
                }
                else
                {
                    logger.LogError("Failed to fetch meal type details. Error: {ErrorMessage}", data.SuccessMessage);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while fetching meal type details for ID: {Id}", id);
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        private async Task LoadMealTypeData()
        {
            try
            {
                var result = await mealTypeApi.GetMealCategoryData();
                if (result.Success)
                {
                
                    mealType = result.Payload!.OrderBy(x => x.MealCategory).ToList();
                }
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
        protected async Task<ServiceOperationResult<List<MealTypeRequestDto>>> GetMealTypeData()
        {
            return await mealTypeApi.GetMealCategoryData();
        }


        protected async Task Save()
        {
            try
            {
                
                MealTypeRequestDto requestData = mealTypeRequestData;
                requestData.IsSpl = mealTypeRequestData.IsSpl ?? false;
                var response = await mealTypeApi.CreateOrUpdateMealType(requestData);
                if (response.Success)
                {
                    if (response.Payload < 1 )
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
                        successMessage = ToastMessagesList.MealTypeCreated.GetDescription();
                    }
                    else
                    {
                        successMessage = ToastMessagesList.MealTypeUpdated.GetDescription();
                    }
                    await HandlePostSave(successMessage);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving MealType details.");
            }
            finally
            {
                StateHasChanged();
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

        protected void OnChangedMealType(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                var owner = feedBackButtonList.Find(x => x.LabelValue == e.Value.ToString());
                if (owner != null)
                {
                    mealTypeRequestData.MealCategory = owner.LabelValue;
                }
            }
        }

        protected void GoBack()
        {
            Navigation.NavigateTo(PageRouteTo.MealType.GetDescription());
        }
        protected CustomDialog? confirmDialogRef;

        protected void EditModeActive()
        {
            mealTypeViewOnly = false;
            SaveEditButton = Operation.Edit;
            actionButtonVisibleCss = "";
        }


        protected void BackConfirmation()
        {
            if (confirmDialogRef != null)
            {
                confirmDialogRef.Show();
            }
          
        }

        protected void OnBackConfirmed(bool confirmed)
        {
            if (confirmed)
            {
                GoBack();
            }

        }
        protected void OnCancel()
        {
            Navigation.NavigateTo("mealtype", forceLoad: true);

        }

    }
}
