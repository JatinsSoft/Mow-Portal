namespace MealsOnWheels.SPA.Components.Models.Common.Search
{
    public class SearchParameter
    {
        public string PropertyName { get; set; } = string.Empty;
        public object? Value { get; set; }
        public object? FromDate { get; set; }
        public object? ToDate { get; set; }
    }
}
