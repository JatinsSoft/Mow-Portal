using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Components.Models.Common.MultiSelectData;
using BlazorBootstrap;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.Common;
namespace MealsOnWheels.SPA.Components.Pages.Masters.Kitchen.BaseClass
{
    public class AddKitchenBase : KitchenBase
    {
        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService transferService { get; set; } = default!;

        protected KitchenData kitchenData = new();
        protected bool kitchenViewOnly = false;
        protected List<Item> selectedDhbItems = new();
        protected long applicationId = 0;
        protected List<CityRequestDto> itemsCity = new();
        protected string actionButtonVisibleCss = "";
        protected TimeOnly cutoffTimeOnly { get; set; } = new TimeOnly(12, 0);
        protected TimeOnly forecastCutoffTimeOnly { get; set; } = new TimeOnly(13, 0);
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
                    LoadingService.ShowLoader();

                    KitchenData?  selectedKitchenRecord = await transferService.GetAsync<KitchenData>();

                    if (selectedKitchenRecord !=null)
                    {
                        applicationId = selectedKitchenRecord.Id;
                    }

                    if(ViewOnly !=null)
                    {
                        kitchenViewOnly = ViewOnly.Value == 1;
                    }
                    
                    await LoadCityAndDhbData();

                    dhbNamesList.ForEach(dhb => dhb.IsSelected = false);

