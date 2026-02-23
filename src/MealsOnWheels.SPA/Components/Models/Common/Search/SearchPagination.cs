using MealsOnWheels.SPA.Components.Models.Common.Pagination;

namespace MealsOnWheels.SPA.Components.Models.Common.Search
{
    public class SearchPagination
    {
        public List<SearchParameter>? SearchParameterDto { get; set; }
        public PaginationRequest? PaginationRequestDto { get; set; }
        public string? Search { get; set; }
    }
}
