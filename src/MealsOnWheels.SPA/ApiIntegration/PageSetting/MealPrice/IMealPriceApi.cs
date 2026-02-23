
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Masters.MealPrice;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IMealPriceApi
    {
        [Get("/api/MealPrice/getmealprice")]
        Task<ServiceOperationResult<List<MealPriceResponseDto>>> MealPriceList();

        [Post("/api/MealPrice/getmealpricelistwithfilter")]
        Task<ServiceOperationPaginatedResult<List<MealPriceResponseDto>, PaginationInformation>> MealPriceListWithFilter(SearchPaginationRequest searchPaginationRequest);
        
        [Post("/api/MealPrice/addmealprice")]
        Task<ServiceOperationResult<long>> CreateOrUpdateMealPrice(MealPriceRequestDto request);

        [Post("/api/MealPrice/getmealpricedetailbyid")]
        Task<ServiceOperationResult<MealPriceResponseDto>> MealPriceDetailById(RequestIdModel request);

        [Post("/api/MealPrice/deletemealprice")]
        Task<ServiceOperationResult<bool>> DeleteMealPrice(RequestIdModel request);

        [Get("/api/MealType/mealTypeList")]
        Task<ServiceOperationResult<List<MealTypeModel>>> GetMealTypeData();
    }
}

