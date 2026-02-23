using BlazorBootstrap;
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
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Reports.LabelList
{
    public class LabelListBase : CommonComponentBase
    {
        protected string pageTitle = "Labels Report";

        [Inject] protected ILogger<LabelListBase> logger { get; set; } = null!;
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
        protected LabelListDate selectedReportType;
        protected DateOnly customDate = DateOnly.FromDateTime(DateTime.Now);
        private DotNetObjectReference<LabelListBase>? objRef;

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
                    logger.LogError(exception, "Error Occurred in {Component} | Exception: {Exception} | UserEmail: {Email}", nameof(LabelListDate), MethodHelper.FormatException(exception), "userEmail");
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
            string errorMessage = "";
            isDataLoading = true;
            LoadingService.ShowLoader();
            StateHasChanged();
            try
            {
                if (selectedReportType == LabelListDate.NA)
                {
                    confirmTitle = "Error";
                    confirmMessage = CommonEnums.FilterMessage.TypeValidation.GetDescription();
                    confirmReportDialog!.Show();
                    return;
                }

                switch (selectedReportType)
                {
                    case LabelListDate.Today:
                        startDate = DateTime.Today;
                        endDate = DateTime.Today;
                        break;
                    case LabelListDate.Tomorrow:
                        startDate = DateTime.Today.AddDays(1);
                        endDate = DateTime.Today.AddDays(1);
                        break;
                    case LabelListDate.Custom:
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

                if (startDate == DateTime.MinValue)
                {
                    errorMessage = CommonEnums.FilterMessage.StartValidation.GetDescription();
                }
                else if (endDate == DateTime.MinValue)
                {
                    errorMessage = CommonEnums.FilterMessage.EndValidation.GetDescription();
                }
                else
                {
                    var result = await reportApi.LabelList(new ReportDto
                    {
                        KitchenId = selectedkitchenId,
                        FromDate = startDate,
                        ToDate = endDate,

                    });

                    if (result != null && result.Payload?.Length > 0)
                    {
                      
                        string fileName = selectedReportType == LabelListDate.Custom
                         ? $"labels_list_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.pdf"
                         : $"labels_list_{startDate:yyyy-MM-dd}.pdf";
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
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    validationMessage = errorMessage;
                    confirmReportDialog!.Show();
                    return;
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

        public enum LabelListDate
        {
            NA,
            Today,
            Tomorrow,
            Custom
        }
    }
}
 