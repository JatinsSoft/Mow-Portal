using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.Common.MultiSelectData;

namespace MealsOnWheels.SPA.Components.Pages.Masters.SpecialInstruction.BaseClass
{
    public class AddSpecialInstructionBase : CommonComponentBase
    {

        [Inject] protected ISpecialInstructionApi specialInstructionApi { get; set; } = null!;
        [Inject] protected ILogger<AddSpecialInstructionBase> logger { get; set; } = null!;

        [SupplyParameterFromForm]
        protected SpecialInstructionResponseDto specialInsRequestData { get; set; } = new SpecialInstructionResponseDto()
        {

        };
        protected List<MealTypeModel> mealTypeList { get; set; } = [];

        protected long specialInsApplicationId;
        protected bool specialInsViewOnly = false;
        protected string specialInsStatusValue { get; set; } = "Inactive"; // Default to Inactive
        protected string actionButtonVisibleCss = "";
        protected CustomDialog?confirmDialogRef;
        protected CustomDialog? confirmationDialog;

        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService entityTransferService { get; set; } = default!;
        protected List<Item> selectedMealType = new();
        protected List<Item> mealTypeListData = [];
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
                    await GetMealTypeData();
                    LoadingService.ShowLoader();
                    specialInsRequestData.SystemOwner =  UserIdFromSession;
                    SaveEditButton = Operation.Create;

                    SpecialInstructionResponseDto? selectedDhbData = await entityTransferService.GetAsync<SpecialInstructionResponseDto>();

                    if (selectedDhbData != null)
                    {
                        specialInsApplicationId = selectedDhbData.Id;
                    }

                    if (ViewOnly != null)
                    {
                        specialInsViewOnly = ViewOnly.Value == 1;
                    }

                    if (specialInsViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }


                    if (specialInsApplicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        await GetMaxSplInsIdId();
                    }
                    else
                    {
                        SaveEditButton = specialInsViewOnly ? Operation.View : Operation.Edit;
                        await GetApplicationDetail(specialInsApplicationId);
                    }
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");
                }
                finally
                {
                    LoadingService.HideLoader();
                    StateHasChanged();

                }
            }
        }
        private async Task GetMealTypeData()
        {
            try
            {
                StateHasChanged();
                mealTypeList.Clear();
                mealTypeListData.Clear();
                var result = await specialInstructionApi.GetMealTypeData();
                if (result.Success)
                {
                    mealTypeList.Clear();
                    if (result.Payload != null)
                    {
                        mealTypeList.AddRange([..result.Payload]);
                        mealTypeListData = mealTypeList.Where(x=>x.IsSpl==true && x.Status=="Active" && !string.IsNullOrEmpty(x.MealName)).Select(x => new Item
                        {
                            Id = x.Id!,
                            Name = x.MealName!,
                            IsSelected = false
                        }).ToList();
                    }
                }
                 
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while GetMealTypeData");
            }
            finally
            { 
                StateHasChanged();
            }

        }
        
        private async Task GetApplicationDetail(long id)
        {
            var data = await specialInstructionApi.SpecialInstructionDetailsById(new Models.Common.RequestIdModel() { Id = id });
            if (data.Success)
            {
                var payload = data.Payload!;
                if (payload != null)
                {
                    SpecialInstructionResponseDto obj = new SpecialInstructionResponseDto()
                    {
                        Id = id,
                        SystemOwner = payload.SystemOwner,
                        Status = payload.Status!,
                        CreatedDate = payload.CreatedDate,
                        SplInstName = payload.SplInstName,
                        SplInstId= payload.SplInstId,
                        MealId = payload.MealId
                        
                    };
                    specialInsRequestData = obj;
                    if (obj.MealId.Count > 0)
                    {
                        // Map MealId list to selectedMealType
                        foreach (var meal in mealTypeListData)
                        {
                            meal.IsSelected = payload.MealId.Contains(meal.Id);
                        }

                        // Update selectedMealType with the selected items
                        selectedMealType = mealTypeListData.Where(x => x.IsSelected).ToList();
                    }
                
                }
            }
            LoadingService.HideLoader();
            StateHasChanged();

        }
        protected void OnSelectedDhb(List<Item> updatedList)
        {
            var changedItem = updatedList.FirstOrDefault(item => selectedMealType.All(prev => prev.Id != item.Id));
            foreach (var item in mealTypeListData)
            {
                if (item.Name == changedItem?.Name)
                {
                    item.IsSelected = changedItem.IsSelected;
                }
            }
            selectedMealType = mealTypeListData.Where(x => x.IsSelected).ToList();
            specialInsRequestData.MealId.Clear();
            specialInsRequestData.MealId = selectedMealType.Select(x => x.Id).ToList();
            StateHasChanged();
        }
        protected async Task Save()
        {

            try
            {
                LoadingService.ShowLoader();
                SpecialInstructionRequestDto requestData = new()
                {
                    Id = SaveEditButton == Operation.Create ? 0 : specialInsRequestData.Id,
                    SplInstName = specialInsRequestData.SplInstName,
                    Status = SaveEditButton == Operation.Create ? "Active" : specialInsRequestData.Status,
                    SystemOwner = specialInsRequestData.SystemOwner,
                    MealTypeId = selectedMealType.Select(x => x.Id).ToList(),
                };
                var response = await specialInstructionApi.CreateOrUpdateSpecialInstruction(requestData);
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
                    logger.LogInformation("Special instruction details saved successfully.");
                    string successMessage;
                    if (SaveEditButton == Operation.Create)
                    {
                        successMessage =ToastMessagesList.SpecialInstructionCreated.GetDescription();
                    }
                    else
                    {
                        successMessage =ToastMessagesList.SpecialInstructionUpdated.GetDescription();
                    }

                    await InvokeAsync(() =>
                    {
                        if (specialInsApplicationId == 0)
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                            GoBack();
                        }
                        else
                        {
                            confirmationDialog!.Show();
                        }
                    });

                } 
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while save data");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();

            }
        }

        protected void GoBack()
        {
            // Navigates to the previous page
            Navigation.NavigateTo(PageRouteTo.SpecialInstruction.GetDescription());

        }
        protected void EditModeActive()
        {
            specialInsViewOnly = false;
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
        private async Task GetMaxSplInsIdId()
        {
            try
            {
                var data = await specialInstructionApi.GetMaxSpecialInstructionId();
                if (data.Success)
                {
                    var maxId = data.Payload!;
                    specialInsRequestData.SplInstId = maxId+1;
                }
            }
            catch (Exception ex)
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
