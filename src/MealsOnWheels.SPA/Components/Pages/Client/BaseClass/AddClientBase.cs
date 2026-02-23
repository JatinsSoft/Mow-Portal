using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Client;
using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.ApiIntegration.PageSetting.Referrer;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.Shared.DTO.MasterData.Client;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using System.Globalization;
using System.Text.Json;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.Common.MultiSelectData;
using MealsOnWheels.SPA.Components.Models.Client.Exception;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Text.RegularExpressions;


namespace MealsOnWheels.SPA.Components.Pages.Client.BaseClass
{
    public class AddClientBase : CommonComponentBase
    {
        [Inject] protected ILogger<AddClientBase> logger { get; set; } = null!;
        [Parameter] public int? ViewOnly { get; set; }
        [Parameter] public int? FromDashboard { get; set; }
        [Inject] protected IEntityTransferService transferService { get; set; } = default!;
        private ClientDetailResponeDto? selectedClientRecord;

        protected CityDto cityData = new();
        protected DhbDto dhbData = new();
        protected KitchenData kitchenData = new();
        protected KitchenRouteDto kitchenRouteData = new();
        [Inject] protected IClientApi clientApi { get; set; } = null!;
        [SupplyParameterFromForm]
        protected ClientDetailRequestDto clientData { get; set; } = new ClientDetailRequestDto() { };
        protected List<ClientDetailResponeDto> clientDataList { get; set; } = [];
        protected List<ClientDetailRequestDto> filteredClientSequenceDataList { get; set; } = [];
        protected ReferrerResponseDto referalData { get; set; } = new ReferrerResponseDto() { };
        [Inject] protected ICityApi cityApi { get; set; } = null!;
        [Inject] protected IEthnicityApi ethnicityApi { get; set; } = null!;
        [Inject] protected IReferrerApi referalApi { get; set; } = null!;
        [Inject] protected IRoutesApi routeApi { get; set; } = null!;
        [Inject] protected IDhbApi dhbApi { get; set; } = null!;
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        protected DateTime maxReferralDate = DateTime.Today;
        [Inject] protected StateContainer<int> applicationStateContainer { get; set; } = null!;
        protected List<ReferrerResponseDto> referralIDList { get; set; } = [];
        protected List<EmergencyRelationshipDto> emergencyContactRelationshipList { get; set; } = [];
        protected List<RoutesData> routeList { get; set; } = [];
        protected CustomDialog? exceptionOverlapDialog;
        protected string? overlapMessage = "";
        protected string? confirmTitle = "";
        [Inject] private IJSRuntime JSRuntime { get; set; } = null!;
        protected RoutesResponseDto routeData = new RoutesResponseDto();
        protected List<EthnicityResponseDto> ethnicityList { get; set; } = [];
        protected List<RoutesData> filteredRouteList { get; set; } = [];
        protected List<CityResponseDto> cityList { get; set; } = [];
        protected List<KitchenData> itemKitchen = new();
        protected List<DhbResponse> dhbList { get; set; } = [];
        protected long applicationId;
        protected bool clientViewOnly = false;
        protected bool isFromDashboard = false;
        protected string clientStatusValue { get; set; } = "Inactive";
        protected CustomDialog? confirmDialogRef;
        protected bool showSequencePopup = false;
        protected bool showErrorPopup = false;
        protected string? accNumber { get; set; }
        protected DateTime? approvalDate { get; set; }
        protected bool isAccIdentified = false;
        protected ValidationMessageStore? ClientValidationMessages { get; set; }
        protected ValidationMessageStore? AdditionalInfoValidationMessages { get; set; }
        protected List<ClientSequenceResponseDto> clientSequenceDataList { get; set; } = [];
        [Inject] protected IClientApi clientInfoApi { get; set; } = null!;
        [Inject] protected IExitReasonsApi exitReasonsApi { get; set; } = null!;
        protected List<MealTypeResponseDto> mealTypesList = [];
        protected List<ExitReasonsData> exitReasonsDataList = [];
        protected List<SpecialInstructionResponseDto> specialInstructionResponseDtos = new();
        protected List<MealInfoDto> mealInfoCardsPdfList = new();
        protected long clientId = 1000;
        protected DateOnly formDateMealHistory = DateOnly.FromDateTime(DateTime.Now);
        protected DateOnly tillDateMealHistory = DateOnly.FromDateTime(DateTime.Now);
        protected DateOnly addNewCallLogsSelectedDate = DateOnly.FromDateTime(DateTime.Now);
        protected DateOnly callLogsFromSelectedDate = DateOnly.FromDateTime(DateTime.Now);
        protected DateOnly callLogsToSelectedDate = DateOnly.FromDateTime(DateTime.Now);
        protected DateOnly exceptionFromSelectedDate = DateOnly.FromDateTime(DateTime.Now);
        protected DateOnly? exceptionToSelectedDate = null;
        protected DateOnly? mealDetailsStartDate = DateOnly.FromDateTime(DateTime.Now);
        protected DateOnly mealEndDate = DateOnly.FromDateTime(DateTime.Now);
        protected string mealHistoryDateSelectorPopupShowHide = "d-none";
        protected string callLogsAddPopupShowHide = "d-none";
        protected string additionalInfoAddPopupShowHide = "d-none";
        protected string exceptionAddPopupShowHide = "d-none";
        protected string dropdownBgCss = "";
        protected CallLogRequestDto addCallLogRequestDto = new();
        protected ExceptionResquestDto exceptionResquestDto = new();
        protected SmartqFeedbackDto smartqFeedbackDto = new();
        protected PaginationInformation pagination { get; set; } = new PaginationInformation();
        protected PaginationRequest paginationRequest { get; set; } = new PaginationRequest();
        protected SearchPaginationRequest searchPaginationRequest { get; set; } = new SearchPaginationRequest();
        protected int totalCallLogsRecords = 0;
        protected int totalExceptionRecords = 0;
        protected int totalExceptionDateWiseRecords = 0;
        protected int totalRecordCount = 0;
        protected EditContext? clientEditContext;
        protected int pageCount = 1;
        protected int totalRecords = 0;
        protected bool CanViewSequenceNumber =>
        clientData.MowDhbId > 0 && clientData.MowKitchenId > 0 && clientData.MowRoutesId > 0;
        protected List<CallLogResponseDto> callLogsList { get; set; } = [];
        protected List<ExceptionResponseDto> exceptionList { get; set; } = [];
        protected List<MealHistoryResponseDto> mealHistoryList { get; set; } = [];
        protected int PageCount = 1;
        protected bool isDataLoading = false;
        protected bool feedbackDelete = false;
        protected CustomDialog? ConfirmDialogCallLogRef;
        protected long deleteCallLogId;
        protected string deleteFeedBackId;
        protected bool viewCallLogOnly = false;
        protected bool viewExceptionOnly = false;
        protected bool clientExited = false;
        protected string mealDetailsActiveOrExitStatus = StatusType.ActiveStatus.GetDescription();
        protected long exitReasonSelectedId;
        protected bool showMealHistoryWithFeedBack = false;
        protected bool mealStartDateAvailable = false;
        protected bool isEditException = false;
        protected List<DynamicButtonModel> feedBackButtonList = new()
        {
            new DynamicButtonModel { LabelValue = "1", LabelText = MealFeedBack.FoodRelated.GetDescription() },
            new DynamicButtonModel { LabelValue = "2", LabelText = MealFeedBack.FoodDeliveryRelated.GetDescription() },
            new DynamicButtonModel { LabelValue = "3", LabelText = MealFeedBack.AccountRelated.GetDescription() },
            new DynamicButtonModel { LabelValue = "4", LabelText = MealFeedBack.ClientServiceRelated.GetDescription() },
            new DynamicButtonModel { LabelValue = "0", LabelText = MealFeedBack.Custom.GetDescription() },
        };
        protected List<Item> mnSpecialInstructionsList = [];
        protected List<Item> mnSelectedSpInsItems = new();
        protected List<Item> dsSpecialInstructionsList = [];
        protected List<Item> dsSelectedSpInsItems = new();
        protected List<Item> fmnSpecialInstructionsList = [];
        protected List<Item> fmnSelectedSpInsItems = new();
        protected List<Item> fdsSpecialInstructionsList = [];
        protected List<Item> fdsSelectedSpInsItems = new();
        protected List<Item> specialInstructionsList = [];
        protected List<Item> selectedMainMeal = new();
        protected DateTime today = DateTime.Today;
        protected ExceptionDetails exceptionInstance = new()
        {
            ExceptionItemDto = new ExceptionItemDto
            {
                ExceptionItem = new ExceptionItemRequestDto(),
                Exception = new ExceptionResponseDto() // if used
            }
        };
        protected List<MealDetails> mealDetailsList = new()
        {
            new MealDetails
            {
                Title = MealCategoryNames.MainMeal.GetDescription(),
                SubscriptionItemDto = new MealSubscriptionItemDto
                {
                  MealCategory = "MN"
                },
                IsAllDayValueSame = false,
                CardId =0,
                SpecialInsListData = [],
                SelectedSpecialInsListData = []

            },
            new MealDetails
            {
                Title = MealCategoryNames.Desert.GetDescription(),
                SubscriptionItemDto = new MealSubscriptionItemDto
                {
                    MealCategory = "DS"

                },
                IsAllDayValueSame = false,
                CardId =1,
                SpecialInsListData = [],
                SelectedSpecialInsListData = []
            },
            new MealDetails
                {
                    Title = MealCategoryNames.FrozenMeal.GetDescription(),
                    SubscriptionItemDto = new MealSubscriptionItemDto
                    {
                        MealCategory = "FMN"
                    },
                    IsAllDayValueSame = false,
                    CardId =2,
                    SpecialInsListData = [],
                    SelectedSpecialInsListData = []
                },
            new MealDetails
                {
                    Title = MealCategoryNames.FrozenDessert.GetDescription(),
                    SubscriptionItemDto = new MealSubscriptionItemDto
                    {
                        MealCategory = "FDS"
                    },
                    IsAllDayValueSame = false,
                    CardId =3,
                    SpecialInsListData = [],
                    SelectedSpecialInsListData = []
                },
        };

        protected List<ExceptionDetails> exceptionsDetailsList = new()
        {
            new ExceptionDetails
            {
                Title = MealCategoryNames.MainMeal.GetDescription(),
                ExceptionItemDto = new ExceptionItemDto
                {
                    ExceptionItem = new ExceptionItemRequestDto
                    {
                         MealCategory = "MN",
                    },
                    Exception = new ExceptionResponseDto()
                },
                CardId =0,
                SpecialInsListData = [],
                SelectedSpecialInsListData = []
            },
            new ExceptionDetails
            {
                Title = MealCategoryNames.Desert.GetDescription(),
                ExceptionItemDto = new ExceptionItemDto
                {
                    ExceptionItem = new ExceptionItemRequestDto
                    {
                        MealCategory = "DS",
                    },
                    Exception = new ExceptionResponseDto()
                },
                CardId =1,
                SpecialInsListData = [],
                SelectedSpecialInsListData = []
            },
            new ExceptionDetails
            {
                Title = MealCategoryNames.FrozenMeal.GetDescription(),
                ExceptionItemDto = new ExceptionItemDto
                {
                    ExceptionItem = new ExceptionItemRequestDto
                    {
                        MealCategory = "FMN",
                    },
                    Exception = new ExceptionResponseDto()
                },
                CardId =2,
                SpecialInsListData = [],
                SelectedSpecialInsListData = []
            },
            new ExceptionDetails
            {
                Title = MealCategoryNames.FrozenDessert.GetDescription(),
                ExceptionItemDto = new ExceptionItemDto
                {
                    ExceptionItem = new ExceptionItemRequestDto
                    {
                        MealCategory = "FDS"
                    },
                    Exception = new ExceptionResponseDto()
                },
                CardId =3,
                SpecialInsListData = [],
                SelectedSpecialInsListData = []
            },
        };
        protected CustomDialog? confirmDialogExceptionRef;
        protected CustomDialog? confirmDialogMealInfoDialog;
        protected CustomDialog? confirmDialogExceptionInfoDialog;
        protected CustomDialog? confirmDialogAddCallLog;
        protected CustomDialog? confirmDialogCancelAdditional;
        protected CustomDialog? confirmDialogCancelCallLogs;
        protected string? meakInfoAlertMessage = "";
        protected string? exceptionInfoAlertMessage = "";
        protected long deleteExceptionId;
        protected string activeTab = ClientTabs.BasicDetails.GetDescription();
        protected string callLogTab = ClientTabs.ShowAllCallLog.GetDescription();
        private SpecialInstructionsByMealCategoryDto specialInstructionsByMealCategoryWise = new SpecialInstructionsByMealCategoryDto();
        protected DateTime? minSelectableDate;
        protected Guid _dateInputKey = Guid.NewGuid();
        protected string exceptionTab = ClientTabs.ShowAllException.GetDescription();
        private bool _isProcessingSelection = false;
        protected ExceptionDeleteDto? deleteDto = null;

        protected void SetMinSelectableDate()
        {
            var currentTime = DateTime.Now.TimeOfDay;
            var exception = exceptionsDetailsList?.FirstOrDefault()?.ExceptionItemDto?.Exception;

            if (currentTime > kitchenRouteData.DCuttOf.TimeOfDay)
            {
                minSelectableDate = DateTime.Today.AddDays(1);
            }
            else
            {
                minSelectableDate = DateTime.Today;
            }
            if (exception != null)
            {
                StateHasChanged();
            }
        }

