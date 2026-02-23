using BlazorBootstrap;
using MealsOnWheels.SPA.ApiIntegration.Client;
using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Masters.MealPrice;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Masters.MealPrice.BaseClass
{
    public class AddMealPriceBase : CommonComponentBase
    {
        [Inject] protected ILogger<AddMealPriceBase> logger { get; set; } = null!;
        [Inject] protected IMealPriceApi mealPriceApi { get; set; } = null!;
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        [Inject] protected IDhbApi dhbApi { get; set; } = null!;
        [Inject] protected IEntityTransferService entityTransferService { get; set; } = default!;
        [Inject] protected IClientApi clientApi { get; set; } = null!;

        [SupplyParameterFromForm]
        protected MealPriceRequestDto mealPriceRequestData { get; set; } = new MealPriceRequestDto() { };
        private MealPriceRequestDto? selectedClientRecord;
        protected long applicationId;
        protected bool mealPriceViewOnly = false;
        protected string actionButtonVisibleCss = "";
        [Parameter] public int? ViewOnly { get; set; }
        protected CustomDialog? ConfirmDialogRef;
        protected CustomDialog? confirmationDialog;
        protected List<KitchenData> itemKitchen = new();
        protected List<DhbResponse> dhbList { get; set; } = [];
        protected List<KitchenData> kitchenList { get; set; } = new();
        private double previousPrice;
        private enum ConfirmKind { None, Cancel, Save }
        private ConfirmKind _confirmKind = ConfirmKind.None;
        protected string ConfirmMessage { get; set; } = string.Empty;
        protected long selectedDhbId;
        protected string? priceValidationMessage;
        private readonly int priceDecimalPlaces = 2;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await LoadDhbDataAsync();
            await LoadKitchenData();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (!firstRender) return;

            try
            {
                LoadingService.ShowLoader();

                await InitializeMealPriceFormAsync();
                if (mealPriceRequestData.MowDhbId > 0)
                {
                    await LoadDhbData();
                    await LoadKitchenData(mealPriceRequestData.MowDhbId.Value);
                }

                if (mealPriceRequestData.MowKitchenId > 0)
                {
                    var selectedKitchen = kitchenList.FirstOrDefault(k => k.Id == mealPriceRequestData.MowKitchenId);
                    if (selectedKitchen != null)
                    {
                        mealPriceRequestData.Kitchen = selectedKitchen.KitName;
                        mealPriceRequestData.CostCentre = selectedKitchen.CostCenter;
                    }
                }

                if (applicationId != 0)
                {
                    SaveEditButton = mealPriceViewOnly ? Operation.View : Operation.Edit;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in OnAfterRenderAsync");
            }
            finally
            {
                LoadingService.HideLoader();
                await InvokeAsync(StateHasChanged);
            }
        }

        private async Task InitializeMealPriceFormAsync()
        {
            SaveEditButton = Operation.Create;

            var selectedMealData = await entityTransferService.GetAsync<MealPriceResponseDto>();
            applicationId = selectedMealData?.MowKitchenId ?? 0;

            SetViewMode();

            await LoadKitchenData();

            if (applicationId != 0)
            {
                SaveEditButton = mealPriceViewOnly ? Operation.View : Operation.Edit;

                await GetApplicationDetail(applicationId);
                await LoadInitialDataAsync();
                if (mealPriceRequestData?.UnitSellingPrice != null)
                {
                    mealPriceRequestData.UnitSellingPrice =
                        Math.Round(mealPriceRequestData.UnitSellingPrice, priceDecimalPlaces, MidpointRounding.AwayFromZero);
                }
            }

            mealPriceRequestData.CreatedBy = UserIdFromSession;
        }

        private async Task LoadInitialDataAsync()
        {
            try
            {
                await LoadDhbData();

                if (!string.IsNullOrWhiteSpace(mealPriceRequestData.District))
                {
                    var dhb = dhbList.FirstOrDefault(d =>
                        string.Equals(d.DhbName?.Trim(), mealPriceRequestData.District.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (dhb != null)
                    {
                        mealPriceRequestData.MowDhbId = dhb.Id;
                        selectedDhbId = dhb.Id;
                    }
                    else
                    {
                        selectedDhbId = 0;
                    }
                }

                if (selectedDhbId > 0)
                {
                    await LoadKitchenData(selectedDhbId);
                }
                else
                {
                    kitchenList.Clear();
                }

                if (mealPriceRequestData.Id > 0 && kitchenList.Any())
                {
                    var k = kitchenList.FirstOrDefault(x => x.Id == mealPriceRequestData.MowKitchenId);
                    if (k != null)
                    {
                        mealPriceRequestData.Kitchen = k.KitName;
                        mealPriceRequestData.CostCentre = k.CostCenter;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while loading initial Meal Price data");
            }
            finally
            {
                StateHasChanged();
            }
        }

        private void SetViewMode()
        {
            if (ViewOnly.HasValue)
                mealPriceViewOnly = ViewOnly.Value == 1;

            if (mealPriceViewOnly)
                actionButtonVisibleCss = "custom-dialog";
        }

        private async Task LoadKitchenData()
        {
            try
            {
                var result = await kitchenApi.GetKitchenDetails();
                if (result.Success && result.Payload != null)
                {
                    itemKitchen = result.Payload;

                    kitchenList = itemKitchen.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        private async Task LoadDhbDataAsync()
        {
            try
            {
                LoadingService.ShowLoader();

                var result = await kitchenApi.Get();

                if (result.Success && result.Payload != null)
                {
                    dhbList = result.Payload
                 .Where(x => !string.IsNullOrEmpty(x.DhbName))
                 .Select(x => new DhbResponse
                 {
                     Id = x.Id,
                     DhbName = x.DhbName
                 })
                 .DistinctBy(x => x.DhbName)
                 .ToList();
                }
                else
                {
                    dhbList = new List<DhbResponse>();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading DHB (District) list");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        private async Task LoadDhbData()
        {
            try
            {
                var result = await dhbApi.GetDhbData();
                if (result.Success)
                {
                    dhbList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }

        }

        protected async Task OnChangedDhb()
        {
            try
            {
                var selectedDhbId = mealPriceRequestData.MowDhbId ?? 0;

                if (selectedDhbId > 0)
                {
                    await LoadKitchenData(selectedDhbId);

                    mealPriceRequestData.MowKitchenId = 0;
                    mealPriceRequestData.Kitchen = string.Empty;
                    mealPriceRequestData.CostCentre = string.Empty;
                }
                else
                {
                    kitchenList.Clear();
                    mealPriceRequestData.MowKitchenId = 0;
                    mealPriceRequestData.Kitchen = string.Empty;
                    mealPriceRequestData.CostCentre = string.Empty;
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in OnChangedDhb");
            }
        }

        private async Task LoadKitchenData(long selectedDhbId)
        {
            try
            {
                kitchenList.Clear();

                var response = await clientApi.GetKitchenByDhbId(new RequestIdModel { Id = selectedDhbId });

                if (response.Success && response.Payload != null)
                {
                    kitchenList = response.Payload.Select(kitchen => new KitchenData
                    {
                        Id = kitchen.Id,
                        KitName = kitchen.KitName,
                        CostCenter = kitchen.CostCenter
                    }).ToList();

                    logger.LogInformation("Loaded Kitchens for DHB ID {DhbId}: {Kitchens}", selectedDhbId, string.Join(", ", kitchenList.Select(k => k.KitName)));
                }
                else
                {
                    logger.LogWarning("No kitchens found for DHB ID: {DhbId}", selectedDhbId);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while loading kitchens for DHB ID: {DhbId}", selectedDhbId);
            }
            finally
            {
                StateHasChanged();
            }
        }

        private async Task GetApplicationDetail(long id)
        {
            var response = await mealPriceApi.MealPriceDetailById(new RequestIdModel() { Id = id });

            if (response.Success && response.Payload != null)
            {
                var p = response.Payload;
                previousPrice = p.UnitSellingPrice;

                mealPriceRequestData.Id = p.MyRowId;
                mealPriceRequestData.District = p.District;
                mealPriceRequestData.Kitchen = p.Kitchen;
                mealPriceRequestData.MowKitchenId = p.MowKitchenId;
                mealPriceRequestData.MowDhbId = p.MowDhbId;
                mealPriceRequestData.CostCentre = p.CostCentre;
                mealPriceRequestData.UnitSellingPrice = p.UnitSellingPrice;
                mealPriceRequestData.CreateDate = p.CreateDate;
                mealPriceRequestData.ModifiedDate = p.ModifiedDate;
                mealPriceRequestData.CreatedBy = p.CreatedBy ?? 0;
                mealPriceRequestData.ModifiedBy = p.ModifiedBy ?? 0;
            }

            StateHasChanged();
        }

        protected async Task Save()
        {
            try
            {
                LoadingService.ShowLoader();

                if (mealPriceRequestData.UnitSellingPrice <= 1)
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, AppConstants.ToastMessages.EnterMealPrice));
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, AppConstants.ToastMessages.MealPriceMore1D));
                    return;
                }

                if (SaveEditButton == Operation.Edit)
                {
                    mealPriceRequestData.ModifiedBy = UserIdFromSession;
                    _confirmKind = ConfirmKind.Save;
                    ConfirmMessage = AppConstants.ToastMessages.MessageConfirm;
                    ConfirmDialogRef!.Show();
                    return;
                }
                if (SaveEditButton == Operation.Create)
                {
                    await PerformSave();
                    return;
                }


                await PerformSave();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error saving meal price");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        private async Task PerformSave()
        {
            var dhb = dhbList.FirstOrDefault(d => d.Id == mealPriceRequestData.MowDhbId);
            if (dhb != null)
                mealPriceRequestData.District = dhb.DhbName ?? "";

            var kitchen = kitchenList.FirstOrDefault(k => k.Id == mealPriceRequestData.MowKitchenId);
            if (kitchen != null)
            {
                mealPriceRequestData.Kitchen = kitchen.KitName;
                mealPriceRequestData.CostCentre = kitchen.CostCenter;
            }

            var result = await mealPriceApi.CreateOrUpdateMealPrice(mealPriceRequestData);
            if (result.Success && result.Payload == -1)
            {
                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, AppConstants.ToastMessages.DuplicateCheck));
                return;
            }
            if (result.Success)
            {
                string message = SaveEditButton == Operation.Create
                    ? ToastMessagesList.MealPriceCreated.GetDescription()
                    : ToastMessagesList.MealPriceUpdated.GetDescription();

                TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, message));
                GoBack();
            }
            else
            {
                TriggerToastMessage.Notify(
                    new ToastMessage(ToastType.Danger, AppConstants.ToastMessages.MessageNotSaved));
            }
        }

        protected async void OnConfirm(bool confirmed)
        {
            try
            {
                if (!confirmed)
                {
                    if (_confirmKind == ConfirmKind.Save)
                    {
                        StateHasChanged();
                    }
                    return;
                }

                if (_confirmKind == ConfirmKind.Save)
                {
                    await PerformSave();
                }
                else if (_confirmKind == ConfirmKind.Cancel)
                {
                    GoBack();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in OnConfirm");
            }
            finally
            {
                _confirmKind = ConfirmKind.None;
            }
        }

        protected void GoBack()
        {
            Navigation.NavigateTo(PageRouteTo.Mealprice.GetDescription());
        }

        protected void BackConfirmation()
        {
            if (SaveEditButton == Operation.Create)
                GoBack();
            else
            {
                _confirmKind = ConfirmKind.Cancel;
                ConfirmMessage = "Are you sure you want to cancel changes?";
                ConfirmDialogRef!.Show();
            }
        }

        protected async void OnBackConfirmed(bool confirmed)
        {
            if (!confirmed)
            {
                _confirmKind = ConfirmKind.None;
                return;
            }

            if (_confirmKind == ConfirmKind.Save)
            {
                await PerformSave();
            }
            else
            {
                GoBack();
            }

            _confirmKind = ConfirmKind.None;
        }

        protected void EditModeActive()
        {
            mealPriceViewOnly = false;
            SaveEditButton = Operation.Edit;
            actionButtonVisibleCss = "";
        }

        protected void OnKitchenChanged(long kitchenId)
        {
            var selectedKitchen = kitchenList.FirstOrDefault(x => x.Id == kitchenId);

            if (selectedKitchen != null)
            {
                mealPriceRequestData.MowKitchenId = selectedKitchen.Id;
                mealPriceRequestData.Kitchen = selectedKitchen.KitName;
                mealPriceRequestData.CostCentre = selectedKitchen.CostCenter;
            }

            StateHasChanged();
        }

        protected void KitchenChangedWrapper()
        {
            OnKitchenChanged(mealPriceRequestData.MowKitchenId);
        }

        protected void GoBackWrapper(bool _)
        {
            GoBack();
        }

        protected void ValidatePrice(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out decimal value))
            {
                if (value <= 1)
                {
                    priceValidationMessage = AppConstants.ToastMessages.SellingPriceValidation;
                }
                else
                {
                    priceValidationMessage = null;
                    mealPriceRequestData.UnitSellingPrice = (double)value;
                }
            }
            else
            {
                priceValidationMessage = AppConstants.ToastMessages.SellingPriceValidation;
            }
        }
    }
}
