using BlazorBootstrap;
using DocumentFormat.OpenXml.Spreadsheet;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MealsOnWheels.SPA.ApiIntegration.Master;
using MealsOnWheels.SPA.ApiIntegration.Report;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Reports;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;


namespace MealsOnWheels.SPA.Components.Pages.Reports.TrayList
{
    public class TrayListBase : CommonComponentBase
    {
        protected string pageTitle = "Tray List Report";
        [Inject] protected ILogger<TrayListBase> logger { get; set; } = null!;
        [Inject] protected IReportApi reportApi { get; set; } = null!;
        [Inject] protected IkitchenApi kitchenApi { get; set; } = null!;
        [Inject] protected IJSRuntime JS { get; set; } = null!;
        protected DateTime? startDate = null;
        protected DateTime? endDate = null;
        protected DateTime? selectedDate = DateTime.Today;
        // Backing property for DateOnly binding
        protected DateOnly? StartDateOnly
        {
            get => startDate.HasValue ? DateOnly.FromDateTime(startDate.Value) : null;
            set
            {
                if (startDate != value?.ToDateTime(TimeOnly.MinValue))
                {
                    startDate = value.HasValue ? value.Value.ToDateTime(TimeOnly.MinValue) : null;
                    StateHasChanged();
                }
            }
        }

        protected DateOnly? EndDateOnly
        {
            get => endDate.HasValue ? DateOnly.FromDateTime(endDate.Value) : null;
            set => endDate = value?.ToDateTime(TimeOnly.MinValue);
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
        protected TrayListDate selectedReportType;
        private DotNetObjectReference<TrayListBase>? objRef;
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
                    logger.LogError(exception, "Error Occurred in {Component} | Exception: {Exception} | UserEmail: {Email}", nameof(TrayListDate), MethodHelper.FormatException(exception), "userEmail");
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
            if (!string.IsNullOrWhiteSpace(range) && range.Contains("to"))
            {
                var parts = range.Split("to");
                if (DateTime.TryParse(parts[0].Trim(), out var start) &&
                    DateTime.TryParse(parts[1].Trim(), out var end))
                {
                    await OnRangeSelected.InvokeAsync((start, end));
                }
            }
            else
            {
                await OnRangeSelected.InvokeAsync((null, null));
            }
        }

