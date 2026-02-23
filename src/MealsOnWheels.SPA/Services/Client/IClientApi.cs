using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.Services.Client
{
    public interface IClientApi
    {

        [Post("/api/Client/CreateOrUpdateClient")]
        Task<ServiceOperationResult<long>> CreateOrUpdateClient(ClientDetailRequestDto request);

        [Get("/api/Client/ClientList")]
        Task<ServiceOperationResult<List<ClientDetailResponeDto>>> GetClientData();

        [Post("/api/Client/searchclients")]
        Task<ServiceOperationPaginatedResult<List<ClientDetailResponeDto>, PaginationInformation>> searchclients(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/Client/ClientDetailsById")]
        Task<ServiceOperationResult<ClientDetailResponeDto>> ClientDetailsById(RequestIdModel request);

        [Post("/api/Client/ClientsByKitchenAndRoute")]
        Task<List<ClientDetailResponeDto>> GetClientsByKitchenAndRoute([Body] RequestIdModel dto);
    }
}
