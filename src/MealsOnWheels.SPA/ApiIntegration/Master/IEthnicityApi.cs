using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IEthnicityApi
    {
        [Get("/api/Ethnicity/getethnicity")]
        Task<ServiceOperationResult<List<EthnicityResponseDto>>> GetEthnicityList();

        [Post("/api/Ethnicity/getethnicitylistwithfilter")]
        Task<ServiceOperationPaginatedResult<List<EthnicityResponseDto>, PaginationInformation>> EthnicityListWithFilter(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/Ethnicity/addethnicity")]
        Task<ServiceOperationResult<long>> CreateOrUpdateEthnicity(EthnicityRequestDto request);

        [Post("/api/Ethnicity/getethnicitydetailbyid")]
        Task<ServiceOperationResult<EthnicityResponseDto>> EthnicityDetailById(RequestIdModel request);

        [Post("/api/Ethnicity/deleteethnicity")]
        Task<ServiceOperationResult<bool>> DeleteEthnicity(RequestIdModel request);
    }
}
