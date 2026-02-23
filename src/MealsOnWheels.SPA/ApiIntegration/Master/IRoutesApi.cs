using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IRoutesApi
    {
        [Get("/api/Routes/RoutesList")]
        Task<ServiceOperationResult<List<KitchenNameData>>> GetRouteData();

        [Post("/api/Routes/RoutesListWithFilter")]
        Task<ServiceOperationPaginatedResult<List<RoutesResponseDto>, PaginationInformation>> GetRouteListWithFilter(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/Routes/CreateOrUpdateRoutes")]
        Task<ServiceOperationResult<long>> CreateOrUpdateRoute(RoutesDto request);

        [Post("/api/Routes/RoutesDetailsById")]
        Task<ServiceOperationResult<RoutesDto>> RouteDetailsById(RequestIdModel request);
        [Post("/api/Routes/deactivateroute")]
        Task<ServiceOperationResult<bool>> DeactivateRoute(RequestIdModel request);


        [Get("/api/DriverAssociation/DriverAssociationList")]
        Task<ServiceOperationResult<List<DriverAssociationResponseDto>>> GetDriverAssociationList();


    }
}
