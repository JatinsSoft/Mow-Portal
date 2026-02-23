using BlazorBootstrap;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using FluentValidation;
using MealsOnWheels.SPA.ApiIntegration.Referral;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Referral;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Referral.BaseClass
{
    public class AddReferralBase : CommonComponentBase
    {
        [Inject] protected ILogger<AddReferralBase> logger { get; set; } = null!;
        [Inject] protected IReferralApi referralApi { get; set; } = null!;
        [SupplyParameterFromForm] protected ReferralFormDto referralFormDto { get; set; } = new ReferralFormDto();
        [Inject] protected IEntityTransferService entityTransferService { get; set; } = default!;
        [Inject] protected IValidator<ReferralFormDto> validator { get; set; } = null!;
        protected List<CityResponseDto> cityList { get; set; } = [];
        protected List<EthnicityResponseDto> ethnicityList { get; set; } = [];
        protected List<MealTypeResponseDto> mealTypeDataList { get; set; } = [];
        protected List<SpecialInstructionResponseDto> specialInstructionList { get; set; } = [];
        protected List<ReferrerResponseDto> referralIDList { get; set; } = [];
        protected List<DhbNameData> itemRegion = new();
        protected List<KitchenData> itemKitchen = new();
        protected List<RoutesData> filteredRouteList { get; set; } = [];
        protected string dateFormat = "MM/dd/yyyy";

        protected List<string> DaysOfWeek = new()
        {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday"
        };
        protected HashSet<string> SelectedDays = new();
        [Parameter] public int? ViewOnly { get; set; }
        long applicationId;
        protected bool referralViewOnly = false;
        protected string actionButtonVisibleCss = "";

        protected DateTime? DateOfFirstDelivery
        {
            get => referralFormDto.DateOfFirstDelivery == default ? (DateTime?)null : referralFormDto.DateOfFirstDelivery;
            set => referralFormDto.DateOfFirstDelivery = value;
        }

        protected DateTime? DateOfLastDelivery
        {
            get => referralFormDto.DateOfLastDelivery == default ? (DateTime?)null : referralFormDto.DateOfLastDelivery;
            set => referralFormDto.DateOfLastDelivery = value;
        }
        protected DateTime? ReferralDate
        {
            get => referralFormDto.ReferralDate == default ? (DateTime?)null : referralFormDto.ReferralDate;
            set => referralFormDto.ReferralDate = value;
        }
        protected DateTime? AltDateOfBirth
        {
            get => referralFormDto.AltDateOfBirth == default ? (DateTime?)null : referralFormDto.AltDateOfBirth;
            set => referralFormDto.AltDateOfBirth = value;
        }

        protected DateTime? AltStartDate
        {
            get => referralFormDto.AltStartDate == default ? (DateTime?)null : referralFormDto.AltStartDate;
            set => referralFormDto.AltStartDate = value;
        }

        protected DateTime? AltEndDate
        {
            get => referralFormDto.AltEndDate == default ? (DateTime?)null : referralFormDto.AltEndDate;
            set => referralFormDto.AltEndDate = value;
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await LoadCityData();
            await LoadEthnicityData();
            await LoadMealTypes();
            await LoadSpecialInstructionData();
            await LoadReferalData();
            await LoadRegionCity();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                try
                {
                    LoadingService.ShowLoader();
                    referralFormDto.CreatedBy = UserIdFromSession;
                    SaveEditButton = Operation.Create;


                    ReferralFormDto? selectedRefId = await entityTransferService.GetAsync<ReferralFormDto>();

                    if (selectedRefId != null)
                    {
                        applicationId = selectedRefId.MoWId;
                        if (!string.IsNullOrWhiteSpace(referralFormDto.DaysRequired))
                            SelectedDays = referralFormDto.DaysRequired.Split(',').Select(s => s.Trim()).ToHashSet();
                    }

                    if (ViewOnly != null)
                    {
                        referralViewOnly = ViewOnly.Value == 1;
                    }

                    if (referralViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }
                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        referralFormDto.HearingDetails = "Good";
                        referralFormDto.SightDetails = "Good";
                        referralFormDto.MobilityDetails = "Good";
                        referralFormDto.AltAdviceAboutCost = "Yes";
                        referralFormDto.Gender = "Male";
                    }
                    else
                    {
                        SaveEditButton = referralViewOnly ? Operation.View : Operation.Edit;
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
        #region Load City and Change city
        private async Task LoadCityData()
        {
            try
            {
                var result = await referralApi.GetCityList();
                if (result.Success)
                {
                    cityList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                logger.LogError(ex, "Error Occurred while LoadCityData");
            }
            finally
            {
                StateHasChanged();
            }
        }
        protected void OnChangedCity(ChangeEventArgs e)
        {
            try
            {
                if (e.Value != null)
                {
                    var owner = cityList.Find(x => x.Name == e.Value.ToString());
                    if (owner != null)
                    {
                        referralFormDto.City = owner.Name!;
                    }
                }
                else
                {
                    referralFormDto.City = null!; // Reset if no valid selection
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while OnChangedCity");
            }
            
        }
        #endregion

        #region Load Ethnicity and Change Ethnicity
        private async Task LoadEthnicityData()
        {
            try
            {
                var result = await referralApi.GetEthnicityList();
                if (result.Success)
                {
                    ethnicityList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                logger.LogError(ex, "Error Occurred while LoadEthnicityData");
            }

        }

        protected void OnChangedEthnicity(ChangeEventArgs e)
        {
            try
            {
                if (e.Value != null)
                {
                    var owner = ethnicityList.Find(x => x.Name == e.Value.ToString());
                    if (owner != null)
                    {
                        referralFormDto.Ethnicity = owner.Name!;
                    }
                }
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Error Occurred while OnChangedEthnicity");
            }
            
        }
        #endregion

        #region Load Meal Types
        private async Task LoadMealTypes()
        {
            try
            {
                var result = await referralApi.MealTypeList();
                if (result.Success)
                {
                    mealTypeDataList = result.Payload!.Where(x => x.Status != null && x.Status.ToLower().Equals("active")).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                logger.LogError(ex, "Error Occurred while LoadMealTypes");
            }
            finally
            {
                StateHasChanged();
            }
        }
        #endregion
        #region Load Special Instruction
        private async Task LoadSpecialInstructionData()
        {
            try
            {
                var searchPaginationRequest = new SearchPaginationRequest()
                {
                    PaginationRequestDto = new PaginationRequest() { PageSize = 99999 },
                    Search = "",
                    IsActive = true
                };
                await GetSpecialInstructionData(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while fething special instruction data");

            }
            finally
            {
                StateHasChanged();
            }
        }
        private async Task GetSpecialInstructionData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                StateHasChanged();
                var result = await FetchSpecialInstructionListData(paginationRequest);
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            specialInstructionList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            specialInstructionList = [.. result.Payload];
                        }

                    }
                }

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while GetSpecialInstructionData");

            }
            finally
            {
                StateHasChanged();
            }

        }
        protected async Task<ServiceOperationPaginatedResult<List<SpecialInstructionResponseDto>, PaginationInformation>> FetchSpecialInstructionListData(SearchPaginationRequest specialInsListRequest)
        {
            return await referralApi.GetSpecialInstructionListWithFilter(specialInsListRequest ?? new SearchPaginationRequest());
        }
        #endregion
        #region Load Referrer List and Change Referrer
        private async Task LoadReferalData()
        {
            try
            {
                var result = await referralApi.GetReferrerList();
                if (result.Success)
                {
                    referralIDList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                logger.LogError(ex, "Error Occurred while LoadReferalData");
            }

        }
        protected void OnChangedReferralId(ChangeEventArgs e)
        {
            try
            {
                if (e.Value == null || string.IsNullOrEmpty(e.Value.ToString()))
                {
                    referralFormDto.ReferrerId = null!;
                }
                else if (!string.IsNullOrEmpty(e.Value.ToString()))
                {
                    var owner = referralIDList.Find(x => x.ReferrerName == e.Value.ToString());
                    if (owner != null)
                    {
                        referralFormDto.ReferrerId = owner.ReferrerName!;
                    }
                    else
                    {
                        referralFormDto.ReferrerId = null!;
                    }
                }
                else
                {
                    referralFormDto.ReferrerId = null!;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while OnChangedReferralId");
            }
            
        }
        #endregion

        #region Load Region DHB and change  Region
        private async Task LoadRegionCity()
        {
            try
            {
                var result = await referralApi.GetDhb();
                if (result.Success && result.Payload != null)
                {
                    itemRegion = result.Payload.Select(k => new DhbNameData { DhbName = k.DhbName }).ToList();

                }
                else
                {
                    itemRegion = new List<DhbNameData>();
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Components.Pages.Masters.Template {Component}  |UserEmail:{Email}", "TemplateList", "userEmail");
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  MealsOnWheels.SPA.Components.Pages.Masters.Template {Component} {Exception} |UserEmail:{Email}", "TemplateList", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                StateHasChanged();
            }

        }
        protected async Task OnChangedRegion(ChangeEventArgs e)
        {
            try
            {
                if (e.Value != null)
                {
                    var owner = itemRegion.Find(x => x.DhbName == e.Value.ToString());
                    if (owner != null)
                    {
                        referralFormDto.AltRegion = owner.DhbName!;
                        await LoadKitchenData(owner.DhbName!);
                    }
                }
                else
                {
                    referralFormDto.AltRegion = null!; // Reset if no valid selection
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while OnChangedRegion");
            }
            
            StateHasChanged();
        }
        #endregion

        #region Load Kitchen or Route and Change Kitchen or change Route
        private async Task LoadKitchenData(string selectedId)
        {
            try
            {
                // Clear the existing kitchen list
                itemKitchen.Clear();
                LoadingService.ShowLoader();
                var searchRequest = new SearchPaginationRequest
                {
                    PaginationRequestDto = new PaginationRequest() { PageSize = 99999 },
                    SearchByEntity = selectedId,
                    IsActive = true,
                };
                var response = await FetchKitchenListData(searchRequest);

                if (response.Success && response.Payload != null)
                {
                    // Populate the itemKitchen list with the fetched data
                    itemKitchen = response.Payload.Select(kitchen => new KitchenData
                    {
                        Id = kitchen.Id,
                        KitName = kitchen.KitName,
                        CutoffTime = kitchen.CutoffTime
                    }).ToList();

                    logger.LogInformation("Loaded Kitchens {Kitchens}", string.Join(", ", itemKitchen.Select(k => k.KitName)));
                }
                else
                {
                    logger.LogWarning("No kitchens found");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while loading kitchens");
            }
            finally
            {
                // Update the UI
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        protected async Task<ServiceOperationPaginatedResult<List<KitchenData>, PaginationInformation>> FetchKitchenListData(SearchPaginationRequest dhbListRequest)
        {
            return await referralApi.GetPaginatedKitchenList(dhbListRequest ?? new SearchPaginationRequest());
        }
        protected async Task OnChangedKitchen(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                referralFormDto.Kitchen = e.Value.ToString()!;
                var kitList = itemKitchen.FirstOrDefault(x => x.KitName == e.Value.ToString());
                logger.LogInformation("Selected Kitchen ID: {Kitchen}", e.Value.ToString());
                LoadingService.ShowLoader();
                try
                {
                    if (kitList != null)
                    {
                        var response = await referralApi.GetRoutesByKitchenId(new RequestIdModel { Id = kitList.Id });

                        if (response.Success && response.Payload != null)
                        {
                            filteredRouteList = response.Payload.Select(route => new RoutesData
                            {
                                Id = route.Id,
                                RouteName = route.RouteName
                            }).ToList();
                            logger.LogInformation("Routes loaded for Kitchen ID {KitchenId}: {Routes}", kitList.Id, string.Join(", ", filteredRouteList.Select(r => r.RouteName)));
                        }
                        else
                        {
                            logger.LogWarning("No routes found for Kitchen ID: {KitchenId}", kitList.Id);
                        }
                    }
                    else
                    {
                        filteredRouteList.Clear();
                    }
                    // Fetch routes by Kitchen ID

                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error fetching routes for Kitchen ID: {Kitchen}", e.Value.ToString());
                }
                finally
                {
                    LoadingService.HideLoader();
                    StateHasChanged(); // Update the UI
                }
            }
            else
            {
                logger.LogWarning("Invalid Kitchen selection.");
                referralFormDto.Kitchen = null!;
                filteredRouteList.Clear();
                StateHasChanged();
            }
        }
        protected void OnChangedRoute(ChangeEventArgs e)
        {
            try
            {
                if (e.Value != null)
                {
                    referralFormDto.AltRoute = e.Value.ToString()!;
                }
                else
                {
                    logger.LogWarning("Invalid route selection");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while OnChangedRoute");
            }
            
        }
        #endregion

        protected void ToggleDay(string day)
        {
            if (SelectedDays.Contains(day))
                SelectedDays.Remove(day);
            else
                SelectedDays.Add(day);

            // Update original model property
            referralFormDto.DaysRequired = string.Join(", ", SelectedDays);
            StateHasChanged();
        }

        protected async Task Save()
        {

            try
            {
                LoadingService.ShowLoader();
                referralFormDto.Status = "Pending Approval";
                ReferralFormDto requestData = referralFormDto;
                var response = await referralApi.CreateOrUpdateReferral(requestData);
                if (response.Success)
                {
                    if (response.Payload < 1 && response.Payload != 0)
                    {
                        string message = response.Payload == -1 ? response.SuccessMessage! : ToastMessagesList.ReferralEmailExist.GetDescription();
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, message));
                        });
                        return;
                    }

                    string successMessage;
                    if (SaveEditButton == Operation.Create)
                    {
                        successMessage = ToastMessagesList.ReferralCreated.GetDescription();
                    }
                    else
                    {
                        successMessage = ToastMessagesList.ReferralUpdated.GetDescription();
                    }

                    await InvokeAsync(() =>
                    {
                        if (applicationId == 0)
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                            GoBack();
                        }
                    });

                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving details.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();

            }
        }

        protected async Task SaveAsDraft()
        {

            try
            {

                if (!IsAnyFieldFilled(referralFormDto))
                {
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Danger, "Please fill in at least one field."));
                    });
                    return;
                }

                LoadingService.ShowLoader();
                referralFormDto.Status = "Draft";
                ReferralFormDto requestData = referralFormDto;
                var response = await referralApi.CreateOrUpdateReferral(requestData);
                if (response.Success)
                {
                    if (response.Payload < 1 && response.Payload != 0)
                    {
                        string message = response.Payload == -1 ? response.SuccessMessage! : ToastMessagesList.ReferralEmailExist.GetDescription();
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, message));
                        });
                        return;
                    }

                    string successMessage = "";
                    if (SaveEditButton == Operation.Create)
                    {
                        successMessage = ToastMessagesList.ReferralDraft.GetDescription();
                    }


                    await InvokeAsync(() =>
                    {
                        if (applicationId == 0)
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                            GoBack();
                        }
                    });

                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving details.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();

            }
        }

        protected async Task GeneratePdf()
        {
            try
            {

                if (!IsAnyFieldFilled(referralFormDto))
                {
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Danger, "Please fill in at least one field."));
                    });
                    return;
                }
                LoadingService.ShowLoader();
                referralFormDto.Status = "PDF";
                ReferralFormDto requestData = referralFormDto;
                var response = await referralApi.GeneratePdf(requestData);
                string fileName = $"Referral_Form_{DateTime.Now:yyyy-MM-dd}.pdf";
                await TriggerJS.InvokeVoidAsync("FileUtil.downloadByteArray", response.Payload, fileName);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while Generate Pdf.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();

            }
        }
        bool IsAnyFieldFilled(object dto)
        {
            if (dto == null) return false;

            var properties = dto.GetType().GetProperties();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(dto);

                if (value == null)
                    continue;

                // For string
                if (prop.PropertyType == typeof(string) && !string.IsNullOrWhiteSpace((string)value))
                    return true;

                // For value types (int, DateTime, bool, etc.)
                if (prop.PropertyType.IsValueType && !Equals(value, Activator.CreateInstance(prop.PropertyType)))
                    return true;

                // For reference types other than string
                //if (!prop.PropertyType.IsValueType)
                //    return true;
            }

            return false;
        }

        protected void GoBack()
        {
            // Navigates to the previous page
            Navigation.NavigateTo(PageRouteTo.ReferralForm.GetDescription());
        }


    }
}