        protected void OnSelectedMultiCheckDropdown(List<Item> updatedList, int cardId)
        {
            if (_isProcessingSelection) return;

            _isProcessingSelection = true;
            var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == cardId);
            if (mealDetail != null && mealDetail!.CardId == cardId)
            {
                var changedItem = updatedList.FirstOrDefault(item => mealDetail!.SelectedSpecialInsListData.All(prev => prev.Id != item.Id
                                  && prev.IsSelected != item.IsSelected));
                foreach (var item in mealDetail!.SpecialInsListData)
                {
                    if (item.Name == changedItem?.Name && item.Id == changedItem.Id)
                    {
                        item.IsSelected = changedItem.IsSelected;
                    }
                }
                mealDetail.SelectedSpecialInsListData = mealDetail.SpecialInsListData.Where(x => x.IsSelected).ToList();
                List<string> specialInstructionIds = mealDetail.SelectedSpecialInsListData
                                                    .Select(e => e.Id.ToString())
                                                    .ToList();
                mealDetail!.SubscriptionItemDto!.SpecialInstructionIds = string.Join(",", specialInstructionIds);
                StateHasChanged();
            }
            _isProcessingSelection = false;

        }

        protected void OnSelectedMultiCheckExceptionDropdown(List<Item> updatedList, int cardId)
        {
            var mealDetailException = exceptionsDetailsList.FirstOrDefault(md => md.CardId == cardId);
            var changedItem = updatedList.FirstOrDefault(item => mealDetailException!.SelectedSpecialInsListData.All(prev => prev.Id != item.Id));
            foreach (var item in mealDetailException!.SpecialInsListData)
            {
                if (item.Name == changedItem?.Name)
                {
                    item.IsSelected = changedItem.IsSelected;
                }
            }
            mealDetailException.SelectedSpecialInsListData = mealDetailException.SpecialInsListData.Where(x => x.IsSelected).ToList();
            List<string> specialInstructionIds = mealDetailException.SelectedSpecialInsListData
                                                .Select(e => e.Id.ToString())
                                                .ToList();
            mealDetailException!.ExceptionItemDto!.ExceptionItem!.SpecialInstructionIds = string.Join(",", specialInstructionIds);
            StateHasChanged();
        }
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
                await InitializeClientStateAsync();
                await LoadInitialDataAsync();
                await ConfigureClientViewModeAsync();

