namespace MealsOnWheels.SPA.Components.Models.Common.Pagination
{
    public class PaginationRequest
    {
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? SortByColumns { get; set; }
    }
}
