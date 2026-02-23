using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface ISpecialInstructionApi
    {

        [Post("/api/SpecialInstruction/getspecialinstructionlistwithfilter")]
        Task<ServiceOperationPaginatedResult<List<SpecialInstructionResponseDto>, PaginationInformation>> GetSpecialInstructionListWithFilter(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/SpecialInstruction/addspecialinstruction")]
        Task<ServiceOperationResult<long>> CreateOrUpdateSpecialInstruction(SpecialInstructionRequestDto request);

        [Post("/api/SpecialInstruction/getspecialinstructiondetailsbyid")]
        Task<ServiceOperationResult<SpecialInstructionResponseDto>> SpecialInstructionDetailsById(RequestIdModel request);
        [Post("/api/SpecialInstruction/deactivatespecialinstruction")]
        Task<ServiceOperationResult<bool>> DeactivateSpecialInstruction(RequestIdModel request);

        [Get("/api/MealType/mealTypeList")]
        Task<ServiceOperationResult<List<MealTypeModel>>> GetMealTypeData();
        [Get("/api/SpecialInstruction/getmaxspecialinstructionid")]
        Task<ServiceOperationResult<long>> GetMaxSpecialInstructionId();

    }
}