                    if (kitchenViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }

                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        kitchenData.CutoffTime = DateTime.Today.Add(cutoffTimeOnly.ToTimeSpan());
                        kitchenData.ForecastCutoffTime = DateTime.Today.Add(forecastCutoffTimeOnly.ToTimeSpan());
                        kitchenData.Status = CommonEnums.StatusType.ActiveStatus.GetDescription();
                    }
                    else
                    {
                        kitchenData = new KitchenData();
                        
                        await GetKitchenData(applicationId);
                        
                        SaveEditButton = Operation.Update;
                    }
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component KitchenBase |UserEmail:{Email}", "userEmail");
                }
                finally
                {
                    LoadingService.HideLoader();
                    StateHasChanged();
                }
            }

            if(!firstRender && ViewOnly != null)
            {
                kitchenViewOnly = ViewOnly.Value == 1;
                StateHasChanged();
            }
        }
        protected async Task GetKitchenData(long Id)
        {
            var result = await kitchenApi.Get(new RequestIdModel { Id = Id });
            if (result.Success && result.Payload != null)
            {
                kitchenData = result.Payload;
                GetTimeOnlyValues();
                if (kitchenData.DhbNames != null && kitchenData.DhbNames.Count > 0)
                {
                    selectedDhbItems = dhbNamesList
                        .Where(dhb => kitchenData.DhbNames.Contains(dhb.Name))
                        .Select(dhb => new Item { Id = dhb.Id, Name = dhb.Name, IsSelected = true })
                        .ToList();
                    dhbNamesList.ForEach(dhb => dhb.IsSelected = kitchenData.DhbNames.Contains(dhb.Name));
                }
                StateHasChanged();
            }
            else
            {
                logger.LogError("Error Occurred in MealsOnWheels.SPA.Component KitchenBase |UserEmail:{Email}", "userEmail");
            }
        }
        protected async Task Save()
        {
            try
            {
                LoadingService.ShowLoader();
                SetTimeOnlyValues();
                if (SaveEditButton == Operation.Create)
                {
                    SetEntityParameters(kitchenData);
                    var response = await kitchenApi.Post(kitchenData);
                    if (response.Success)
                    {
                        string successMessage = ToastMessagesList.KitchenCreated.GetDescription();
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
                                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.DuplicateKitchen.GetDescription()));
                            });
                            return;
                        }
                        else
                        {
                            await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"Error: failed.")));
                            logger.LogError("Failed to save kitchen details.");
                        }
                    }
                }
                else if (SaveEditButton == Operation.Update)
                {
                    await UpdateKitchenData(kitchenData);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving kitchen details.");
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }
        private async Task LoadCityAndDhbData()
        {
            try
            {
                LoadingService.ShowLoader();
                var dhbTask = kitchenApi.Get();
                var cityTask = kitchenApi.GetCityData();
                await Task.WhenAll(dhbTask, cityTask);
                if (dhbTask.Result.Success && dhbTask.Result.Payload != null)
                {
                    dhbNamesList = dhbTask.Result.Payload
                        .Select(d => new Item { Name = d?.DhbName ?? string.Empty})
                        .ToList();
                }
                else
                {
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Component KitchenBase |UserEmail:{Email}", "userEmail");
                }
                if (cityTask.Result.Success && cityTask.Result.Payload != null)
                {
                    itemsCity = cityTask.Result.Payload;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred in LoadCityAndDhbData");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        protected async Task UpdateKitchenData(KitchenData kitchenData)
        {
            try
            {
                LoadingService.ShowLoader();
                UpdateEntityParameters(kitchenData);
                var result = await kitchenApi.Put(kitchenData);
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
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.DuplicateKitchen.GetDescription()));
                        });
                        return;
                    }
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Component KitchenBase |UserEmail:{Email}", "userEmail");
                    Navigation.NavigateTo(PageRouteTo.Kitchen.GetDescription());
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while updating kitchen details.");
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }
        protected void OnChangedCity(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = itemsCity.Find(x => x.Id == selectedId);
                kitchenData.CityName = owner?.Name ?? string.Empty;
            }
        }
        protected void OnChangedDhb(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                kitchenData.DhbNames = [];
                kitchenData.DhbNames = new List<string> { e?.Value.ToString() ?? string.Empty};
            }
        }

        protected void OnSelectedDhb(List<Item> updatedList)
        {
            var changedItem = updatedList
                .FirstOrDefault(item =>
                    selectedDhbItems.All(prev => prev.Name != item.Name) ||
                    selectedDhbItems.Any(prev => prev.Name == item.Name && prev.IsSelected != item.IsSelected)
                );
            foreach (var item in dhbNamesList)
            {
                if (item.Name == changedItem?.Name)
                {
                    item.IsSelected = changedItem.IsSelected;
                }
            }
            selectedDhbItems = dhbNamesList.Where(x => x.IsSelected).ToList();
            kitchenData.DhbNames = selectedDhbItems.Select(x => x.Name).ToList();
            StateHasChanged();
        }

        protected bool showDetails = false;
        protected void ToggleDriversAssociationAndRoutes()
        {
            showDetails = !showDetails;
            StateHasChanged();
        }
        protected void GoBack()
        {
            Navigation.NavigateTo(PageRouteTo.Kitchen.GetDescription());
        }
        protected void GetTimeOnlyValues()
        {
            if (kitchenData.CutoffTime.HasValue)
                cutoffTimeOnly = TimeOnly.FromDateTime(kitchenData.CutoffTime.Value);
            if (kitchenData.ForecastCutoffTime.HasValue)
                forecastCutoffTimeOnly = TimeOnly.FromDateTime(kitchenData.ForecastCutoffTime.Value);
        }
        protected void SetTimeOnlyValues()
        {
            var today = DateTime.Today;
            kitchenData.CutoffTime = today.Add(cutoffTimeOnly.ToTimeSpan());
            kitchenData.ForecastCutoffTime = today.Add(forecastCutoffTimeOnly.ToTimeSpan());
        }
        protected void SetEntityParameters(KitchenData kitchen)
        {
            kitchen.SystemChangedBy = UserIdFromSession;
            kitchen.SystemOwner = UserIdFromSession;
            kitchen.CreatedDate = DateTime.Now;
            kitchen.ChangedDate = DateTime.Now;
        }
        protected void UpdateEntityParameters(KitchenData kitchen)
        {
            kitchen.SystemChangedBy = UserIdFromSession;
            kitchen.ChangedDate = DateTime.Now;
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
    }
}
