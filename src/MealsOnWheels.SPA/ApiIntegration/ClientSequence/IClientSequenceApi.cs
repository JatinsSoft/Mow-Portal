using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.ClientSequence
{
    public interface IClientSequenceApi
    {
        [Get("/api/ClientSequence/ClientSequence")]
        Task<ServiceOperationResult<List<ClientSequenceResponseDto>>> GetEditClientSequenceData();

        [Post("/api/ClientSequence/searchClientsequence")]
        Task<ServiceOperationPaginatedResult<List<ClientSequenceResponseDto>, PaginationInformation>> GetEditClientSequenceListWithFilter(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/ClientSequence/UpdateClientSequence")]
        Task<ServiceOperationResult<long>> UpdateClientSequence(ClientDetailRequestDto request);

        [Post("/api/ClientSequence/ClientSequenceDetailsById")]
        Task<ServiceOperationResult<ClientSequenceResponseDto>> EditClientSequenceDetailsById(RequestIdModel request);

        [Post("/api/ClientSequence/RouteDetailsById")]
        Task<ServiceOperationResult<List<RoutesData>>> GetRoutesByKitchenId([Body] RequestIdModel data);



        [Post("/api/ClientSequence/ClientsByKitchenAndRoute")]
        Task<List<ClientSequenceResponseDto>> GetClientsByKitchenAndRoute([Body] RequestIdModel dto);




    }
}
