using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IDriverAssociationApi
    {
        [Get("/api/DriverAssociation/DriverAssociationList")]
        Task<ServiceOperationResult<List<DriverAssociationResponseDto>>> GetDriverAssociationList();

        [Post("/api/DriverAssociation/DriverAssociationListWithFilter")]
        Task<ServiceOperationPaginatedResult<List<DriverAssociationResponseDto>, PaginationInformation>> GetDriverAssociationLIstWithFilter(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/DriverAssociation/CreateOrUpdateDriverAssociation")]
        Task<ServiceOperationResult<long>> CreateOrUpdateDriverAssociation(DriverAssociationRequestDto request);

        [Post("/api/DriverAssociation/DriverAssociationDetailsById")]
        Task<ServiceOperationResult<DriverAssociationResponseDto>> DriverAssociationDetailsById(RequestIdModel request);
        [Post("/api/DriverAssociation/DeactivateDriverAssociation")]
        Task<ServiceOperationResult<bool>> DeactivateDriverAssociation(RequestIdModel request);
    }
}
