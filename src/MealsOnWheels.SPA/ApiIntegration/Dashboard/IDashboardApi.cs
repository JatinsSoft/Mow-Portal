using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Dashboard;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;
namespace MealsOnWheels.SPA.ApiIntegration.Dashboard
{
    public interface IDashboardApi
    {
        [Get("/api/Dashboard/getclientsummary")]
        Task<ServiceOperationResult<ClientSummaryData>> GetClientSummary();
        [Get("/api/Dashboard/getrecentclients")]
        Task<ServiceOperationResult<List<ClientDetailResponeDto>>> GetRecentClients();
        [Get("/api/Kitchen/getallkitchendetails")]
        Task<ServiceOperationResult<List<KitchenData>>> GetKitchenDetails();
        [Post("/api/Dashboard/getmealsummary")]
        Task<ServiceOperationResult<MealSummaryData>> GetMealSummary(RequestIdModel request);
    }
}
