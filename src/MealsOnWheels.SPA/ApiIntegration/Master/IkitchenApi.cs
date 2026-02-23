using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IkitchenApi
    {
        [Get("/api/Dhb/getdhb")]
        Task<ServiceOperationResult<List<DhbNameData>>> Get();

        [Post("/api/Kitchen/getkitchendetailsbyid")]
        Task<ServiceOperationResult<KitchenData>> Get(RequestIdModel request);

        [Get("/api/City/cityList")]
        Task<ServiceOperationResult<List<CityRequestDto>>> GetCityData();

        [Post("/api/Kitchen/savekitchendetails")]
        Task<ServiceOperationResult<int>> Post(KitchenData kitchenData);

        [Put("/api/Kitchen/updatekitchendetails")]
        Task<ServiceOperationResult<int>> Put(KitchenData kitchenData);

        [Post("/api/Kitchen/filteredrecord")]
        Task<ServiceOperationPaginatedResult<List<KitchenData>, PaginationInformation>> GetPaginatedKitchenList(SearchPaginationRequest searchPaginationRequest);

        [Get("/api/Kitchen/getallkitchendetails")]
        Task<ServiceOperationResult<List<KitchenData>>> GetKitchenDetails();
        [Get("/api/Kitchen/getallkitchendetailsforReport")]
        Task<ServiceOperationResult<List<KitchenData>>> GetKitchenDetailsforReport();
        [Get("/api/Kitchen/getallkitchendetailClient")]
        Task<ServiceOperationResult<List<KitchenData>>> GetAllKitchenDetailClient();
        [Post("/api/kitchen/deactivatekitchen")]
        Task<ServiceOperationResult<bool>> DeactivateKitchen(RequestIdModel request);

        [Get("/api/kitchen/getkitchens")]
        Task<ServiceOperationResult<List<KitchenData>>> GetKitchens();
    }
}