                if (applicationId == 0)
                {
                    await SetupNewApplicationAsync();
                }
                else
                {
                    await SetupExistingApplicationAsync();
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
        private async Task InitializeClientStateAsync()
        {
            selectedClientRecord = await transferService.GetAsync<ClientDetailResponeDto>();
            clientEditContext = new EditContext(clientData);
            mealHistoryDateSelectorPopupShowHide = "d-none";
            callLogsAddPopupShowHide = "d-none";
            clientData.SystemOwner = UserIdFromSession;
            await LoadClientData();
        }

        private async Task LoadInitialDataAsync()
        {
            long selectedDhbId = clientData.MowDhbId ?? 0;
            await Task.WhenAll(
                GetExitReaonsListData(),
                LoadCityData(),
                LoadDhbData(),
                LoadKitchenData(selectedDhbId),
                LoadRouteData(),
                LoadReferalData(),
                LoadEthnicityData(),
                LoadSpecialInstructionsList(),
                LoadEditClientSequenceData(),
                LoadEmergencyRelationshipData()
            );
            SaveEditButton = Operation.Edit;

            if (selectedClientRecord != null)
            {
                applicationId = selectedClientRecord.Id!.Value;
            }
        }

        private async Task ConfigureClientViewModeAsync()
        {
            if (ViewOnly.HasValue)
            {
                clientViewOnly = ViewOnly.Value == 1;
            }

            if (FromDashboard.HasValue)
            {
                isFromDashboard = FromDashboard.Value == 1;
            }
        }

        private async Task SetupNewApplicationAsync()
        {
            SaveEditButton = Operation.Create;
            mealDetailsStartDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        }

        private async Task SetupExistingApplicationAsync()
        {
            SaveEditButton = clientViewOnly ? Operation.View : Operation.Edit;
            await GetApplicationClientDetail(applicationId);

            if (clientData.MowDhbId > 0)
            {
                await LoadKitchenData(clientData.MowDhbId.Value);
            }

            if (clientData.MowKitchenId > 0)
            {
                await FilterRoutesByKitchen(clientData.MowKitchenId.Value);
            }

            if (clientData.MowRoutesId > 0)
            {
                await OnChangedRoute(new ChangeEventArgs { Value = clientData.MowRoutesId.Value.ToString() });
            }

            if (clientViewOnly)
            {
                dropdownBgCss = "my-light-grey-bg";
            }

            clientId = clientData.UserId ?? 0;

        }





        private async Task LoadEditClientSequenceData()
        {


            try
            {
                mealHistoryDateSelectorPopupShowHide = "d-none";
                callLogsAddPopupShowHide = "d-none";
                long selectedDhbId = clientData.MowDhbId ?? 0;


                SaveEditButton = Operation.Edit;
                SetClientContextFlags();

                if (applicationId == 0)
                {
                    SetForNewApplication();
                }
                else
                {
                    await SetForExistingApplication();
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component  {Component} {Exception} |UserEmail:{Email}", "Application", MethodHelper.FormatException(exception), "userEmail");
            }
            finally
            {
                StateHasChanged();
            }
        }

        private async Task LoadAllMasterData(long selectedDhbId)
        {
            await Task.WhenAll(
                GetExitReaonsListData(),
                LoadCityData(),
                LoadDhbData(),
                LoadKitchenData(selectedDhbId),
                LoadRouteData(),
                LoadReferalData(),
                LoadEthnicityData()
            );
        }

        private void SetClientContextFlags()
        {
            if (selectedClientRecord != null)
                applicationId = selectedClientRecord.Id!.Value;

            if (ViewOnly != null)
                clientViewOnly = ViewOnly.Value == 1;

            if (FromDashboard != null)
                isFromDashboard = FromDashboard.Value == 1;

            clientData.SystemOwner = UserIdFromSession;
        }

        private void SetForNewApplication()
        {
            SaveEditButton = Operation.Create;
            mealDetailsStartDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        }

        private async Task SetForExistingApplication()
        {
            SaveEditButton = clientViewOnly ? Operation.View : Operation.Edit;
            await GetApplicationClientDetail(applicationId);

            if (clientData.MowDhbId.HasValue && clientData.MowDhbId.Value > 0)
                await LoadKitchenData(clientData.MowDhbId.Value);

            if (clientData.MowKitchenId.HasValue && clientData.MowKitchenId.Value > 0)
                await FilterRoutesByKitchen(clientData.MowKitchenId.Value);

            if (clientData.MowRoutesId.HasValue && clientData.MowRoutesId.Value > 0)
                await OnChangedRoute(new ChangeEventArgs { Value = clientData.MowRoutesId.Value.ToString() });

            if (clientViewOnly)
                dropdownBgCss = "my-light-grey-bg";

            clientId = clientData!.UserId ?? 0;
            if (clientId > 0)
                await GetMealDetailsByClientId();
        }




        private async Task LoadCityData()
        {
            try
            {
                var result = await cityApi.GetCityList();
                if (result.Success)
                {
                    cityList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }

        }

        private async Task LoadRouteData()
        {
            try
            {
                var result = await routeApi.GetRouteData();
                if (result.Success)
                {
                    // Ensure the correct type conversion from KitchenNameData to RoutesData  
                    routeList = result.Payload!.Select(kitchenNameData => new RoutesData
                    {
                        RouteName = kitchenNameData.KitchenName
                        // Map other properties if applicable  
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
        }
        protected async Task<ServiceOperationPaginatedResult<List<ClientDetailResponeDto>, PaginationInformation>> FetchClientListData(SearchPaginationRequest clientListRequest)
        {
            return await clientApi.searchclients(clientListRequest ?? new SearchPaginationRequest());
        }

        protected string _currentSortColumn { get; set; } = "Id";
        protected bool isAscending = true;

        protected bool isActive = false;
        protected void Sorting(string columnName, bool isAscending)
        {
            // Update the current sort column and order
            _currentSortColumn = columnName;
            this.isAscending = isAscending;

            // Perform in-memory sorting on the filteredClientSequenceDataList
            if (isAscending)
            {
                filteredClientSequenceDataList = filteredClientSequenceDataList
                    .OrderBy(x => x.GetType().GetProperty(columnName)?.GetValue(x, null))
                    .ToList();
            }
            else
            {
                filteredClientSequenceDataList = filteredClientSequenceDataList
                    .OrderByDescending(x => x.GetType().GetProperty(columnName)?.GetValue(x, null))
                    .ToList();
            }

            StateHasChanged();
        }
        private async Task LoadClientData()
        {
            try
            {
                searchPaginationRequest = new()
                {
                    PaginationRequestDto = new PaginationRequest(),
                    IsActive = isActive
                };
                await GetClientData(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while OnAfterRenderAsync");

            }
            finally
            {
                StateHasChanged();
            }
        }

        private async Task GetClientData(SearchPaginationRequest paginationRequest)
        {
            try
            {
                isDataLoading = true;
                StateHasChanged();
                var result = await FetchClientListData(paginationRequest);
                totalRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            clientDataList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            clientDataList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while GetDhbData");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }

        }

        private async Task LoadEthnicityData()
        {
            try
            {
                var result = await ethnicityApi.GetEthnicityList();
                if (result.Success)
                {
                    ethnicityList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }

        }
        private async Task GetApplicationClientDetail(long id)
        {
            try
            {
                LoadingService.ShowLoader();
                var data = await clientApi.ClientDetailsById(new Models.Common.RequestIdModel() { Id = id });
                if (data.Success)
                {
                    var payload = data.Payload!;
                    if (payload != null)
                    {
                        ClientDetailRequestDto obj = new ClientDetailRequestDto()
                        {
                            Id = id,
                            UserId = payload.UserId,

                            Accident = payload.Accident,
                            SystemOwner = payload.SystemOwner,
                            Title = payload.Title,
                            MowDhbId = payload.MowDhbId,
                            MowCityId = payload.MowCityId,
                            MowRoutesId = payload.MowRoutesId,
                            MowKitchenId = payload.MowKitchenId,
                            Address1 = payload.Address1,
                            EmailId = payload.EmailId,
                            DeliveryInstruction = payload.DeliveryInstruction,
                            OracleId = payload.OracleId,
                            FirstName = payload.FirstName,
                            Address2 = payload.Address2,
                            Zipcode = payload.Zipcode,
                            PhoneNumber = payload.PhoneNumber,
                            SequenceNoText = payload.SequenceNo.ToString(),
                            LastName = payload.LastName,
                            Suburb = payload.Suburb,
                            EmergencyNumber = payload.EmergencyNumber,
                            EmergencyName = payload.EmergencyName,
                            EmergencyContactRelationship = payload.EmergencyContactRelationship,
                            AccountContact = payload.AccountContact,
                            AccountEmail = payload.AccountEmail,
                            HearingDetails = payload.HearingDetails,
                            NhiNo = payload.NhiNo,
                            SightDetails = payload.SightDetails,
                            IdOld = payload.IdOld,
                            ReferralDate = payload.ReferralDate,
                            Dob = payload.Dob,
                            MowEthnicityId = payload.MowEthnicityId,
                            AccountAddress = payload.AccountAddress,
                            Gender = payload.Gender,
                            MobilityDetails = payload.MobilityDetails,
                            MowRefferalId = payload.MowRefferalId,
                            ACCDate = payload.ACCDate,
                            ACCToDate = payload.ACCToDate,
                            ACCQuotenumber = payload.ACCQuotenumber,
                            SapId = payload.SapId

                        };
                        clientData = obj;
                        isAccIdentified = clientData.Accident ?? false;


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching application details: {ex.Message}");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }



        private async Task LoadReferalData()
        {
            try
            {
                var result = await referalApi.GetReferrerList();
                if (result.Success)
                {
                    referralIDList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }

        }

        protected async Task LoadEmergencyRelationshipData()
        {
            try
            {
                var result = await clientApi.GetEmergencyRelationship();
                if (result.Success)
                {
                    emergencyContactRelationshipList = result.Payload!.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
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
        protected async Task OnChangedDhb(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedDhbId))
            {
                clientData.MowDhbId = selectedDhbId;
                clientData.MowKitchenId = null; // Reset kitchen
                clientData.MowRoutesId = null;  // Reset route
                itemKitchen.Clear();
                filteredRouteList.Clear();

                await LoadKitchenData(selectedDhbId);
            }
            else
            {
                clientData.MowDhbId = null;
                clientData.MowKitchenId = null;
                clientData.MowRoutesId = null;
                itemKitchen.Clear();
                filteredRouteList.Clear();
            }
        }

        private async Task LoadKitchenData(long selectedDhbId)
        {
            try
            {
                // Clear the existing kitchen list
                itemKitchen.Clear();

                // Fetch kitchens by DHB ID
                var response = await clientApi.GetKitchenByDhbId(new RequestIdModel { Id = selectedDhbId });

                if (response.Success && response.Payload != null)
                {
                    // Populate the itemKitchen list with the fetched data
                    itemKitchen = response.Payload.Select(kitchen => new KitchenData
                    {
                        Id = kitchen.Id,
                        KitName = kitchen.KitName,
                        CutoffTime = kitchen.CutoffTime
                    }).ToList();

                    // Log the loaded kitchens for debugging
                    logger.LogInformation("Loaded Kitchens for DHB ID {DhbId}: {Kitchens}", selectedDhbId, string.Join(", ", itemKitchen.Select(k => k.KitName)));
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
                // Update the UI
                StateHasChanged();
            }
        }



        protected async Task OnChangedKitchen(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedKitchenId))
            {
                clientData.MowKitchenId = selectedKitchenId;
                logger.LogInformation("Selected Kitchen ID: {KitchenId}", selectedKitchenId);

                try
                {
                    // Fetch routes by Kitchen ID
                    var response = await clientApi.GetRoutesByKitchenId(new RequestIdModel { Id = selectedKitchenId });

                    if (response.Success && response.Payload != null)
                    {
                        filteredRouteList = response.Payload.Select(route => new RoutesData
                        {
                            Id = route.Id,
                            RouteName = route.RouteName
                        }).ToList();
                        logger.LogInformation("Routes loaded for Kitchen ID {KitchenId}: {Routes}", selectedKitchenId, string.Join(", ", routeList.Select(r => r.RouteName)));
                    }
                    else
                    {
                        logger.LogWarning("No routes found for Kitchen ID: {KitchenId}", selectedKitchenId);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error fetching routes for Kitchen ID: {KitchenId}", selectedKitchenId);
                }
                finally
                {
                    StateHasChanged(); // Update the UI
                }
            }
            else
            {
                logger.LogWarning("Invalid Kitchen selection.");
                clientData.MowKitchenId = null;
                clientData.MowRoutesId = null;
                routeList.Clear();
                StateHasChanged();
            }
        }


        protected void OnChangedCity(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = cityList.Find(x => x.Id == selectedId);
                if (owner != null)
                {
                    clientData.MowCityId = selectedId;
                }
            }
        }


        private async Task FilterRoutesByKitchen(long kitchenId)
        {
            try
            {
                clientData.MowKitchenId = kitchenId;
                var requestDto = new RequestIdModel { Id = kitchenId };
                var response = await clientApi.GetRoutesByKitchenId(requestDto);
                if (response.Success && response.Payload != null)
                {
                    filteredRouteList = response.Payload;
                    if (clientData.MowRoutesId.HasValue && !filteredRouteList.Any(r => r.Id == clientData.MowRoutesId.Value))
                    {
                        logger.LogWarning("MowRoutesId {RouteId} not found in filteredRouteList for kitchen {KitchenId}", clientData.MowRoutesId.Value, kitchenId);
                        clientData.MowRoutesId = null;
                    }
                    // Reset sequence data until a route is selected
                    filteredClientSequenceDataList = new List<ClientDetailRequestDto>();
                }
                else
                {
                    logger.LogError("Failed to load routes for kitchen ID {KitchenId}. Error: {ErrorMessage}", kitchenId, response.Error);
                    filteredRouteList = new List<RoutesData>();
                    filteredClientSequenceDataList = new List<ClientDetailRequestDto>();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error filtering routes for kitchen ID {KitchenId}", kitchenId);
                filteredRouteList = new List<RoutesData>();
                filteredClientSequenceDataList = new List<ClientDetailRequestDto>();
            }
            finally
            {
                StateHasChanged();
            }
        }



        protected long selectedRouteId;

        protected async Task OnChangedRoute(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long routeId))
            {
                selectedRouteId = routeId;
                clientData.MowRoutesId = routeId;
                try
                {
                    var requestDto = new RequestIdModel { Id = routeId };
                    var response = await clientApi.GetClientsByKitchenAndRoute(requestDto);
                    if (response != null)
                    {

                        filteredClientSequenceDataList = response.Select(client => new ClientDetailRequestDto
                        {
                            Id = client.Id,
                            UserId = client.UserId,
                            FirstName = client.FirstName,
                            Address1 = client.Address1,
                            Suburb = client.Suburb,
                            SequenceNo = client.SequenceNo,
                            MowRoutesId = client.RoutesId,
                            MowKitchenId = client.KitchenId,
                            SystemChangedBy = client.SystemChangedBy,
                            SystemOwner = client.SystemOwner
                        }).ToList();
                        logger.LogInformation("Route selected: {RouteId}. Filtered client sequence data count: {Count}", routeId, filteredClientSequenceDataList.Count);
                    }
                    else
                    {
                        logger.LogWarning("No data found for route: {RouteId}", routeId);
                        filteredClientSequenceDataList = new List<ClientDetailRequestDto>();
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error fetching clients for route ID {RouteId}", routeId);
                    filteredClientSequenceDataList = new List<ClientDetailRequestDto>();
                }
            }
            else
            {
                logger.LogWarning("Invalid route selection");
                clientData.MowRoutesId = null;
                filteredClientSequenceDataList = new List<ClientDetailRequestDto>();
            }
            StateHasChanged();
        }


        protected void OnChangedReferralId(ChangeEventArgs e)
        {
            if (e.Value == null || string.IsNullOrEmpty(e.Value.ToString()))
            {
                clientData.MowRefferalId = null;
            }
            else if (long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = referralIDList.Find(x => x.Id == selectedId);
                if (owner != null)
                {
                    clientData.MowRefferalId = selectedId;
                }
                else
                {
                    clientData.MowRefferalId = null;
                }
            }
            else
            {
                clientData.MowRefferalId = null;
            }
        }

        protected void OnChangedEmergencyRelationship(ChangeEventArgs e)
        {
            if (e.Value == null || string.IsNullOrEmpty(e.Value.ToString()))
            {
                clientData.EmergencyContactRelationship = null;
            }
            else if (long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = emergencyContactRelationshipList.Find(x => x.Id == selectedId);
                if (owner != null)
                {
                    clientData.EmergencyContactRelationship = owner.RelationshipName;
                }
                else
                {
                    clientData.EmergencyContactRelationship = null;
                }
            }
            else
            {
                clientData.EmergencyContactRelationship = null;
            }
        }



        protected void OnChangedEthnicity(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = ethnicityList.Find(x => x.Id == selectedId);
                if (owner != null)
                {
                    clientData.MowEthnicityId = selectedId;
                }
            }
        }

        protected async Task Save()
        {
            try
            {
                if (activeTab == ClientTabs.BasicDetails.GetDescription())
                {
                    activeTab = ClientTabs.AdditionalInfo.GetDescription();
                    Console.WriteLine("Navigated to Additional Info tab.");
                }
                else if (activeTab == ClientTabs.AdditionalInfo.GetDescription())
                {
                    await SaveClientAndAdditionalInfo();

                    Console.WriteLine("Navigated to Meal Details tab.");
                }
                else if (activeTab == ClientTabs.MealDetails.GetDescription())
                {
                    await ValidateMealFields();
                }
                StateHasChanged();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while saving data.");
            }
        }

        protected async Task SaveClientAndAdditionalInfo()
        {
            try
            {
                Console.WriteLine("Saving client and additional info...");
                var clientResponse = await clientApi.CreateOrUpdateClient(clientData);

                if (!clientResponse.Success || clientResponse.Payload <= 0)
                {
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, CommonEnums.FileUpload.OracleIdExit.GetDescription()));
                    });
                    logger.LogError("Failed to save client details. Error: {ErrorMessage}", clientResponse.Error);
                    return;
                }
                string successMessage;
                if (!string.IsNullOrWhiteSpace(clientResponse.SuccessMessage))
                {
                    successMessage = clientResponse.SuccessMessage;
                }
                else
                {
                    successMessage = SaveEditButton == Operation.Create
                        ? ToastMessagesList.ClientCreated.GetDescription()
                        : ToastMessagesList.ClinetInfoUpdated.GetDescription();
                }

                TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));

                if (clientResponse.Payload > 0)
                {
                    clientData.UserId = clientResponse.Payload;
                    clientId = clientResponse.Payload;
                    activeTab = ClientTabs.MealDetails.GetDescription();
                }
                Console.WriteLine("Navigated to Additional Info tab.");
                StateHasChanged();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while saving client and additional info.");
            }
        }




        protected void GoPreviousTab()
        {
            activeTab = ClientTabs.BasicDetails.GetDescription();
            StateHasChanged();
        }
        protected void GoBack()
        {
            if (!isFromDashboard)
            {
                Navigation.NavigateTo(PageRouteTo.Client.GetDescription(), forceLoad: true);
            }
            else
            {
                Navigation.NavigateTo(PageRouteTo.Dashboard.GetDescription(), forceLoad: true);
            }
        }



        protected void BackConfirmation()
        {
            confirmDialogRef.Show();
        }

        protected void OnBackConfirmed(bool confirmed)
        {
            if (confirmed)
            {
                GoBack();
            }
        }
        protected void OnViewSequenceNumberClick()
        {
            if (clientData.MowRoutesId > 0 && clientData.MowKitchenId > 0)
            {
                if (filteredClientSequenceDataList.Any())
                {
                    showSequencePopup = true;
                    showErrorPopup = false;
                    logger.LogInformation("Opening sequence popup with {Count} clients", filteredClientSequenceDataList.Count);
                }
                else
                {
                    logger.LogWarning("No client sequence data available for kitchen {KitchenId} and route {RouteId}", clientData.MowKitchenId, clientData.MowRoutesId);
                    showErrorPopup = true;
                    showSequencePopup = false;
                }
            }
            else
            {
                logger.LogWarning("Cannot show sequence popup: Kitchen or Route not selected");
                showErrorPopup = true;
                showSequencePopup = false;
            }
            StateHasChanged();
        }

        protected void ClosePopups()
        {
            showSequencePopup = false;
            showErrorPopup = false;
            StateHasChanged();
        }

        protected DateTime maxDobDate = DateTime.Today;
        protected DateTime? DateOfBirth
        {
            get => clientData.Dob == default ? (DateTime?)null : clientData.Dob;
            set => clientData.Dob = value;
        }

        protected DateTime? ReferralDate
        {
            get => clientData.ReferralDate == default ? (DateTime?)null : clientData.ReferralDate;
            set => clientData.ReferralDate = value;
        }

        protected DateTime? ACCDate
        {
            get => clientData.ACCDate == default ? (DateTime?)null : clientData.ACCDate;
            set => clientData.ACCDate = value;
        }
        protected DateTime? ACCToDate
        {
            get => clientData.ACCToDate == default ? (DateTime?)null : clientData.ACCToDate;
            set => clientData.ACCToDate = value;
        }



        protected void FeedbackDeleteConfirmation(string feedBackId)
        {
            feedbackDelete = true;
            deleteFeedBackId = feedBackId;
            ConfirmDialogCallLogRef!.Show();

        }
        protected void ShowDeleteCallLogConfirm(long logId)
        {
            deleteCallLogId = logId;
            ConfirmDialogCallLogRef!.Show();
        }
        protected async Task OnConfirmDelete(bool confirmed)
        {
            if (confirmed)
            {
                LoadingService.ShowLoader();
                if (feedbackDelete)
                {
                    feedbackDelete = false;
                    await DeleteFeedBack(deleteFeedBackId);
                }
                else
                {
                    await DeleteCallLog(deleteCallLogId);
                    searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                    PageCount = 1;
                    callLogsList.Clear();
                    await LoadCallLogs();
                    StateHasChanged();
                }

            }
            else
            {
                feedbackDelete = false;
            }
        }

        protected async Task DeleteCallLog(long dhbId)
        {
            var data = await clientInfoApi.DeleteCallLog(new DeleteCallLogDto()
            {
                CallLogId = dhbId,
                ClientId = clientData!.UserId!.Value
            });
            if (data.Success)
            {
                string successMessage = ToastMessagesList.CallLogDeleted.GetDescription();
                await InvokeAsync(() =>
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                });
            }
        }
        protected string addCallLogDialogTitle = PopupTitles.NewCallLog.GetDescription();
        protected string addExceptionDialogTitle = PopupTitles.NewException.GetDescription();
        protected void EditCallLog(long callLogId)
        {
            var callLog = callLogsList.FirstOrDefault(x => x.Id == callLogId);
            if (callLog != null)
            {
                viewCallLogOnly = false;
                addCallLogRequestDto = new CallLogRequestDto
                {
                    Id = callLog.Id,
                    Details = callLog.Details,
                    SystemOwner = callLog.SystemOwner,
                    ClientId = clientId,
                    IncidenDate = callLog.IncidentDate,
                };
                addNewCallLogsSelectedDate = DateOnly.FromDateTime(callLog.IncidentDate.Value);
                addCallLogDialogTitle = PopupTitles.EditCallLog.GetDescription();
                CallLogPopupHideShow();
            }
        }
        protected string callLogActionType = "add";
        protected long callLogActionId;
        protected void SetActionTypeCallLog(long callLogId, string type)
        {
            callLogActionType = type;
            callLogActionId = callLogId;

        }

        protected void ViewCallLog(long callLogId)
        {

            var callLog = callLogsList.FirstOrDefault(x => x.Id == callLogId);
            if (callLog != null)
            {
                addCallLogRequestDto = new CallLogRequestDto
                {
                    Id = callLog.Id,
                    Details = callLog.Details,
                    SystemOwner = callLog.SystemOwner,
                    ClientId = clientId,
                    IncidenDate = callLog.IncidentDate,
                };
                viewCallLogOnly = true;
                addNewCallLogsSelectedDate = DateOnly.FromDateTime(callLog.IncidentDate.Value);
                addCallLogDialogTitle = PopupTitles.CallLogDetails.GetDescription();
                CallLogPopupHideShow();
            }
        }


        protected async Task SetActiveTab(string tab)
        {
            if (SaveEditButton == Operation.Create)
            {
                return;
            }
            activeTab = tab;
            StateHasChanged();
            if (tab == ClientTabs.MealHistory.GetDescription())
            {
                totalRecordCount = 0;
                mealHistoryList.Clear();
                PageCount = 1;
                showMealHistoryWithFeedBack = false;
                customDateWiseMealHistoryData = false;
                StateHasChanged();
                await LoadMealData();
            }
            else if (tab == ClientTabs.CallLogs.GetDescription())
            {
                callLogsList.Clear();
                await LoadCallLogs();
            }
            else if (tab == ClientTabs.Exceptions.GetDescription())
            {
                ClearSeelctionListData();
                await Task.Delay(300);
                await LoadKitchenRouteData(selectedClientRecord.UserId.Value);
                StateHasChanged();
                await LoadExceptions();
            }
            else if (tab == ClientTabs.MealDetails.GetDescription())
            {

                if (clientId > 0)
                {
                    LoadingService.ShowLoader();
                    ClearSeelctionListData();
                    await Task.Delay(300);
                    StateHasChanged();
                    await GetMealDetailsByClientId();
                }
            }

        }
        private void ClearSeelctionListData()
        {
            mealDetailsList.ForEach((meal) =>
            {
                meal.SelectedSpecialInsListData.ForEach((item) =>
                {
                    item.IsSelected = false;
                });
                OnSelectedMultiCheckDropdown(meal.SelectedSpecialInsListData, meal.CardId);
                meal.SelectedSpecialInsListData.Clear();
            });
            exceptionsDetailsList.ForEach((exception) =>
            {
                exception.SelectedSpecialInsListData.ForEach((item) =>
                {
                    item.IsSelected = false;
                });
                OnSelectedMultiCheckExceptionDropdown(exception.SelectedSpecialInsListData, exception.CardId);
                exception.SelectedSpecialInsListData.Clear();
            });

        }
        protected async Task LoadMealData()
        {
            try
            {
                LoadingService.ShowLoader();
                StateHasChanged();
                var requestData = new SearchPaginationRequest
                {
                    PaginationRequestDto = new PaginationRequest
                    {
                        PageNo = PageCount,
                        PageSize = 20
                    },
                    IsActive = showMealHistoryWithFeedBack,
                    StartDate = !customDateWiseMealHistoryData ? "" : formDateMealHistory.ToString(DateFormats.YyyyMmDd.GetDescription()),
                    EndDate = !customDateWiseMealHistoryData ? "" : tillDateMealHistory.ToString(DateFormats.YyyyMmDd.GetDescription()),
                    CreatedBy = clientId,
                };
                await LoadMealHistoryData(requestData);
                LoadingService.HideLoader();


            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while load call logs.");

            }
        }
        private async Task LoadMealHistoryData(SearchPaginationRequest requestData)
        {
            try
            {
                isDataLoading = true;

                var result = await clientInfoApi.GetMealHistoryFilterByClientId(requestData);
                totalRecordCount = result.Pagination!.TotalCount;

                if (result.Success)
                {

                    if (PageCount > 1)
                    {
                        mealHistoryList.AddRange([.. result.Payload]);
                    }
                    else
                    {
                        mealHistoryList.Clear();
                        PageCount = 1;
                        mealHistoryList = [.. result.Payload];
                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in LoadMealHistoryData");
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        bool customDateWiseMealHistoryData = false;
        protected void CustomDateRangeClicked()
        {
            customDateWiseMealHistoryData = true;
            mealHistoryDateSelectorPopupShowHide = mealHistoryDateSelectorPopupShowHide != "" ? "" : "d-none";
        }
        protected async Task ShowAllMealHistoryData()
        {
            showMealHistoryWithFeedBack = false;
            customDateWiseMealHistoryData = false;

            PageCount = 1;
            await LoadMealData();
        }

        protected void AddCallLogs()
        {

            addCallLogDialogTitle = PopupTitles.NewCallLog.GetDescription();
            addCallLogRequestDto = new CallLogRequestDto();
            addNewCallLogsSelectedDate = DateOnly.FromDateTime(DateTime.Now);
            confirmDialogAddCallLog!.Show();

        }
        protected void CallLogPopupHideShow(bool fromAddNewCallLog = false)
        {
            if (fromAddNewCallLog)
            {
                viewCallLogOnly = false;
                addCallLogRequestDto = new();
            }
            callLogsAddPopupShowHide = callLogsAddPopupShowHide != "" ? "" : "d-none";
            activeTab = ClientTabs.CallLogs.GetDescription();
        }

        protected void additionalInfoPopupHideShow(bool fromAddNewAdditionalInfo = false)
        {
            if (fromAddNewAdditionalInfo)
            {
                clientViewOnly = false;
                clientData = new();
            }
            additionalInfoAddPopupShowHide = additionalInfoAddPopupShowHide != "" ? "" : "d-none";
            activeTab = ClientTabs.BasicDetails.GetDescription();
        }
        protected void ExceptionPopupHideShow(bool isNew = false, bool isFromCancel = false)
        {
            if (isNew)
            {
                isEditException = false;
                viewExceptionOnly = false;
                addExceptionDialogTitle = PopupTitles.NewException.GetDescription();
                exceptionsDetailsList.ForEach((e) =>
                {
                    e.SelectedSpecialInsListData.ForEach((item) =>
                    {
                        item.IsSelected = false;

                    });
                    e.SelectedSpecialInsListData = [];
                    e.ExceptionItemDto.Exception = new ExceptionResponseDto();
                    e.ExceptionItemDto.Exception.StartDate = minSelectableDate;
                    e.ExceptionItemDto.ExceptionItem.MealTypeId = null;
                    e.ExceptionItemDto.ExceptionItem.Monday = 0;
                    e.ExceptionItemDto.ExceptionItem.Tuesday = 0;
                    e.ExceptionItemDto.ExceptionItem.Wednesday = 0;
                    e.ExceptionItemDto.ExceptionItem.Thursday = 0;
                    e.ExceptionItemDto.ExceptionItem.Friday = 0;
                    e.IsSpecial = false;

                    OnSelectedMultiCheckExceptionDropdown(e.SelectedSpecialInsListData, e.CardId);
                });

            }
            else
            {

                exceptionsDetailsList.ForEach((e) =>
                {
                    e.SelectedSpecialInsListData = [];
                    if (!String.IsNullOrEmpty(e.ExceptionItemDto!.ExceptionItem.SpecialInstructionIds)
                    || e!.ExceptionItemDto!.ExceptionItem!.MealCategory!.Contains("Speacial"))
                    {
                        foreach (var si in e.SpecialInsListData)
                        {
                            foreach (var csv in e!.ExceptionItemDto!.ExceptionItem!.SpecialInstructionIds!.Split(','))
                            {
                                if (si.Id.ToString().ToLower() == csv.ToString().ToLower())
                                {
                                    si.IsSelected = true;
                                    e.SelectedSpecialInsListData.Add(si);
                                }
                            }
                        }

                        e.IsSpecial = true;
                    }
                });

            }


            activeTab = ClientTabs.Exceptions.GetDescription();
            exceptionAddPopupShowHide = exceptionAddPopupShowHide != "" ? "" : "d-none";
            StateHasChanged();


        }
        protected bool feedbackDivShow = false;

        private async Task GetExitReaonsListData()
        {
            try
            {
                await GetMealTypeList();
                var result = await exitReasonsApi.GetAllExitReasons();
                if (result.Success)
                {
                    exitReasonsDataList.Clear();
                    if (result.Payload != null)
                    {
                        exitReasonsDataList = result.Payload.Where(x => !string.IsNullOrEmpty(x.ExitReason) && x.Status == StatusType.ActiveStatus.GetDescription())
                            .OrderBy(x => x.ExitReason).ToList();

                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  GetExitReaonsListData");
            }
            finally
            {

                StateHasChanged();
            }

        }

        protected void ChangeFeedbackDivValues(string orderId)
        {
            feedbackDivShow = !feedbackDivShow;
            var meal = mealHistoryList.FirstOrDefault(md => md.OrderId == orderId);
            if (meal != null)
            {
                if (meal.FeedBackUpdateDate == null)
                {
                    meal.FeedbackDetails = "";
                    meal.FeedbackType = null;
                    meal.SelectedFeedBackTypeValue = null;
                    meal.CustomType = null;
                }
                meal.IsFeedBackOpened = !meal.IsFeedBackOpened;
                meal.IsEditModeActive = false;
            }
        }

        protected void EditFeedBackData(string orderId)
        {
            var meal = mealHistoryList.FirstOrDefault(md => md.OrderId == orderId);
            if (meal != null)
            {
                meal.IsEditModeActive = !meal.IsEditModeActive;
                meal.SelectedFeedBackTypeValue = meal.FeedbackType;
            }
        }
        protected string GetFeedBackTypeValue(string id, string custom)
        {
            var feedBackValue = feedBackButtonList.FirstOrDefault(md => md.LabelValue == id);
            if (feedBackValue != null)
            {
                return feedBackValue.LabelText + (id == "0" ? " (" + custom + ")" : "");
            }
            return "";
        }

        private async Task GetMealTypeList()
        {
            try
            {
                StateHasChanged();
                var result = await clientInfoApi.GetMealTypeList();
                if (result.Success)
                {
                    mealTypesList.Clear();
                    if (result.Payload != null)
                    {
                        mealTypesList = result.Payload;
                        mealTypesList.Add(new MealTypeResponseDto
                        {
                            Id = 0,
                            MealName = "None",
                            MealCategory = "MN",
                            IsSpl = false,
                            MealId = 0
                        });
                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in  GetMealTypeList");
            }
        }
        protected void OnChangedSpecialIns(ChangeEventArgs e, int count)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == count);
                if (mealDetail != null && mealDetail.SubscriptionItemDto != null)
                {
                    mealDetail.SubscriptionItemDto.SpecialInstructionIds = e.Value.ToString();
                }
            }
        }
        protected void OnChangedExitReasong(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var exitRe = exitReasonsDataList.FirstOrDefault(m => m.Id == selectedId);
                if (exitRe != null)
                {
                    exitReasonSelectedId = exitRe.ExitReasonId ?? 0;
                }
            }
            else
            {
                exitReasonSelectedId = 0;
            }
        }
        protected void OnChangedMealType(ChangeEventArgs e, int count)
        {
            var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == count);
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var selectedMealType = mealTypesList.FirstOrDefault(m => m.Id == selectedId);

                if (selectedMealType != null)
                {
                    if (mealDetail != null && mealDetail.SubscriptionItemDto != null)
                    {
                        mealDetail!.SelectedSpecialInsListData.ForEach((e) =>
                        {
                            e.IsSelected = false;
                        });
                        OnSelectedMultiCheckDropdown(mealDetail!.SelectedSpecialInsListData, count);
                        mealDetail!.SelectedSpecialInsListData!.Clear();

                        // Fix for CS0266 and CS8629: Ensure nullable bool is explicitly checked for null and cast to non-nullable bool.  
                        if (selectedId != 0)
                        {
                            mealDetail.SubscriptionItemDto.MealCategory = selectedMealType.MealCategory;
                        }
                        mealDetail.IsSpecial = selectedMealType.IsSpl ?? false;
                        mealDetail.SubscriptionItemDto.MealTypeId = selectedMealType.MealId;
                        mealDetail.SubscriptionItemDto.SpecialInstructionIds = "";
                        mealDetail.SubscriptionItemDto.Details = "";
                        // Add any other properties you need to set from the selectedMealType object
                    }
                }
            }
            else
            {
                if (mealDetail != null && mealDetail.SubscriptionItemDto != null)
                {
                    mealDetail.SubscriptionItemDto.MealTypeId = null;
                    mealDetail.IsSpecial = false;
                    mealDetail!.SelectedSpecialInsListData.ForEach((e) =>
                    {
                        e.IsSelected = false;
                    });
                    OnSelectedMultiCheckDropdown(mealDetail!.SelectedSpecialInsListData, count);
                    mealDetail!.SelectedSpecialInsListData!.Clear();
                    mealDetail.SubscriptionItemDto.Details = "";
                    // Add any other properties you need to set from the selectedMealType object
                }
            }
            StateHasChanged();
        }

        protected void OnChangedExceptionMealType(ChangeEventArgs e, int count)
        {
            var mealDetail = exceptionsDetailsList.FirstOrDefault(md => md.CardId == count);
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var selectedMealType = mealTypesList.FirstOrDefault(m => m.Id == selectedId);


                if (selectedMealType != null)
                {
                    if (mealDetail != null && mealDetail.ExceptionItemDto != null)
                    {
                        mealDetail!.SelectedSpecialInsListData.ForEach((e) =>
                        {
                            e.IsSelected = false;
                        });
                        OnSelectedMultiCheckExceptionDropdown(mealDetail!.SelectedSpecialInsListData, count);
                        mealDetail!.SelectedSpecialInsListData!.Clear();
                        if (selectedId != 0)
                        {
                            mealDetail.ExceptionItemDto.ExceptionItem.MealCategory = selectedMealType.MealCategory;
                        }
                        mealDetail.IsSpecial = selectedMealType.IsSpl ?? false;
                        mealDetail.ExceptionItemDto.ExceptionItem.MealTypeId = selectedMealType.MealId;
                        mealDetail.ExceptionItemDto.ExceptionItem.SpecialInstructionIds = "";
                        mealDetail.ExceptionItemDto.ExceptionItem.Details = "";
                        // Add any other properties you need to set from the selectedMealType objectif


                    }
                }
                if (selectedId == -1)
                    mealDetail.IsSpecial = false;

            }
            else
            {
                if (mealDetail != null && mealDetail.ExceptionItemDto != null)
                {
                    mealDetail.ExceptionItemDto.ExceptionItem.MealTypeId = null;
                    mealDetail.SelectedSpecialInsListData = [];
                }
            }

            StateHasChanged();
        }

        protected void ToggleActive(ChangeEventArgs e, int count)
        {
            bool isChecked = (bool)e.Value;
            Console.WriteLine($"Toggle clicked for card {count}, isChecked: {isChecked}");
            var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == count);
            mealDetail.IsAllDayValueSame = isChecked;
            if (mealDetail != null && mealDetail.SubscriptionItemDto != null)
            {
                if (isChecked)
                {
                    mealDetail.SubscriptionItemDto.Tuesday = mealDetail.SubscriptionItemDto.Monday;
                    mealDetail.SubscriptionItemDto.Wednesday = mealDetail.SubscriptionItemDto.Monday;
                    mealDetail.SubscriptionItemDto.Thursday = mealDetail.SubscriptionItemDto.Monday;
                    mealDetail.SubscriptionItemDto.Friday = mealDetail.SubscriptionItemDto.Monday;
                }
                else
                {
                    mealDetail.SubscriptionItemDto.Tuesday = 0;
                    mealDetail.SubscriptionItemDto.Wednesday = 0;
                    mealDetail.SubscriptionItemDto.Thursday = 0;
                    mealDetail.SubscriptionItemDto.Friday = 0;
                }
            }
        }

        protected async Task ValidateMealFields()
        {
            bool hasEmptyWeekdayQuantity = false;
            bool requiresDetails = false;
            var mainMeal = mealDetailsList.FirstOrDefault(md => md.SubscriptionItemDto?.MealCategory == "MN");
            if (mainMeal?.SubscriptionItemDto?.MealTypeId is null or 0)
            {
                meakInfoAlertMessage = "Please select a valid value for Main Meal Category";
                confirmDialogMealInfoDialog?.Show();
                return;
            }

            foreach (var meal in mealDetailsList)
            {
                var item = meal.SubscriptionItemDto;
                if (item == null) continue;

                bool isMainMeal = item.MealCategory == "MN";
                bool allDaysZero = (item.Monday ?? 0) == 0 &&
                                   (item.Tuesday ?? 0) == 0 &&
                                   (item.Wednesday ?? 0) == 0 &&
                                   (item.Thursday ?? 0) == 0 &&
                                   (item.Friday ?? 0) == 0;

                if (isMainMeal && allDaysZero)
                {
                    meakInfoAlertMessage = $"Please enter a quantity for at least one weekday for {item.MealCategory} meal type.";
                    hasEmptyWeekdayQuantity = true;
                    break;
                }

                bool hasOtherInstruction = meal.SelectedSpecialInsListData.Any(x => x.Id == 0);
                if (hasOtherInstruction && string.IsNullOrWhiteSpace(item.Details))
                {
                    meakInfoAlertMessage = "Details is not present for 'Other Instruction'";
                    requiresDetails = true;
                    break;
                }
            }

            if (hasEmptyWeekdayQuantity || requiresDetails)
            {
                confirmDialogMealInfoDialog?.Show();
                return;
            }

            if (mealDetailsStartDate == null)
            {
                meakInfoAlertMessage = "Please select meal start date first";
                confirmDialogMealInfoDialog?.Show();
                return;
            }
            if (mealEndDate < mealDetailsStartDate && mealDetailsActiveOrExitStatus == "Exit")
            {
                meakInfoAlertMessage = "End Date cannot be less than Start Date";
                confirmDialogMealInfoDialog?.Show();
                return;
            }

            await SaveMealDetails();
        }

        protected async Task SaveMealDetails()
        {
            try
            {
                if (!IsClientValid())
                    return;

                LoadingService.ShowLoader();

                var request = BuildMealDetailsRequest();
                if (mealDetailsStartDate != null)
                {
                    mealStartDateAvailable = true;

                }
                if (request.MealSubscription!.EndDate != null && request.MealSubscription.ExitReasonId == 0)
                {
                    await ShowToastAsync(ToastType.Warning, "Please select exit reason first.");
                    return;
                }

                var response = await clientInfoApi.CreateOrUpdateClentMealInfo(request);
                if (response.Success)
                {
                    await HandleSuccessfulSave(response, request.MealSubscription.ExitReasonId > 0);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in SaveMealDetails");
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }
        private bool IsClientValid()
        {
            if (clientData?.UserId == null || clientData.UserId == 0)
            {
                _ = ShowToastAsync(ToastType.Danger, "Something went wrong.");
                return false;
            }
            return true;
        }

        private ClientMealDetailsRequestDto BuildMealDetailsRequest()
        {
            var request = new ClientMealDetailsRequestDto
            {
                MealSubscriptionItems = GetValidSubscriptionItems(),
                MealSubscription = BuildMealSubscription()
            };

            return request;
        }

        private List<MealSubscriptionItemDto> GetValidSubscriptionItems()
        {
            var validItems = new List<MealSubscriptionItemDto>();
            foreach (var detail in mealDetailsList)
            {
                var item = detail.SubscriptionItemDto;
                bool otherAvail = detail.SelectedSpecialInsListData.Any(item => item.Id == 0);
                if (item?.MealTypeId != null && HasAnyMealDay(item))
                {
                    if (!otherAvail)
                    {
                        item.Details = "";
                    }
                    item.ClientId = clientData.UserId;
                    item.CustomId = $"{item.MealCategory}:{clientId}";

                    validItems.Add(item);
                }
            }
            return validItems;
        }

        private static bool HasAnyMealDay(MealSubscriptionItemDto item)
        {
            return item.Monday >= 0 || item.Tuesday >= 0 || item.Wednesday >= 0 ||
                   item.Thursday >= 0 || item.Friday >= 0 || item.Saturday >= 0 || item.Sunday >= 0;
        }

        private MealSubscriptionDto BuildMealSubscription()
        {
            string mEndDate = mealEndDate.ToString("yyyy-MM-dd");
            string? mStartDate = mealDetailsStartDate?.ToString("yyyy-MM-dd");
            clientExited = false;
            return new MealSubscriptionDto
            {
                ClientId = clientData!.UserId ?? 0,
                StartDate = DateTime.Parse(mStartDate!, CultureInfo.InvariantCulture),
                EndDate = mealDetailsActiveOrExitStatus == "Exit" ? DateTime.Parse(mEndDate, CultureInfo.InvariantCulture) : null,
                ExitReasonId = mealDetailsActiveOrExitStatus == "Exit" ? exitReasonSelectedId : 0
            };
        }

        private async Task ShowToastAsync(ToastType type, string message)
        {
            await InvokeAsync(() => TriggerToastMessage.Notify(new ToastMessage(type, message)));
        }

        protected async Task HandleSuccessfulSave(ServiceOperationResult<long> response, bool exited)
        {
            if (exited)
                clientExited = true;

            logger.LogInformation("Meal details saved successfully.");

            string message;
            if (!string.IsNullOrWhiteSpace(response.SuccessMessage))
            {
                message = response.SuccessMessage;
            }
            else
            {
                if (SaveEditButton == Operation.Create)
                {
                    message = ToastMessagesList.MealDetailsCreated.GetDescription();
                }
                else
                {
                    message = ToastMessagesList.MealDetailsUpdated.GetDescription();
                }
            }

            await ShowToastAsync(ToastType.Success, message);

            if (SaveEditButton == Operation.Create)
                GoBack();
        }

        public Task OnFromDateChanged(DateTime? newStartDate)
        {

            var mException = exceptionsDetailsList!.FirstOrDefault()!.ExceptionItemDto!.Exception;
            mException.StartDate = newStartDate;

            if (newStartDate.HasValue)
            {
                // Automatically set ToDate to next day
                mException.EndDate = newStartDate.Value.AddDays(1);
            }
            else
            {
                mException.EndDate = null;
            }
            SetMinSelectableDate();
            return Task.CompletedTask;
        }

        protected async Task ValidateExceptionFields()
        {
            bool isAllRequiredFieldFilled = true;
            bool allQuantityValueIsZero = false;
            bool detailsRequired = false;
            var subscribeData = exceptionsDetailsList.FirstOrDefault(md => md.ExceptionItemDto!.ExceptionItem.MealCategory == "MN");
            var data = await clientInfoApi.GetMealDetailsByClientId(new RequestIdModel { Id = clientData.UserId ?? 0 });
            if (exceptionsDetailsList!.FirstOrDefault()!.ExceptionItemDto!.Exception!.Status == StatusType.Change.GetDescription())
            {
                if (subscribeData == null || subscribeData!.ExceptionItemDto!.ExceptionItem.MealTypeId == null || subscribeData!.ExceptionItemDto!.ExceptionItem!.MealTypeId == 0)
                {
                    exceptionInfoAlertMessage = "Please select a valid value for Main Meal Category";
                    confirmDialogExceptionInfoDialog!.Show();
                    return;
                }
                foreach (var exception in exceptionsDetailsList)
                {

                    // Check if at least one weekday has a value greater than zero
                    if ((exception!.ExceptionItemDto!.ExceptionItem.Monday ?? 0) == 0 &&
                        (exception!.ExceptionItemDto!.ExceptionItem.Tuesday ?? 0) == 0 &&
                        (exception!.ExceptionItemDto!.ExceptionItem.Wednesday ?? 0) == 0 &&
                        (exception!.ExceptionItemDto!.ExceptionItem.Thursday ?? 0) == 0 &&
                        (exception!.ExceptionItemDto!.ExceptionItem.Friday ?? 0) == 0 && exception!.ExceptionItemDto!.ExceptionItem.MealCategory == "MN")
                    {

                        allQuantityValueIsZero = true;
                        exceptionInfoAlertMessage = "Please enter a quantity for at least one weekday for " + exception.ExceptionItemDto.ExceptionItem.MealCategory + " meal type.";
                        isAllRequiredFieldFilled = false;
                        break;
                    }
                    if (exception.SelectedSpecialInsListData.Any(x => x.Id == 0) && string.IsNullOrEmpty(exception.ExceptionItemDto.ExceptionItem.Details))
                    {
                        exceptionInfoAlertMessage = "Details is not Present for Other Instruction";
                        detailsRequired = true;
                        break;
                    }
                }


                // If validation fails and no cards are filled, show the confirmation dialog
                if (allQuantityValueIsZero || detailsRequired)
                {
                    confirmDialogExceptionInfoDialog!.Show();
                    return;
                }
            }
            await SaveException();
        }


        protected async Task SaveException()
        {
            DateTime setUpdatedOn;
            /*******  Set Updated On ***********/
            var currentTime = DateTime.Now.TimeOfDay;
            if (currentTime > kitchenRouteData.DCuttOf.TimeOfDay)
            {
                setUpdatedOn = DateTime.Today;
            }
            else
            {
                setUpdatedOn = DateTime.Today.AddDays(-1);
            }

            /**************/

            string successMessage = "";
            if (activeTab == ClientTabs.Exceptions.GetDescription())
            {
                var UserId = SessionServiceObj.GetSessionValue("UserId");
                ExceptionResquestDto request = new ExceptionResquestDto();
                request.Exception = new ExceptionResponseDto
                {
                    Id = exceptionsDetailsList!.FirstOrDefault()!.ExceptionItemDto!.Exception.Id,
                    ClientId = selectedClientRecord!.UserId!.Value,
                    StartDate = exceptionsDetailsList!.FirstOrDefault()!.ExceptionItemDto!.Exception.StartDate,
                    EndDate = exceptionsDetailsList!.FirstOrDefault()!.ExceptionItemDto!.Exception.EndDate,
                    Status = exceptionsDetailsList!.FirstOrDefault()!.ExceptionItemDto!.Exception.Status,
                    UpdatedBy = Convert.ToInt64(UserId),
                    UpdatedOn = setUpdatedOn
                };
                if (request.Exception.Status != StatusType.Pause.GetDescription())
                {
                    if (request.ExceptionItems == null)
                    {
                        request.ExceptionItems = new List<ExceptionItemRequestDto>();
                    }
                    AssignExceptiomItem(request, exceptionsDetailsList);
                }
                try
                {
                    string jsonString = JsonSerializer.Serialize(request);
                    var response = await clientInfoApi.CreateOrUpdateException(request);

                    if (response.Success)
                    {
                        logger.LogInformation("Exception saved successfully.");

                        if (request.Exception.Id <= 0)
                        {
                            ShowToastAsync(ToastType.Success, ToastMessagesList.ExceptionCreated.GetDescription());

                        }
                        else
                        {
                            ShowToastAsync(ToastType.Success, ToastMessagesList.ExceptionUpdated.GetDescription());
                        }
                    }
                    else if (!String.IsNullOrEmpty(response.Error))
                    {
                        confirmTitle = "";
                        overlapMessage = response.Error;
                        exceptionOverlapDialog!.ShowClose();
                    }
                }
                catch (Exception exception)
                {
                    LoadingService.HideLoader();
                    logger.LogError(exception, "Error Occurred in SaveException");
                    exceptionInfoAlertMessage = ToastMessagesList.SomethingWentWrong.GetDescription();
                    confirmDialogExceptionInfoDialog!.Show();
                    return;
                }
                finally
                {
                    LoadingService.HideLoader();
                }
            }
            ExceptionPopupHideShow();
            await LoadExceptions();
            StateHasChanged();
        }

        protected void AssignExceptiomItem(ExceptionResquestDto request, List<ExceptionDetails> exceptionsDetailsList)
        {
            foreach (var exceptionItem in exceptionsDetailsList)
            {
                if (exceptionItem.ExceptionItemDto != null && exceptionItem.ExceptionItemDto.ExceptionItem.MealTypeId != null)
                {
                    if (exceptionItem.ExceptionItemDto.ExceptionItem.MealCategory != null)
                    {
                        bool otherAvail = exceptionItem.SelectedSpecialInsListData.Any(item => item.Id == 0);
                        var item = new ExceptionItemRequestDto
                        {
                            MealCategory = exceptionItem.ExceptionItemDto.ExceptionItem.MealCategory,
                            MealTypeId = exceptionItem.ExceptionItemDto.ExceptionItem.MealTypeId,
                            ClientId = selectedClientRecord.UserId.Value,
                            SpecialInstructionIds = exceptionItem.ExceptionItemDto.ExceptionItem.SpecialInstructionIds,
                            Details = !otherAvail ? "" : exceptionItem.ExceptionItemDto.ExceptionItem.Details,
                            Monday = exceptionItem.ExceptionItemDto.ExceptionItem.Monday,
                            Tuesday = exceptionItem.ExceptionItemDto.ExceptionItem.Tuesday,
                            Wednesday = exceptionItem.ExceptionItemDto.ExceptionItem.Wednesday,
                            Thursday = exceptionItem.ExceptionItemDto.ExceptionItem.Thursday,
                            Friday = exceptionItem.ExceptionItemDto.ExceptionItem.Friday,
                            ExceptionId = exceptionItem.ExceptionItemDto.ExceptionItem.ExceptionId

                        };

                        request.ExceptionItems.Add(item);
                    }
                }
            }
        }
        protected async Task GetMealDetailsByClientId()
        {
            try
            {
                LoadingService.ShowLoader();

                var data = await clientInfoApi.GetMealDetailsByClientId(new RequestIdModel { Id = clientData.UserId ?? 0 });
                if (!data.Success || data.Payload == null)
                    return;

                ProcessMealSubscriptionItems(data.Payload.MealSubscriptionItems);
                SetMealSubscriptionMetadata(data.Payload.MealSubscription);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred in Get Meal Details");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        private void ProcessMealSubscriptionItems(List<MealSubscriptionItemDto>? items)
        {
            if (items == null || items.Count == 0)
                return;

            foreach (var meal in items)
            {
                var subscribeData = mealDetailsList.FirstOrDefault(md => md.SubscriptionItemDto!.MealCategory == meal.MealCategory);
                if (subscribeData == null)
                    continue;

                var subscriptionItemDto = new MealSubscriptionItemDto
                {
                    ClientId = meal.ClientId,
                    CustomId = meal.CustomId,
                    MealCategory = meal.MealCategory,
                    Monday = meal.Monday,
                    Tuesday = meal.Tuesday,
                    Wednesday = meal.Wednesday,
                    Thursday = meal.Thursday,
                    Friday = meal.Friday,
                    Saturday = meal.Saturday,
                    Sunday = meal.Sunday,
                    SpecialInstructionIds = meal.SpecialInstructionIds,
                    MealTypeId = meal.MealTypeId,
                    Details = meal.Details
                };

                subscribeData.IsSpecial = !string.IsNullOrEmpty(subscriptionItemDto.SpecialInstructionIds);
                subscribeData.SubscriptionItemDto = subscriptionItemDto;
                subscribeData.IsAllDayValueSame = CheckAllDaysEqual(meal);

                ApplySpecialInstructions(subscribeData, subscriptionItemDto.SpecialInstructionIds);
            }
        }

        private async Task ApplySpecialInstructions(MealDetails subscribeData, string? specialInstructionIds)
        {
            if (string.IsNullOrEmpty(specialInstructionIds))
                return;

            var idList = specialInstructionIds.Split(',').ToList();
            var selectedItems = new List<Item>();

            foreach (var id in idList)
            {
                if (int.TryParse(id, out int parsedId))
                {
                    var item = subscribeData.SpecialInsListData.FirstOrDefault(md => md.Id == parsedId);
                    if (item != null)
                    {
                        item.IsSelected = true;
                        selectedItems.Add(new Item
                        {
                            Id = item.Id,
                            IsSelected = true,
                            Name = item.Name
                        });
                    }
                }
            }

            if (selectedItems.Any())
            {
                OnSelectedMultiCheckDropdown(selectedItems, subscribeData.CardId);
            }
        }

        private void SetMealSubscriptionMetadata(MealSubscriptionDto? subscription)
        {
            if (subscription == null || subscription.StartDate == null)
            {
                mealDetailsStartDate = null;
                return;
            }


            mealDetailsStartDate = DateOnly.FromDateTime(subscription.StartDate.Value);
            mealStartDateAvailable = true;

            if (subscription.ExitReasonId != null && subscription.ExitReasonId > 0)
            {
                mealDetailsActiveOrExitStatus = "Exit";
                mealEndDate = subscription.EndDate.HasValue ? DateOnly.FromDateTime(subscription.EndDate.Value) : DateOnly.FromDateTime(DateTime.Now);
                exitReasonSelectedId = subscription.ExitReasonId.Value;
                clientExited = true;
            }
        }

        protected void enableStartDate()
        {
            if (clientViewOnly)
                return;
            mealDetailsActiveOrExitStatus = "";
            viewCallLogOnly = false;
            mealStartDateAvailable = false;
            exitReasonSelectedId = 0;

            StateHasChanged();
        }

        private bool CheckAllDaysEqual(MealSubscriptionItemDto meal)
        {
            return meal.Tuesday == meal.Monday &&
                   meal.Wednesday == meal.Monday &&
                   meal.Thursday == meal.Monday &&
                   meal.Friday == meal.Monday;
        }


        // set call logs tab change
        protected async Task callLogsSetActiveTab(string tab)
        {
            callLogsList.Clear();
            callLogTab = tab;
            LoadingService.ShowLoader();
            if (tab.CompareTo(ClientTabs.ShowCallLogWithDates.GetDescription()) == 0)
            {
                await GetCallLogsDateWiseData();
            }
            else
            {
                await LoadCallLogs();
            }

        }
        protected async Task exceptionSetActiveTab(string tab)
        {
            exceptionList.Clear();
            exceptionTab = tab;
            LoadingService.ShowLoader();

            if (tab.CompareTo(ClientTabs.ShowExceptionWithDates.GetDescription()) == 0)
            {
                await GetExceptionDateWiseData();
            }
            else
            {
                await LoadExceptions();
            }
            LoadingService.HideLoader();
        }

        protected async Task SaveCallLogs()
        {
            try
            {
                if (addNewCallLogsSelectedDate > DateOnly.FromDateTime(DateTime.Now))
                {
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.CallLogDate.GetDescription()));
                    });
                    return;
                }
                LoadingService.ShowLoader();
                CallLogRequestDto requestData = new()
                {
                    Id = addCallLogRequestDto.Id,
                    Details = addCallLogRequestDto.Details,
                    IncidenDate = DateTime.Parse(addNewCallLogsSelectedDate.ToLongDateString(), CultureInfo.InvariantCulture),
                    ClientId = clientData.Id,
                    SystemOwner = SessionUserData.UserId    // addCallLogRequestDto.SystemOwner
                };
                var response = await clientInfoApi.AddCallLogs(requestData);
                if (response.Success)
                {
                    string successMessage;
                    if (requestData.Id > 0)
                    {
                        successMessage = ToastMessagesList.CallLogsUpdated.GetDescription();
                    }
                    else
                    {
                        successMessage = ToastMessagesList.CallLogCreated.GetDescription();
                    }
                    CallLogPopupHideShow();
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                    });

                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving call logs.");
            }
            finally
            {
                LoadingService.HideLoader();
                await LoadCallLogs();

            }
        }

        protected async Task LoadCallLogs()
        {
            try
            {
                PageCount = 1;
                LoadingService.ShowLoader();
                SearchPaginationRequest searchPaginationRequest = new()
                {
                    PaginationRequestDto = new PaginationRequest(),
                    CreatedBy = clientData.Id //clientId
                };
                await GetCallLogs(searchPaginationRequest);

            }
            catch (Exception exception)
            {
                LoadingService.HideLoader();
                logger.LogError(exception, "Error Occurred while load call logs.");

            }
        }
        protected async Task LoadExceptions(bool isShowAll = true)
        {
            try
            {
                PageCount = 1;
                LoadingService.ShowLoader();
                SearchPaginationRequest searchPaginationRequest = new()
                {
                    PaginationRequestDto = new PaginationRequest(),
                    CreatedBy = selectedClientRecord.UserId.Value
                };
                await GetException(searchPaginationRequest);
                StateHasChanged();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while load call logs.");
                LoadingService.HideLoader();

            }
        }


        protected async Task GetCallLogs(SearchPaginationRequest paginationRequest)
        {
            try
            {
                LoadingService.ShowLoader();
                totalCallLogsRecords = 0;
                var result = await FetchCallLogsListData(paginationRequest);
                totalCallLogsRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            callLogsList.AddRange([.. result.Payload]);
                        }
                        else
                        {
                            callLogsList.Clear();
                            PageCount = 1;
                            callLogsList = [.. result.Payload];
                        }

                        pagination = result.Pagination ?? new PaginationInformation();
                    }
                }

            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while load call logs.");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        protected async Task GetException(SearchPaginationRequest paginationRequest)
        {
            try
            {

                totalExceptionRecords = 0;
                var result = await FetchExceptionListData(paginationRequest);
                totalExceptionRecords = totalExceptionDateWiseRecords = result.Pagination!.TotalCount;
                if (result.Success)
                {
                    if (result.Payload != null)
                    {
                        if (paginationRequest!.PaginationRequestDto!.PageNo > 1)
                        {
                            exceptionList.AddRange([.. result.Payload]);
                            exceptionList.ForEach(x =>
                            {
                                if (x.Status == StatusType.Pause.GetDescription())
                                {
                                    x.Status = StatusType.OnHold.GetDescription();
                                }
                                else
                                {
                                    x.Status = StatusType.ChangeOfMeal.GetDescription();
                                }
                            });
                            exceptionList.FirstOrDefault().EndDate = kitchenRouteData.EndDate;
                        }
                        else
                        {
                            exceptionList.Clear();
                            PageCount = 1;
                            exceptionList = [.. result.Payload];
                            exceptionList.ForEach(x =>
                            {
                                if (x.Status == StatusType.Pause.GetDescription())
                                {
                                    x.Status = StatusType.OnHold.GetDescription();
                                }
                                else
                                {
                                    x.Status = StatusType.ChangeOfMeal.GetDescription();
                                }
                            });

                            pagination = result.Pagination ?? new PaginationInformation();
                            StateHasChanged();
                        }
                    }

                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error Occurred while loading exceptions");
            }
            finally
            {
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

        protected async Task<ServiceOperationPaginatedResult<List<CallLogResponseDto>, PaginationInformation>> FetchCallLogsListData(SearchPaginationRequest callLogRequest)
        {
            return await clientInfoApi.CalllogListWithFilter(callLogRequest ?? new SearchPaginationRequest());
        }

        protected async Task<ServiceOperationPaginatedResult<List<ExceptionResponseDto>, PaginationInformation>> FetchExceptionListData(SearchPaginationRequest exceptionRequest)
        {
            return await clientInfoApi.ExceptionsListWithFilter(exceptionRequest ?? new SearchPaginationRequest());
        }
        protected async Task SelectedPage()
        {
            if (totalCallLogsRecords == callLogsList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            PageCount = PageCount + 1;
            paginationRequest!.PageNo = PageCount;
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = paginationRequest,
            };
            if (this.searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
                searchPaginationRequest.CreatedBy = clientData.Id;
            }
            await GetCallLogs(searchPaginationRequest);

        }
        protected async Task SelectedExceptionPage()
        {

            if (totalExceptionRecords == exceptionList.Count)
            {
                return;
            }

            LoadingService.ShowLoader();
            PageCount = PageCount + 1;
            paginationRequest!.PageNo = PageCount;
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = paginationRequest,
            };
            if (this.searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
            }
            await GetException(searchPaginationRequest);

        }
        protected async Task LoadMoreMealHistoryData()
        {
            if (totalRecordCount == mealHistoryList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            PageCount = PageCount + 1;
            await LoadMealData();

        }
        protected async Task LoadMoreExceptionsData()
        {
            if (totalRecordCount == exceptionList.Count)
            {
                return;
            }
            LoadingService.ShowLoader();
            PageCount = PageCount + 1;
            await LoadExceptions();

        }
        protected void OnCallLogsFromDateChanged(DateOnly e)
        {
            Console.Write("Hello");
            if (e.Day != null && callLogTab == ClientTabs.ShowCallLogWithDates.GetDescription())
            {
                callLogsFromSelectedDate = e;
                Console.WriteLine($"Selected From Date: {callLogsFromSelectedDate}");
            }
        }
        protected void OnCallLogsToDateChanged(DateOnly e)
        {
            if (e != null && callLogTab == ClientTabs.ShowCallLogWithDates.GetDescription())
            {
                callLogsToSelectedDate = e;
                // Add any additional logic you need to handle the date change
                Console.WriteLine($"Selected From Date: {callLogsFromSelectedDate}");
            }
        }
        protected void OnExceptionFromDateChanged(DateOnly e)
        {
            if (e.Day != null && exceptionTab == ClientTabs.ShowExceptionWithDates.GetDescription())
            {
                exceptionFromSelectedDate = e;
                Console.WriteLine($"Selected From Date: {callLogsFromSelectedDate}");
            }
        }
        protected void OnExceptionToDateChanged(DateOnly e)
        {
            if (e.Day != null && exceptionTab == ClientTabs.ShowExceptionWithDates.GetDescription())
            {
                exceptionToSelectedDate = e;
                Console.WriteLine($"Selected From Date: {callLogsFromSelectedDate}");
            }
        }
        protected async Task GetCallLogsDateWiseData()
        {
            if (callLogsFromSelectedDate > callLogsToSelectedDate)
            {
                await InvokeAsync(() =>
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.StartDateGreaterEndDate.GetDescription()));
                });
                return;
            }
            PageCount = 1;
            callLogsList = [];
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                PaginationRequestDto = paginationRequest,
                StartDate = callLogsFromSelectedDate.ToString(DateFormats.YyyyMmDd.GetDescription()),
                EndDate = callLogsToSelectedDate.ToString(DateFormats.YyyyMmDd.GetDescription()),
                CreatedBy = clientData.Id
            };
            if (this.searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
                searchPaginationRequest.CreatedBy = clientData.Id;
            }
            await GetCallLogs(searchPaginationRequest);
        }
        protected async Task GetExceptionDateWiseData()
        {
            if (exceptionFromSelectedDate > exceptionToSelectedDate)
            {
                await InvokeAsync(() =>
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.StartDateGreaterEndDate.GetDescription()));
                });
                return;
            }
            if (exceptionToSelectedDate == null)
                return;
            PageCount = 1;
            exceptionList = [];
            SearchPaginationRequest searchPaginationRequest = new SearchPaginationRequest()
            {
                CreatedBy = selectedClientRecord.UserId.Value,
                PaginationRequestDto = paginationRequest,
                StartDate = exceptionFromSelectedDate.ToString(DateFormats.YyyyMmDd.GetDescription()),
                EndDate = exceptionToSelectedDate?.ToString(DateFormats.YyyyMmDd.GetDescription()),
            };
            if (this.searchPaginationRequest != null)
            {
                searchPaginationRequest.SearchParameterDto = this.searchPaginationRequest.SearchParameterDto;
            }
            await GetException(searchPaginationRequest);
        }
        protected void SetFeedBackTypeValue(string feedBackTypeValue, string? orderId)
        {
            var meal = mealHistoryList.FirstOrDefault(md => md.OrderId == orderId);
            if (meal != null)
            {
                meal.SelectedFeedBackTypeValue = feedBackTypeValue;
            }
        }

        protected async Task SaveFeedBack(MealHistoryResponseDto obj)
        {
            try
            {
                string feedBackType;
                if (string.IsNullOrEmpty(obj.FeedbackDetails))
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.EnterFeedback.GetDescription()));
                    return;
                }
                feedBackType = !string.IsNullOrEmpty(obj.SelectedFeedBackTypeValue!) ? obj.SelectedFeedBackTypeValue! : obj.FeedbackType!;
                if (string.IsNullOrEmpty(feedBackType))
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.FeedbackTypeSelect.GetDescription()));
                    return;
                }

                LoadingService.ShowLoader();
                string customType = (feedBackType == "0" && !string.IsNullOrEmpty(obj.CustomType))
                                    ? obj.CustomType
                                    : string.Empty;
                SmartqFeedbackDto requestData = new()
                {
                    OrderId = obj.OrderId!,
                    ClientId = clientId,
                    FeedbackDetails = obj.FeedbackDetails!,
                    CustomType = customType,
                    FeedbackType = feedBackType,
                    UpdatedOn = DateTime.Now,
                    UpdatedBy = UserIdFromSession

                };
                var response = await clientInfoApi.AddFeedback(requestData);
                if (response.Success)
                {
                    string successMessage;
                    if (obj.FeedBackUpdateDate != null)
                    {
                        successMessage = ToastMessagesList.FeedbackUpdated.GetDescription();
                    }
                    else
                    {
                        successMessage = ToastMessagesList.FeedbackAdded.GetDescription();
                    }
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                    });
                    await LoadMealData();

                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving call logs.");
            }
            finally
            {
                LoadingService.HideLoader();

            }
        }


        protected async Task DeleteFeedBack(string orderId)
        {
            try
            {

                var response = await clientInfoApi.DeleteFeedback(new RequestOrderIdDto() { OrderId = orderId });
                if (response.Success)
                {
                    string successMessage;
                    successMessage = response.SuccessMessage!;
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(response.Success ? ToastType.Success : ToastType.Info, successMessage));
                    });
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while DeleteFeedBack.");
            }
            finally
            {
                LoadingService.HideLoader();
                await LoadMealData();

            }
        }
        public async Task ToggleMealHistoryActive(ChangeEventArgs e)
        {
            showMealHistoryWithFeedBack = !showMealHistoryWithFeedBack;
            PageCount = 1;
            mealHistoryList.Clear();
            await LoadMealData();
        }

        private async Task LoadSpecialInstructionsList()
        {
            try
            {
                mnSpecialInstructionsList.Clear();
                dsSpecialInstructionsList.Clear();
                fmnSpecialInstructionsList.Clear();
                fdsSpecialInstructionsList.Clear();
                var result = await clientApi.GetSpecialInstructionsMealTypeWise();
                if (result != null)
                {
                    specialInstructionsByMealCategoryWise = result!;
                    specialInstructionsByMealCategoryWise.MN.ForEach(e =>
                    {
                        if (e.Status.CompareTo(StatusType.ActiveStatus.GetDescription()) == 0)
                        {
                            mnSpecialInstructionsList.Add(new Item()
                            {
                                Id = (int)e.SplInstId,
                                Name = e.SpecialInstructionName, // Map the name or other properties
                                IsSelected = false               // Set default or desired values for other properties
                            });
                        }
                    });
                    mnSpecialInstructionsList.Add(new Item()
                    {
                        Id = 0,
                        Name = "Other", // Map the name or other properties
                        IsSelected = false               // Set default or desired values for other properties
                    });
                    specialInstructionsByMealCategoryWise.DS.ForEach(e =>
                    {
                        if (e.Status.CompareTo(StatusType.ActiveStatus.GetDescription()) == 0)
                        {
                            dsSpecialInstructionsList.Add(new Item()
                            {
                                Id = (int)e.SplInstId,
                                Name = e.SpecialInstructionName, // Map the name or other properties
                                IsSelected = false               // Set default or desired values for other properties
                            });
                        }

                    });
                    dsSpecialInstructionsList.Add(new Item()
                    {
                        Id = 0,
                        Name = "Other", // Map the name or other properties
                        IsSelected = false               // Set default or desired values for other properties
                    });
                    specialInstructionsByMealCategoryWise.FMN.ForEach(e =>
                    {
                        if (e.Status.CompareTo(StatusType.ActiveStatus.GetDescription()) == 0)
                        {
                            fmnSpecialInstructionsList.Add(new Item()
                            {
                                Id = (int)e.SplInstId,
                                Name = e.SpecialInstructionName, // Map the name or other properties
                                IsSelected = false               // Set default or desired values for other properties
                            });
                        }

                    });
                    fmnSpecialInstructionsList.Add(new Item()
                    {
                        Id = 0,
                        Name = "Other", // Map the name or other properties
                        IsSelected = false               // Set default or desired values for other properties
                    });
                    specialInstructionsByMealCategoryWise.FDS.ForEach(e =>
                    {
                        if (e.Status.CompareTo(StatusType.ActiveStatus.GetDescription()) == 0)
                        {
                            fdsSpecialInstructionsList.Add(new Item()
                            {
                                Id = (int)e.SplInstId,
                                Name = e.SpecialInstructionName, // Map the name or other properties
                                IsSelected = false               // Set default or desired values for other properties
                            });
                        }

                    });
                    fdsSpecialInstructionsList.Add(new Item()
                    {
                        Id = 0,
                        Name = "Other", // Map the name or other properties
                        IsSelected = false               // Set default or desired values for other properties
                    });
                    mealDetailsList[0].SpecialInsListData = mnSpecialInstructionsList;
                    mealDetailsList[0].SelectedSpecialInsListData = mnSelectedSpInsItems;
                    mealDetailsList[1].SpecialInsListData = dsSpecialInstructionsList;
                    mealDetailsList[1].SelectedSpecialInsListData = dsSelectedSpInsItems;
                    mealDetailsList[2].SpecialInsListData = fmnSpecialInstructionsList;
                    mealDetailsList[2].SelectedSpecialInsListData = fmnSelectedSpInsItems;
                    mealDetailsList[3].SpecialInsListData = fdsSpecialInstructionsList;
                    mealDetailsList[3].SelectedSpecialInsListData = fdsSelectedSpInsItems;

                    /********** exception lists */
                    exceptionsDetailsList[0].SpecialInsListData = mnSpecialInstructionsList;
                    exceptionsDetailsList[1].SpecialInsListData = dsSpecialInstructionsList;
                    exceptionsDetailsList[2].SpecialInsListData = fmnSpecialInstructionsList;
                    exceptionsDetailsList[3].SpecialInsListData = fdsSpecialInstructionsList;

                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }

        }
        protected async Task GetMealHistoryDateWise()
        {
            if (formDateMealHistory > tillDateMealHistory)
            {
                await InvokeAsync(() =>
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.StartDateGreaterEndDate.GetDescription()));
                });
                return;
            }
            PageCount = 1;
            mealHistoryList = [];
            CustomDateRangeClicked();
            await LoadMealData();
        }

        protected async Task EditException(long id)
        {
            var response = await clientInfoApi.GetExceptionsById(new RequestIdModel() { Id = id });
            if (response.Success)
            {
                viewExceptionOnly = false;
                if (response.Payload.Exception != null)
                {
                    exceptionsDetailsList.FirstOrDefault().ExceptionItemDto.Exception = response.Payload.Exception;


                    EditExceptionItems(response);
                    addExceptionDialogTitle = PopupTitles.EditException.GetDescription();
                    ExceptionPopupHideShow();
                    StateHasChanged();
                }
            }
        }
        protected void EditExceptionItems(ServiceOperationResult<ExceptionResquestDto> response)
        {
            foreach (var ex in exceptionsDetailsList)
            {
                foreach (var item in response.Payload.ExceptionItems)
                {
                    if (ex.ExceptionItemDto.ExceptionItem.MealCategory == item.MealCategory)
                    {
                        ex.ExceptionItemDto.ExceptionItem = item;

                    }
                }
            }
        }
        public async Task ViewException(long id)
        {
            viewExceptionOnly = true;

            var response = await clientInfoApi.GetExceptionsById(new RequestIdModel() { Id = id });
            if (response.Success)
            {
                if (response.Payload.Exception != null)
                {
                    exceptionsDetailsList.FirstOrDefault().ExceptionItemDto.Exception = response.Payload.Exception;

                }
                EditExceptionItems(response);
            }
            addExceptionDialogTitle = PopupTitles.ExceptionDetails.GetDescription();
            ExceptionPopupHideShow();

        }

        protected void ShowDeleteExceptionConfirm(ExceptionResponseDto exception)
        {
            deleteDto = new ExceptionDeleteDto
            {
                ClientId = clientData.UserId,
                RequestId = exception.Id
            };
            confirmDialogExceptionRef!.Show();
        }

        protected async Task OnConfirmDeleteException(bool confirmed)
        {
            if (confirmed)
            {

                await DeleteException(deleteDto);
                searchPaginationRequest.PaginationRequestDto = new PaginationRequest();
                PageCount = 1;
                exceptionList.Clear();
                await LoadExceptions();
                StateHasChanged();
            }
        }
        protected void ShowCancelChangesConfirmation()
        {
            confirmDialogCancelAdditional!.Show();
        }
        protected void OnConfirmCancelCallLogs(bool confirmed)
        {
            if (confirmed)
            {
                CallLogPopupHideShow();
            }
        }
        protected void OnConfirmAddCallLogs(bool confirmed)
        {
            if (confirmed)
            {
                CallLogPopupHideShow(true);
            }
        }

        protected void OnConfirmCancelAdditionalInfo(bool confirmed)
        {
            if (confirmed)
            {

                GoBack();
            }
        }

        protected async Task DeleteException(ExceptionDeleteDto deleteException)
        {
            var data = await clientInfoApi.DeleteException(deleteException);
            if (data.Success)
            {
                string successMessage = ToastMessagesList.ExceptionDeleted.GetDescription();
                await InvokeAsync(() =>
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                });
            }
        }
        protected async Task LoadKitchenRouteData(long userId)
        {
            var response = await clientInfoApi.GetKitchenRoute(new RequestIdModel { Id = userId });
            if (response.Success)
            {
                if (response.Payload != null)
                {
                    kitchenRouteData = response.Payload;
                    DateTime dateTime = DateTime.Parse(kitchenRouteData.CutOffTime);
                    kitchenRouteData.CutOffTime = dateTime.ToString("HH:mm");
                    kitchenRouteData.DCuttOf = dateTime;
                }
                else
                {
                    kitchenRouteData = new KitchenRouteDto();
                }
            }
        }

        protected void OnStateChanged(ChangeEventArgs e, string option)
        {
            exceptionsDetailsList.FirstOrDefault().ExceptionItemDto.Exception.Status = option;
        }




        protected async Task GetMealInfo()
        {
            try
            {
                LoadingService.ShowLoader();
                routeList.Clear();
                await LoadRouteData();
                var request = new MealInfoRequestDto()
                {
                    ClientId = clientId,
                    OrderDate = DateTime.Now.ToString(DateFormats.YyyyMmDd.GetDescription())
                };
                var result = await clientInfoApi.GetMealInfoPDF(request);
                if (result != null)
                {
                    string fileName = "labels_preview.pdf";
                    await TriggerJS.InvokeVoidAsync("FileUtil.downloadByteArray", result.Payload, fileName);
                }
            }
            catch (Exception exception)
            {
                LoadingService.HideLoader();
            }
            finally
            {
                LoadingService.HideLoader();

            }
        }

        private string GetMealName(MealDetails detail)
        {
            var item = detail.SubscriptionItemDto;
            var matches = mealTypesList
                .Where(m => (m.MealCategory == item!.MealCategory && m.Status == StatusType.ActiveStatus.GetDescription()) || m.MealName == "None")
                .ToList();

            return matches.FirstOrDefault(x => x.MealId == item.MealTypeId)?.MealName ?? "";
        }

        private static string GetFormattedSpecialInstructions(MealDetails detail)
        {
            var names = string.Join(", ", detail.SelectedSpecialInsListData.Select(p => p.Name));

            if (detail.SelectedSpecialInsListData.Any(si => si.Id == 0))
            {
                return $"{names} ({detail.SubscriptionItemDto!.Details})";
            }

            return names;
        }


        protected void OnInputNumberChangedMonday(ChangeEventArgs e, int cardId)
        {
            if (e.Value is string inputValue)
            {
                var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == cardId);
                // Remove any "-" from the input
                inputValue = inputValue.Replace("-", "");
                // Try to parse and update the value
                bool checkValue = mealDetail.IsAllDayValueSame ?? false;
                if (int.TryParse(inputValue, out int value) && mealDetail != null)
                {
                    mealDetail.SubscriptionItemDto!.Monday = value;
                    if (checkValue)
                    {
                        mealDetail!.SubscriptionItemDto!.Tuesday = value;
                        mealDetail!.SubscriptionItemDto!.Wednesday = value;
                        mealDetail!.SubscriptionItemDto!.Thursday = value;
                        mealDetail!.SubscriptionItemDto!.Friday = value;
                    }
                }
                else
                {
                    mealDetail!.SubscriptionItemDto!.Monday = 0;
                    if (checkValue)
                    {
                        mealDetail!.SubscriptionItemDto!.Tuesday = 0;
                        mealDetail!.SubscriptionItemDto!.Wednesday = 0;
                        mealDetail!.SubscriptionItemDto!.Thursday = 0;
                        mealDetail!.SubscriptionItemDto!.Friday = 0;
                    }
                }


                StateHasChanged();
            }
        }
        private bool CheckAllChecked(int cardId)
        {
            var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == cardId);
            if (mealDetail != null)
            {
                var subscription = mealDetail!.SubscriptionItemDto;
                return subscription!.Tuesday == subscription.Monday && subscription.Wednesday == subscription.Monday &&
                       subscription.Thursday == subscription.Monday && subscription.Friday == subscription.Monday;
            }
            return false;
        }
        protected void OnInputNumberChangedTuesday(ChangeEventArgs e, int cardId)
        {
            if (e.Value is string inputValue)
            {
                var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == cardId);
                // Remove any "-" from the input
                inputValue = inputValue.Replace("-", "");
                // Try to parse and update the value
                if (int.TryParse(inputValue, out int value) && mealDetail != null)
                {
                    mealDetail.SubscriptionItemDto!.Tuesday = value;
                }
                else
                {
                    mealDetail!.SubscriptionItemDto!.Tuesday = 0;
                }
                mealDetail!.IsAllDayValueSame = CheckAllChecked(cardId);
                StateHasChanged();

            }
        }
        protected void OnInputNumberChangedWednesday(ChangeEventArgs e, int cardId)
        {
            if (e.Value is string inputValue)
            {
                var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == cardId);
                // Remove any "-" from the input
                inputValue = inputValue.Replace("-", "");
                // Try to parse and update the value
                if (int.TryParse(inputValue, out int value) && mealDetail != null)
                {
                    mealDetail.SubscriptionItemDto!.Wednesday = value;
                }
                else
                {
                    mealDetail!.SubscriptionItemDto!.Wednesday = 0;
                }
                mealDetail!.IsAllDayValueSame = CheckAllChecked(cardId);

                StateHasChanged();

            }
        }
        protected void OnInputNumberChangedThursday(ChangeEventArgs e, int cardId)
        {
            if (e.Value is string inputValue)
            {
                var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == cardId);
                // Remove any "-" from the input
                inputValue = inputValue.Replace("-", "");
                // Try to parse and update the value
                if (int.TryParse(inputValue, out int value) && mealDetail != null)
                {
                    mealDetail.SubscriptionItemDto!.Thursday = value;
                }
                else
                {
                    mealDetail!.SubscriptionItemDto!.Thursday = 0;
                }
                mealDetail!.IsAllDayValueSame = CheckAllChecked(cardId);
                StateHasChanged();
            }
        }
        protected void OnInputNumberChangedFriday(ChangeEventArgs e, int cardId)
        {
            if (e.Value is string inputValue)
            {
                var mealDetail = mealDetailsList.FirstOrDefault(md => md.CardId == cardId);
                // Remove any "-" from the input
                inputValue = inputValue.Replace("-", "");
                // Try to parse and update the value
                if (int.TryParse(inputValue, out int value) && mealDetail != null)
                {
                    mealDetail.SubscriptionItemDto!.Friday = value;
                }
                else
                {
                    mealDetail!.SubscriptionItemDto!.Friday = 0;
                }
                mealDetail!.IsAllDayValueSame = CheckAllChecked(cardId);
                StateHasChanged();
            }
        }
        //  callLogsFromSelectedDate
        protected void OnStartDateCallLogs(ChangeEventArgs e)
        {
            Console.WriteLine($"Date changed to: {e.Value}");
        }

        protected void OnlyAllowNumbers(ChangeEventArgs e)
        {
            var input = e.Value?.ToString() ?? string.Empty;

            // Filter out non-digit characters
            string onlyNumbers = new string(input.Where(char.IsDigit).ToArray());

            if (clientData.AccountContact != onlyNumbers)
            {
                clientData.AccountContact = onlyNumbers;
                StateHasChanged(); // Force UI update
            }
        }

        protected void CallLogExpanded(CallLogResponseDto obj)
        {
            var data = callLogsList.FirstOrDefault(x => x.Id == obj.Id);
            data.IsExpanded = !data.IsExpanded;
            StateHasChanged();
        }


        protected void SetAccIdentified(bool value)
        {
            isAccIdentified = value;
            clientData.Accident = value;
            if (value == false)
            {
                clientData.ACCDate = null;
                clientData.ACCToDate = null;
                clientData.ACCQuotenumber = null;
            }
        }

        protected static string FormatOrderDate(string? orderDate)
        {
            if (DateTime.TryParse(orderDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                return parsedDate.ToString(DateFormats.DdMmmmyyyyFormat.GetDescription(), CultureInfo.InvariantCulture);
            }
            return string.Empty;
        }
        protected DateOnly GetNextAllowedDate()
        {
            var today = DateTime.Today;
            var kitid = clientData.MowKitchenId;
            if (kitid != null && itemKitchen.Count > 0)
            {
                var cutOffTime = itemKitchen!.Where(x => x.Id == kitid)!.FirstOrDefault().CutoffTime;
                if (cutOffTime!.Value.TimeOfDay > DateTime.Now.TimeOfDay)
                {
                    return DateOnly.FromDateTime(today);
                }
            }
            return DateOnly.FromDateTime(today.AddDays(1));
        }
        private class LabelTemplate
        {
            public float X { get; set; }
            public float Y { get; set; }
            public float Width { get; set; }
            public float Height { get; set; }
        }

        private static List<LabelTemplate> GetLabelTemplates()
        {
            return new List<LabelTemplate>
            {
                new LabelTemplate { X = 21.36f, Y = 25.68f, Width = 180f, Height = 131.76f },
                new LabelTemplate { X = 207.60f, Y = 25.68f, Width = 180f, Height = 131.76f },
                new LabelTemplate { X = 396.08f, Y = 25.68f, Width = 180f, Height = 131.76f },
                new LabelTemplate { X = 21.36f, Y = 157.44f, Width = 180f, Height = 131.76f },
            };
        }

        public async Task GenerateExceptionPreview()
        {
            bool hasWrittenLabel = false;
            string today = DateTime.Today.DayOfWeek.ToString();

            if (exceptionsDetailsList.Count <= 0 && mealTypesList.Count <= 0)
                return;
            var regularFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, iTextSharp.text.Font.NORMAL);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, iTextSharp.text.Font.BOLD);

            using var ms = new MemoryStream();
            var doc = new Document(PageSize.A4, 0, 0, 0, 0);
            var writer = PdfWriter.GetInstance(doc, ms);
            doc.Open();

            PdfContentByte cb = writer.DirectContent;
            var labelTemplates = GetLabelTemplates();
            int labelsPerPage = labelTemplates.Count;

            int labelIndex = 0;

            for (int i = 0; i < exceptionsDetailsList.Count; i++)
            {
                var item = exceptionsDetailsList[i];

                // Resolve meal name
                var category = item.ExceptionItemDto.ExceptionItem.MealCategory;
                var mealTypeId = item.ExceptionItemDto.ExceptionItem.MealTypeId;

                var match = mealTypesList.FirstOrDefault(m => m.MealCategory == category && m.MealId == mealTypeId && m.IsSpl == true);
                if (match == null)
                    continue;
                hasWrittenLabel = true;
                string mealN = match.MealName;

                // e.g., "Wednesday"
                var valueProp = item.ExceptionItemDto.ExceptionItem;
                var prop = valueProp.GetType().GetProperty(today);
                int? todayValue = prop != null ? (int?)prop.GetValue(valueProp) as int? : null;

                // Example access – adjust based on your model

                var pos = labelTemplates[labelIndex];
                float WALKERx = pos.X;
                float labelWidth = pos.Width;
                float labelHeight = pos.Height;
                float labelTopY = doc.PageSize.Height - pos.Y;

                // ✅ Draw full label box
                cb.SetLineWidth(0.8f);
                cb.Rectangle(WALKERx, labelTopY - labelHeight, labelWidth, labelHeight);
                cb.Stroke();

                float y = labelTopY - (labelHeight * 0.1f);

                // Date box
                string dateText = DateTime.Now.ToString("dd MMMM yy, dddd");
                float textWidth = boldFont.BaseFont.GetWidthPoint(dateText, 10f);
                float textHeight = boldFont.BaseFont.GetAscentPoint(dateText, 10f) - boldFont.BaseFont.GetDescentPoint(dateText, 10f);
                float paddingX = 0.5f * 2.83465f;
                float paddingY = 0.3f * 2.83465f;
                float dateBorderWidth = textWidth + paddingX * 2;
                float dateBorderHeight = textHeight + paddingY * 2;
                float dateX = WALKERx + labelWidth - dateBorderWidth - 2.83465f - 1f;
                float dateY = y - dateBorderHeight - 2.83465f * 1.5f;

                cb.SetLineWidth(0.8f);
                cb.Rectangle(dateX, dateY, dateBorderWidth, dateBorderHeight);
                cb.Stroke();

                cb.BeginText();
                cb.SetFontAndSize(boldFont.BaseFont, 10f);
                cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, dateText, dateX + dateBorderWidth - paddingX, dateY + paddingY, 0);
                cb.EndText();

                cb.SetFontAndSize(regularFont.BaseFont, 10f);
                float textX = WALKERx + 2.83465f * 2.5f;
                float textY = dateY - 2.83465f;

                void DrawLine(string text, bool bold = false)
                {
                    if (!string.IsNullOrWhiteSpace(text) && textY > (labelTopY - labelHeight) + 2.83465f * 2f)
                    {
                        var font = bold ? boldFont : regularFont;
                        var column = new ColumnText(cb);
                        column.SetSimpleColumn(textX, (labelTopY - labelHeight) + 2.83465f * 2f, WALKERx + labelWidth - 2.83465f * 2.5f, textY);
                        column.SetLeading(0, 1.0f);
                        column.SetText(new Phrase(text, font));
                        column.Go();
                        textY = column.YLine;
                    }
                }

                DrawLine(kitchenRouteData?.RouteName ?? "", bold: false);
                DrawLine(clientData?.FirstName + " " + clientData?.LastName ?? "", bold: false);
                DrawLine($"{todayValue} {item.ExceptionItemDto.ExceptionItem.MealCategory} {mealN}");
                foreach (var x in item.SelectedSpecialInsListData)
                {
                    DrawLine($"{x.Name}");
                }

                if (!string.IsNullOrEmpty(item.ExceptionItemDto.ExceptionItem.Details))
                {
                    DrawLine($"{item.ExceptionItemDto.ExceptionItem.Details}");
                }

                labelIndex++;

                // ✅ Start a new page after last label on page
                if (labelIndex >= labelsPerPage)
                {
                    doc.NewPage();
                    labelIndex = 0;
                }
            }
            if (!hasWrittenLabel)
            {
                // Add an invisible 1pt line to make the PDF valid
                var dc = writer.DirectContent;
                dc.SetLineWidth(0.01f);
                dc.MoveTo(0, 0);
                dc.LineTo(0.01f, 0.01f);
                dc.Stroke();
            }
            doc.Close();
            var pdfBytes = ms.ToArray();
            string fileName = $"labels_preview.pdf";

            try
            {
                await TriggerJS.InvokeVoidAsync("FileUtil.downloadByteArray", pdfBytes, fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Download error: {ex.Message}");
            }
        }


        #region Credit Meal

        protected bool CreditMealDivShow = false;

        protected void ChangeCreditMealDivValues(string orderId)
        {
            CreditMealDivShow = !CreditMealDivShow;
            var meal = mealHistoryList.FirstOrDefault(md => md.OrderId == orderId);
            if (meal != null)
            {
                if (meal.CreditMealCreatedOn == null)
                {
                    meal.CreditMealRemarkDetails = "";
                }
                meal.IsCreditMealOpened = !meal.IsCreditMealOpened;
                meal.IsEditModeActive = false;
            }
        }

        protected async Task SaveCreditMeal(MealHistoryResponseDto obj)
        {
            try
            {
                int mealCreditCount = 0;
                if (string.IsNullOrEmpty(obj.CreditMealRemarkDetails))
                {
                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.EnterCreditMeal.GetDescription()));
                    return;
                }
                else
                {
                    var remark = obj.CreditMealRemarkDetails!;
                    var match = Regex.Match(remark, @"x(\d{3})\sCredited");
                    if (match.Success)
                    {
                        mealCreditCount = int.Parse(match.Groups[1].Value);
                    }
                    else
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.EnterValidCreditMealRemarkValue.GetDescription()));
                        return;
                    }
                }
                LoadingService.ShowLoader();

                MealHistoryCreditMealDto requestData = new()
                {
                    OrderId = obj.OrderId!,
                    ClientId = clientId,
                    CreditMealRemarkDetails = obj.CreditMealRemarkDetails!,
                    MealCreditCount = mealCreditCount,
                    IsCreditFlag = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = UserIdFromSession,
                    CreditedDate = DateOnly.FromDateTime(DateTime.Now)
                };

                var response = await clientInfoApi.AddCreditMeal(requestData);
                if (response.Success)
                {
                    string successMessage = ToastMessagesList.CreditMealAdded.GetDescription();
                    await InvokeAsync(() =>
                    {
                        TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                    });
                    await LoadMealData();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving call logs.");
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }

        #endregion

    }
}
