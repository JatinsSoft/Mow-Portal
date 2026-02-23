using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;


namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IDhbApi
    {
        [Get("/api/Dhb/getdhb")]
        Task<ServiceOperationResult<List<DhbResponse>>> GetDhbData();   

        [Post("/api/Dhb/getdhblistwithfilter")]
        Task<ServiceOperationPaginatedResult<List<DhbResponse>, PaginationInformation>> GetDhbListWithFilter(SearchPaginationRequest searchPaginationRequest);
        
        [Post("/api/Dhb/adddhb")]
        Task<ServiceOperationResult<long>> CreateOrUpdateDhb(DhbDto request);

        [Post("/api/Dhb/getdhbdetailsbyid")]
        Task<ServiceOperationResult<DhbResponse>> DhbDetailsById(RequestIdModel request);
        [Post("/api/Dhb/deactivatedhb")]
        Task<ServiceOperationResult<bool>> DeactivateDhb(RequestIdModel request); 

        [Get("/api/Dhb/getmaxdhbid")]
        Task<ServiceOperationResult<long>> GetMaxDhbDd();

    }
}