        public void Dispose()
        {
            objRef?.Dispose();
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
        public static byte[] MergePdfList(List<byte[]> pdfByteArrays)
        {
            if (pdfByteArrays == null || pdfByteArrays.Count == 0)
                return [];

            // ✅ Optimization: Return the single PDF as-is
            if (pdfByteArrays.Count == 1)
            {
                var single = pdfByteArrays[0];
                if (IsValidPdf(single))
                    return single;
                throw new InvalidOperationException("Single PDF is invalid.");
            }

            using (var outputStream = new MemoryStream())
            {
                var document = new Document(PageSize.A4);
                var pdfCopy = new PdfCopy(document, outputStream);
                document.Open();

                var readers = new List<PdfReader>();
                int pageCount = 0;

                try
                {
                    foreach (var pdfBytes in pdfByteArrays)
                    {
                        if (pdfBytes == null || pdfBytes.Length < 100)
                            continue;

                        var reader = new PdfReader(pdfBytes);
                        readers.Add(reader);

                        for (int i = 1; i <= reader.NumberOfPages; i++)
                        {
                            var page = pdfCopy.GetImportedPage(reader, i);
                            pdfCopy.AddPage(page);
                            pageCount++;
                        }
                    }

                    if (pageCount == 0)
                        throw new InvalidOperationException("No pages added during merge.");

                    document.Close();
                    return outputStream.ToArray();
                }
                finally
                {
                    foreach (var reader in readers)
                        reader.Close();
                }
            }
        }

        private static bool IsValidPdf(byte[] pdfBytes)
        {
            try
            {
                using var reader = new PdfReader(pdfBytes);
                return reader.NumberOfPages > 0;
            }
            catch
            {
                return false;
            }
        }

        protected async Task GenerateReport()
        {
            string fileName = "";
            string errorMessage = "";
            isDataLoading = true;
            LoadingService.ShowLoader(); 
            StateHasChanged();

            try
            {
                if (selectedReportType == TrayListDate.NA)
                {
                    confirmTitle = "Error";
                    confirmMessage = CommonEnums.FilterMessage.TypeValidation.GetDescription();
                    confirmReportDialog!.Show();
                    return;
                }

                switch (selectedReportType)
                {
                    case TrayListDate.Today:
                        startDate = DateTime.Today;
                        endDate = DateTime.Today;
                        fileName = $"tray_list_{startDate:yyyy-MM-dd}.pdf";
                        break;
                    case TrayListDate.Tomorrow:
                        startDate = DateTime.Today.AddDays(1);
                        endDate = DateTime.Today.AddDays(1);
                        fileName = $"tray_list_{startDate:yyyy-MM-dd}.pdf";
                        break;
                    case TrayListDate.Month:
                        var selectedYear = startDate!.Value.Year;
                        var selectedMonth = startDate!.Value.Month;
                        var currentYear = DateTime.Now.Year;
                        var currentMonth = DateTime.Now.Month;
                        startDate = new DateTime(selectedYear, selectedMonth, 1);
                        int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);
                        endDate = new DateTime(selectedYear, selectedMonth, daysInMonth);

                        if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                        {
                            confirmTitle = "Error";
                            confirmMessage = $"{CommonEnums.FilterMessage.MonthExceedValidation.GetDescription()} {DateTime.Today:yyyy-MM}";
                            confirmReportDialog!.Show();
                            return;
                        }

                        fileName = $"tray_list_{startDate:yyyy-MM}.pdf";
                        break;
                    case TrayListDate.Custom:
                        int workingDays = CountWeekdaysBetween(startDate!.Value, endDate!.Value);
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

                        fileName = $"tray_list_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.pdf";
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

                if (StartDateOnly == null || EndDateOnly == null)
                {
                    confirmTitle = "Error";
                    confirmMessage = "Please select both start and end dates.";
                    confirmReportDialog!.Show();
                    return;
                }

                if (endDate == DateTime.MinValue || endDate == null)
                {
                    confirmTitle = "Error";
                    confirmMessage = CommonEnums.FilterMessage.EndValidation.GetDescription();
                    confirmReportDialog!.Show();
                    return;
                }

                var param  = new ReportTrayListDto
                {
                    KitchenId = selectedkitchenId,
                    FromDate = startDate,
                    ToDate = endDate,
                    Type = (int)selectedReportType
                };
                var result = await reportApi.TrayList(param);
                var mergedArray = MergePdfList(result?.Payload);
                if (mergedArray != null && mergedArray?.Length > 0)
                {

                    await TriggerJS.InvokeVoidAsync("FileUtil.downloadByteArray", mergedArray, fileName);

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
                confirmTitle = "Error";
                confirmMessage = CommonEnums.FilterMessage.ErrorReport.GetDescription();
                confirmReportDialog!.Show();
            }
            finally
            {
                isDataLoading = false;
                LoadingService.HideLoader();
                StateHasChanged();
            }
        }

       
        protected void OnEndDateOnlyChanged(DateOnly? newValue)
        {
            EndDateOnly = newValue;

            // Optional: React to clear/reset
            if (newValue == null)
            {
                Console.WriteLine("Date was cleared.");
                // Do something, like reset other fields
            }
            else
            {
                Console.WriteLine($"New date selected: {newValue.Value:yyyy-MM-dd}");
            }

            StateHasChanged(); // Ensure UI reflects changes if needed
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



        public enum TrayListDate
        {
            NA,
            Today,
            Tomorrow,
            Month,
            Custom
        }
    }

    public class EmailDto
    {
        public string Email { get; set; }
    }
}
