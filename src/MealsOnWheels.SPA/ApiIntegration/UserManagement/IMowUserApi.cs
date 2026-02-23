using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.UserManagement
{
    public interface IMowUserApi
    {
        [Post("/api/MowUser/getbyid")]
        Task<ServiceOperationResult<UserDetailsData>> GetUserById(RequestIdModel request);

        [Post("/api/MowUser/createuser")]
        Task<ServiceOperationResult<long>> Post(UserDetailsData user);

        [Put("/api/MowUser/updateuser")]
        Task<ServiceOperationResult<int>> UpdateUser(UserDetailsData user);

        [Post("/api/MowUser/filteredusers")]
        Task<ServiceOperationPaginatedResult<List<UserDetailsData>, PaginationInformation>> GetPaginatedUsers(SearchPaginationRequest request);

        [Post("/api/MowUser/deactivateuser")]
        Task<ServiceOperationResult<bool>> DeactivateUser(RequestIdModel request);
        [Get("/api/MowUser/getroles")]
        Task<ServiceOperationResult<List<MowRoleData>>> GetRolesAsync();
    }
}
