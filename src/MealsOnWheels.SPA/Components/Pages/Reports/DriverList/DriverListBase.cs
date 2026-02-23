
using DocumentFormat.OpenXml.Spreadsheet;
using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.ApiIntegration.Report;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Reports;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;



namespace MealsOnWheels.SPA.Components.Pages.Reports.DriverList
{
    public class DriverListBase : CommonComponentBase
    {
        protected string pageTitle = "Driver Report";

        [Inject] protected ILogger<DriverListBase> logger { get; set; } = null!;
        [Inject] protected IReportApi reportApi { get; set; } = null!;
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        [Inject] protected IJSRuntime JS { get; set; } = null!;
        protected DateTime startDate = DateTime.Today;
        protected DateTime endDate = DateTime.Today;
        protected DateOnly StartDateOnly
        {
            get => DateOnly.FromDateTime(startDate);
            set => startDate = value.ToDateTime(TimeOnly.MinValue);
        }
        protected DateOnly EndDateOnly
        {
            get => DateOnly.FromDateTime(endDate);
            set => endDate = value.ToDateTime(TimeOnly.MinValue);
        }
        protected CustomDialog? confirmReportDialog;
        protected string? confirmMessage = "";
        protected string? confirmTitle = "Information";
        protected string validationMessage = "";
        protected KitchenData kitchenData = new();
        protected List<KitchenData> itemKitchen = new();
        protected bool isDataLoading = false;
        protected bool isActive = false;
        protected CustomDialog? confirmDialogRef;
        protected long? selectedkitchenId;
        protected DriverListDate selectedReportType = DriverListDate.NA;
        protected DateOnly customDate = DateOnly.FromDateTime(DateTime.Now);
        private DotNetObjectReference<DriverListBase>? objRef;

        [Parameter] public EventCallback<(DateTime? Start, DateTime? End)> OnRangeSelected { get; set; }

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
                    objRef = DotNetObjectReference.Create(this);

                    LoadingService.HideLoader();
                    await LoadKitchenData();
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in {Component} | Exception: {Exception} | UserEmail: {Email}", nameof(DriverListDate), MethodHelper.FormatException(exception), "userEmail");
                }
                finally
                {
                    LoadingService.HideLoader();
                }
            }
        }

        [JSInvokable]
        public async Task OnDateRangeChanged(string range)
        {
            if (!string.IsNullOrWhiteSpace(range) && range.IndexOf("to", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                var parts = range.Split(new[] { "to" }, 2, StringSplitOptions.TrimEntries);
                if (parts.Length == 2 &&
                    DateTime.TryParse(parts[0], System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var parsedStart) &&
                    DateTime.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var end))
                {
                    await OnRangeSelected.InvokeAsync((parsedStart, end));
                    return;
                }
            }
            await OnRangeSelected.InvokeAsync((null, null));
        }

        public async Task GeneratePdf()
        {
            await TriggerJS.InvokeVoidAsync("generatePDF");
        }

        private async Task LoadKitchenData()
        {
            try
            {
                var result = await kitchenApi.GetKitchenDetailsforReport();
                if (result.Success && result.Payload != null)
                {
                    itemKitchen = result.Payload
                    .Where(k => !string.IsNullOrWhiteSpace(k.KitName) && !k.KitName.Equals("All", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading kitchen data.");
            }

            StateHasChanged();
        }

        protected void OnChangedKitchen(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var selectedKitchen = itemKitchen.FirstOrDefault(x => x.Id == selectedId);
                kitchenData.KitName = selectedKitchen?.KitName ?? string.Empty;
                kitchenData.Id = selectedKitchen?.KitId ?? 0;
                selectedkitchenId = selectedKitchen?.KitId ?? 0;
            }
        }



        protected async Task GenerateReport()
        {
            isDataLoading = true;
            LoadingService.ShowLoader();
            StateHasChanged();

            try
            {

                if (selectedReportType == DriverListDate.NA)
                {
                    confirmTitle = "Error";
                    confirmMessage = CommonEnums.FilterMessage.TypeValidation.GetDescription();
                    confirmReportDialog!.Show();
                    return;
                }

               
                switch (selectedReportType)
                {
                    case DriverListDate.Today:
                        startDate = DateTime.Today;
                        endDate = DateTime.Today;
                        break;
                    case DriverListDate.Tomorrow:
                        startDate = DateTime.Today.AddDays(1);
                        endDate = DateTime.Today.AddDays(1);
                        break;
                    case DriverListDate.Custom:
                        int workingDays = CountWeekdaysBetween(startDate, endDate);
                        if (workingDays > 5)
                        {
                            confirmTitle = "Error";
                            confirmMessage = CommonEnums.FilterMessage.DateRangeExceed.GetDescription();
                            confirmReportDialog!.Show();
                            return;
                        }
                        if (startDate < DateTime.Today || endDate < DateTime.Today)
                        {
                            confirmTitle = "Error";
                            confirmMessage = $"{CommonEnums.FilterMessage.CurrentDateValidation.GetDescription()} {DateTime.Today:yyyy-MM-dd}";
                            confirmReportDialog!.Show();
                            return;
                        }
                        break;
                }

                if (kitchenData == null || kitchenData.Id == 0)
                {
                    confirmTitle = "Error";
                    confirmMessage = CommonEnums.FilterMessage.KitchenValidation.GetDescription();
                    confirmReportDialog!.Show();
                    return;
                }
                if (startDate > endDate)
                {
                    confirmTitle = "Error";
                    confirmMessage = CommonEnums.FilterMessage.DateCheck.GetDescription();
                    confirmReportDialog!.Show();
                    return;
                }

                var result = await reportApi.DriverList(new ReportDto
                {
                    KitchenId = selectedkitchenId,
                    FromDate = startDate,
                    ToDate = endDate,
                  
                });

                if (result != null && result.Payload?.Length > 0)
                {
                    string fileName = selectedReportType == DriverListDate.Custom
                ? $"drivers_list_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.pdf"
                : $"drivers_list_{startDate:yyyy-MM-dd}.pdf";
                    await TriggerJS.InvokeVoidAsync("FileUtil.downloadByteArray", result.Payload, fileName);

                    confirmTitle = "Success";
                    confirmMessage = CommonEnums.FilterMessage.Report.GetDescription();
                    confirmReportDialog!.Show();
                }
                else
                {
                    confirmTitle = "Information";
                    confirmMessage = CommonEnums.FilterMessage.NoReport.GetDescription();
                    confirmReportDialog!.Show();
                }
            }
            catch (Exception ex)
            {

                confirmTitle = "Information";
                confirmMessage = CommonEnums.FilterMessage.NoReport.GetDescription();
                confirmReportDialog!.Show();
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }
        protected int CountWeekdaysBetween(DateTime start, DateTime end)
        {
            int count = 0;
            for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    count++;
                }
            }
            return count;
        }


        public enum DriverListDate
        {
            NA,
            Today,
            Tomorrow,
            Custom
        }
    }
}


public class EmailDto
{
    public string Email { get; set; }
}

