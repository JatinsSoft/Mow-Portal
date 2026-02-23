using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.UserManagement
{
    public interface IRoleApi
    {
        [Get("/api/role")]
        Task<ServiceOperationResult<List<RoleData>>> Get();
        [Post("/api/role/getpaginatedrolelist")]
        Task<ServiceOperationPaginatedResult<List<RoleData>, PaginationInformation>> GetPaginatedRoleList(SearchPaginationRequest SearchPaginationRequest);
        [Post("/api/role/getmodulepermissionbyrole")]
        Task<ServiceOperationResult<RoleModulePermissionResponse>> GetModulePermissionByRoles(RoleModulePermissionRequest RoleModulePermissionRequest);
        [Post("/api/role")]
        Task<ServiceOperationResult<bool>> Create(RoleModulePermissionResponse RoleModulePermission);
        [Put("/api/role")]
        Task<ServiceOperationResult<bool>> Update(RoleModulePermissionResponse RoleModulePermission);
        [Post("/api/role/rolewiseusers")]
        Task<ServiceOperationResult<List<UserResponseData>>> RoleWiseUsers(List<string> roleNames);
        [Post("/api/role/getactive")]
        Task<ServiceOperationResult<List<UserResponseData>>> GetActiveUsers(List<string> roleNames, int isActive = 0);
        [Post("/api/MowUser/getmodulepermissionbyrole")]
        Task<ServiceOperationResult<RoleModulePermissionResponse>> GetModulePermissionByRole(RoleModulePermissionRequest RoleModulePermissionRequest);
    }
}