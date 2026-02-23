using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.ApiIntegration.Report;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.Components.Pages.Client.BaseClass;
using MealsOnWheels.SPA.Components.Pages.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Text.Json;

namespace MealsOnWheels.SPA.Components.Pages.Reports
{
    public class ClientReportBase : CommonComponentBase
    {
        [Inject] protected ILogger<AddClientBase> logger { get; set; } = null!;

        protected List<KitchenData> itemKitchen = new();
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        [Inject] protected IReportApi reportApi { get; set; } = null!;
        protected KitchenData kitchenData = new();
        protected CustomDialog? confirmReportDialog;
        protected string? confirmMessage = "";
        protected string? confirmTitle = "Information";


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await base.OnAfterRenderAsync(firstRender);
                await LoadKitchenData();
            }
        }
        protected void OnChangedKitchen(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = itemKitchen.Find(x => x.Id == selectedId);
                kitchenData.Id = owner?.Id ?? 0;
                kitchenData.KitName = owner?.KitName ?? string.Empty;
            }
        }

        private async Task LoadKitchenData()
        {
            try
            {
                var result = await kitchenApi.GetKitchens(); 
                if (result.Success && result.Payload != null)
                {
                    itemKitchen = result.Payload;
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
        
        
protected async Task GetKitchenClientData(int value)
        {
            try
            {
                confirmMessage = "";
                confirmTitle = "Information";
                string userEmail = "";
                if (kitchenData == null || kitchenData.Id == 0)
                {
                    confirmTitle = "Error";
                    confirmMessage = "Select Kitchen First";
                    confirmReportDialog!.Show();
                    return;
                }
                if (value == 1)
                {
                    var data = SessionServiceObj.GetSessionValue("UserData");
                    if (!string.IsNullOrEmpty(data))
                    {
                        UserResponseData? person = JsonSerializer.Deserialize<UserResponseData>(data);
                        if (person != null)
                        {
                            userEmail = person.Email ?? "";
                        }
                    }
                }
                LoadingService.ShowLoader();
                var request = new Models.Common.RequestIdModel()
                {
                    Id = kitchenData!.KitName!.ToLower().Trim().CompareTo("all") == 0 ? 0 : kitchenData.Id,
                    MailSend = value,
                    UserEmail = userEmail
                };
                var result = await reportApi.GetClientReport(request);
                if (result.Success && result.Payload != null)
                {
                    if (value == 1)
                    {
                        confirmMessage = $"Reports sent to {userEmail} successfully!";
                    }
                    else
                    {
                        string fileName = $"Client_List_{kitchenData.KitName}.csv";
                        await TriggerJS.InvokeVoidAsync("FileUtil.saveAsFile", fileName, Convert.ToBase64String(result.Payload));
                        logger.LogInformation("File downloaded successfully: {FileName}", fileName);
                        confirmMessage = "Reports downloaded successfully!";
                    }
                    confirmReportDialog!.Show();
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
    }
}
