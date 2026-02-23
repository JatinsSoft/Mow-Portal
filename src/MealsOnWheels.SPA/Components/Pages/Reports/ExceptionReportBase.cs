using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.ApiIntegration.Report;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.Components.Pages.Client.BaseClass;
using MealsOnWheels.SPA.Components.Pages.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Text.Json;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Reports
{

    public class ExceptionReportBase : CommonComponentBase
    {
        [Inject] protected ILogger<AddClientBase> logger { get; set; } = null!;

        protected List<KitchenData> itemKitchen = new();
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        [Inject] protected IReportApi reportApi { get; set; } = null!;
        protected KitchenData kitchenData = new();

        protected DateOnly? exceptionSelectedDate;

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
                kitchenData.Id = owner?.KitId ?? 0;
                kitchenData.KitName = owner?.KitName ?? string.Empty;
                kitchenData.CutoffTime = owner?.CutoffTime ?? new DateTime();
            }
        }

        private async Task LoadKitchenData()
        {
            try
            {
                itemKitchen.Clear();
                var result = await kitchenApi.GetKitchens();
                if (result.Success && result.Payload != null)
                {
                    itemKitchen = result.Payload.Where(x => x.KitName!.ToLower().Trim().CompareTo("all") != 0).ToList();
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

        protected async Task GetKitchenExceptionData(int value)
        {
            try
            {
                if (!ValidateInput()) return;

                string userEmail = await GetUserEmailIfRequired(value);

                LoadingService.ShowLoader();

                var request = new Models.Common.RequestIdModel
                {
                    Id = kitchenData!.Id,
                    MailSend = value,
                    UserEmail = userEmail,
                    StartDate = exceptionSelectedDate!.Value.ToString(DateFormats.YyyyMmDd.GetDescription()),
                    
                };

                var result = await reportApi.GetExceptionReport(request);
                if (result.Success && result.Payload != null)
                {
                    await HandleReportResult(value, result.Payload, userEmail);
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

        private bool ValidateInput()
        {
            if (kitchenData == null || kitchenData.KitId == 0)
            {
                ShowConfirmDialog("Error", "Select Kitchen First");
                return false;
            }
            if(kitchenData!.CutoffTime.Value.TimeOfDay >= DateTime.Now.TimeOfDay && exceptionSelectedDate == DateOnly.FromDateTime(DateTime.Today))
            {
                string cutoffDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                ShowConfirmDialog("Error", $"Date should be less than or equal to {cutoffDate}");
                return false;
            }

            if (exceptionSelectedDate == null)
            {
                ShowConfirmDialog("Error", "Please select a date");
                return false;
            }

            if (exceptionSelectedDate.Value.ToDateTime(TimeOnly.MinValue) > DateTime.Now)
            {
               string formattedDate = DateTime.Now.ToString("yyyy-MM-dd");
                ShowConfirmDialog("Error", $"Date should be less than or equal to {formattedDate}");
                return false;
            }

            return true;
        }

        private void ShowConfirmDialog(string title, string message)
        {
            confirmTitle = title;
            confirmMessage = message;
            confirmReportDialog?.Show();
        }

        private async Task<string> GetUserEmailIfRequired(int value)
        {
            if (value != 1) return "";

            var data = SessionServiceObj.GetSessionValue("UserData");
            if (string.IsNullOrEmpty(data)) return "";

            var person = JsonSerializer.Deserialize<UserResponseData>(data);
            return person?.Email ?? "";
        }

        private async Task HandleReportResult(int value, byte[] payload, string userEmail)
        {
            if (value == 1)
            {
                confirmMessage = $"Reports sent to {userEmail} successfully";
            }
            else
            {
                string formattedDate = exceptionSelectedDate!.Value.ToString(DateFormats.YyyyMmDd.GetDescription());
                string fileName = $"Exception_Report_{formattedDate}.csv";
                await TriggerJS.InvokeVoidAsync("FileUtil.saveAsFile", fileName, Convert.ToBase64String(payload));
                logger.LogInformation("File downloaded successfully: {FileName}", fileName);
                confirmMessage = "Reports downloaded successfully!";
            }

            confirmTitle = "Information";
            confirmReportDialog?.Show();
        }

        protected async Task OnDateChange(ChangeEventArgs e)
        {
            Console.WriteLine("Text");
            if (e.Value != null && DateOnly.TryParse(e.Value.ToString(), out var date))
            {
                exceptionSelectedDate = date;
                // Call your report logic here  
            }
            else
            {

                exceptionSelectedDate = null;
                // Handle the case when the date is not valid
            }
        }

    }
}
