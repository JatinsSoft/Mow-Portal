using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface ICityApi
    {

        [Post("/api/City/CityListWithFilter")]
        Task<ServiceOperationPaginatedResult<List<CityResponseDto>, PaginationInformation>> GetCityListWithFilter(SearchPaginationRequest searchPaginationRequest);
       
        [Post("/api/City/CreateOrUpdateCity")]
        Task<ServiceOperationResult<long>> CreateOrUpdateCity(CityRequestDto request);

        [Post("/api/City/CityDetailById")]
        Task<ServiceOperationResult<CityResponseDto>> CityDetailsById(RequestIdModel request);
        [Post("/api/City/DeleteCity")]
        Task<ServiceOperationResult<bool>> DeactivateCity(RequestIdModel request);
        
        [Get("/api/City/CityList")]
        Task<ServiceOperationResult<List<CityResponseDto>>> GetCityList();

       

    }
}
