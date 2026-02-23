namespace MealsOnWheels.SPA.Components.Models.Reports.Client
{
    public class ExceptionReportDto
    {
        public long ?ClientId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string KitchenName { get; set; }
        public string RouteName { get; set; }
        public string ChangeType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string MealCategory { get; set; }
        public string MealName { get; set; }
        public string Quantity { get; set; }="";
        public string Spl_inst_name { get; set; } = "";
        public string Details { get; set; } = "";
    }
}
