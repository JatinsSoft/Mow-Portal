using static MealsOnWheels.SPA.Components.Pages.Reports.TrayList.TrayListBase;

namespace MealsOnWheels.SPA.Components.Models.Reports
{
    public class ReportDto
    {
        public long? KitchenId { get; set; }
        public DateTime? Type { get; set; }
        public DateTime? FromDate { get; set; } = null!;
        public DateTime? ToDate { get; set; } = null!;
        public string? ToEmailAddress { get; set; }
    }

    public class ReportTrayListDto
    {
        public long? KitchenId { get; set; }
        public int Type { get; set; }
        public DateTime? FromDate { get; set; } = null!;
        public DateTime? ToDate { get; set; } = null!;
        public string? ToEmailAddress { get; set; }
    }
}
