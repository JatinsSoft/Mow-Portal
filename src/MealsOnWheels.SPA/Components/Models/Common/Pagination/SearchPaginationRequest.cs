namespace MealsOnWheels.SPA.Components.Models.Common.Pagination
{
    public class SearchPaginationRequest
    {
        public List<SearchParameter>? SearchParameterDto { get; set; }
        public PaginationRequest? PaginationRequestDto { get; set; }
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
        public string? SearchByEntity { get; set; }
        public string? SortByColumns { get; set; }
        public string? StartDate { get; set; } = null;
        public string? EndDate { get; set; } = null;
        public long CreatedBy { get; set; }

    }
}
