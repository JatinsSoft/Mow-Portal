using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface IMealTypeApi
    {
        [Get("/api/MealType/mealTypeList")]
        Task<ServiceOperationResult<List<MealTypeResponseDto>>> MealTypeList();

        [Post("/api/MealType/MealTypeListWithFilter")]
        Task<ServiceOperationPaginatedResult<List<MealTypeResponseDto>, PaginationInformation>> MealTypeListWithFilter(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/MealType/CreateOrUpdateMealType")]
        Task<ServiceOperationResult<long>> CreateOrUpdateMealType(MealTypeRequestDto request);

        [Post("/api/MealType/MealTypeDetailById")]
        Task<ServiceOperationResult<MealTypeResponseDto>> MealTypeDetailById(RequestIdModel request);

        [Post("/api/MealType/DeleteMealType")]
        Task<ServiceOperationResult<bool>> DeleteMealType(RequestIdModel request);

        [Get("/api/MealType/mealTypeList")]
        Task<ServiceOperationResult<List<MealTypeRequestDto>>> GetMealCategoryData();

    }

}

