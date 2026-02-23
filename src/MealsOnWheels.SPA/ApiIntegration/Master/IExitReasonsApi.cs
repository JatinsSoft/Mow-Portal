using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;
namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IExitReasonsApi
    {
        [Get("/api/ExitReasons/getallexitreasonsdetails")]
        Task<ServiceOperationResult<List<ExitReasonsData>>> GetAllExitReasons();

        [Get("/api/ExitReasons/getexitreasonsbyid")]
        Task<ServiceOperationResult<List<ExitReasonsData>>> Get(CustomData customData);

        [Post("/api/ExitReasons/saveexitreasons")]
        Task<ServiceOperationResult<int>> Post(ExitReasonsData exitReasonsData);
        [Put("/api/ExitReasons/updateexitreasons")]
        Task<ServiceOperationResult<int>> Put(ExitReasonsData exitReasonsData);
        [Post("/api/ExitReasons/filteredrecord")]
        Task<ServiceOperationPaginatedResult<List<ExitReasonsData>, PaginationInformation>> GetPaginatedExitReasons(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/ExitReasons/deactivateexitreason")]
        Task<ServiceOperationResult<bool>> DeactivateExitReason(RequestIdModel request);
    }
}
