using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.ApiIntegration.Master;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using MealsOnWheels.SPA.Services;

namespace MealsOnWheels.SPA.Components.Pages.Masters.Dhb.BaseClass
{
    public class AddDhbBase : CommonComponentBase
    {
        [Inject] protected ILogger<DhbBase> logger { get; set; } = null!;

        [Inject] protected IDhbApi dhbApi { get; set; } = null!;
        [Inject] protected ICityApi cityApi { get; set; } = null!; 
        [SupplyParameterFromForm] protected DhbDto dhbData { get; set; } = new DhbDto(){};
        [Inject] protected StateContainer<int> applicationStateContainer { get; set; } = null!;
        protected List<CityResponseDto> cityList { get; set; } = [];
        long applicationId; 
        protected bool dhbViewOnly = false;
        protected string actionButtonVisibleCss = "";
        protected string dhbStatusValue { get; set; } = "Inactive"; // Default to Inactive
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
                    await LoadCityData();
                    
                    LoadingService.ShowLoader();
                    dhbData.SystemOwner = UserIdFromSession;
                    SaveEditButton = Operation.Create;

                    DhbResponse? selectedDhbData = await entityTransferService.GetAsync<DhbResponse>();

                    if (selectedDhbData != null)
                    {
                        applicationId = selectedDhbData.Id;
                    }

                    if (ViewOnly != null)
                    {
                        dhbViewOnly = ViewOnly.Value == 1;
                    }
                    
                    if (dhbViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }
                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        await GetMaxDhbDd();
                    }
                    else
                    {
                        SaveEditButton = dhbViewOnly?Operation.View:Operation.Edit;
                        await GetApplicationDetail(applicationId);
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
        private async Task GetApplicationDetail(long id)
        {
            var data =    await dhbApi.DhbDetailsById(new Models.Common.RequestIdModel() { Id = id });
            if (data.Success)
            {
                var payload = data.Payload!;
                if (payload != null)
                {
                    DhbDto obj = new DhbDto()
                    {
                        Id = id,
                        DhbName = payload.DhbName,
                        CityId = payload.CityId,
                        EmailId = payload.EmailId,
                        PrimaryCno = payload.PrimaryCno,
                        AlternateCno = payload.AlternateCno,
                        Address = payload.Address,
                        Zipcode = payload.Zipcode,
                        Status = payload.Status,
                        CreatedDate = payload.CreatedDate,
                        SystemOwner = payload.SystemOwner,
                        DhbId = payload.DhbId!

                    };
                    dhbData = obj;
                }
            }
            LoadingService.HideLoader();
            StateHasChanged();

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
            catch (Exception ex){
                Console.Write(ex);
            }
            finally
            {
                StateHasChanged();
            }
        }
        

        protected async Task Save()
        {
           
            try
            {
                LoadingService.ShowLoader();
                   DhbDto requestData = dhbData;
                    var response = await dhbApi.CreateOrUpdateDhb(requestData);
                    if (response.Success)
                    {
                        if(response.Payload < 1 && response.Payload!=0)
                        {
                        string message = response.Payload == -1 ? response.SuccessMessage! : ToastMessagesList.DHBEmailExist.GetDescription();
                            await InvokeAsync(() =>
                               {
                                    TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, message));
                               });
                            return;
                        }
                    
                        string successMessage;
                        if (SaveEditButton == Operation.Create)
                        {
                            successMessage =  ToastMessagesList.DHBCreated.GetDescription();
                        }
                        else
                        {
                            successMessage =  ToastMessagesList.DHBUpdated.GetDescription();
                        }

                        await InvokeAsync(() =>
                         {
                             if (applicationId == 0)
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
                logger.LogError(ex, "Error Occurred while saving dhb details.");
            }
            finally
            {
                LoadingService.HideLoader();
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
                    dhbData.CityId = selectedId;
                }
            } else
            {
                dhbData.CityId = null; // Reset if no valid selection
            }
        }


        protected void GoBack()
        {
            // Navigates to the previous page
            Navigation.NavigateTo(PageRouteTo.Dhb.GetDescription());

        }
        protected void EditModeActive()
        {
            // Navigates to the previous page
            dhbViewOnly = false;
            SaveEditButton = Operation.Edit;
            actionButtonVisibleCss = "";
            StateHasChanged();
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

        private async Task GetMaxDhbDd()
        {
            var data = await dhbApi.GetMaxDhbDd();
            if (data.Success)
            {
                var maxId = data.Payload!;
                dhbData.DhbId = maxId + 1; 
            }
            LoadingService.HideLoader();
            StateHasChanged();

        }
        protected void FilterToEightDigits(ChangeEventArgs e)
        {
            var originalInput = e.Value?.ToString();
            if (string.IsNullOrEmpty(originalInput))
            {
                dhbData.Zipcode = string.Empty;
                StateHasChanged();
                return;
            }

            // Check if the last character is non-numeric
            if (!char.IsDigit(originalInput.Last()))
            {
                // Remove the last character
                originalInput = originalInput.Substring(0, originalInput.Length - 1);
                dhbData.Zipcode = "";
                StateHasChanged();
            }

            // Extract only numeric characters and limit to 8 digits
            var input = new string(originalInput.Where(char.IsDigit).ToArray());
            if (input.Length > 8)
                input = input.Substring(0, 8);

            dhbData.Zipcode = input;
            StateHasChanged();
        }
    }
}
