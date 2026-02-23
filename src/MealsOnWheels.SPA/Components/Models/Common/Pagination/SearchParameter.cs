namespace MealsOnWheels.SPA.Components.Models.Common.Pagination
{
    public class SearchParameter
    {
        public string? PropertyName { get; set; }
        public object? Value { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
