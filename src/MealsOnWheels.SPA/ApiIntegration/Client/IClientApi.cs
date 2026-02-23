using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.SPA.Components.Models.Client;
using MealsOnWheels.SPA.Components.Models.Client.Exception;
using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Client
{
    public interface IClientApi
    {

        [Post("/api/Client/CreateOrUpdateClient")]
        Task<ServiceOperationResult<long>> CreateOrUpdateClient(ClientDetailRequestDto request);
       

        [Get("/api/Client/ClientList")]
        Task<ServiceOperationResult<List<ClientDetailResponeDto>>> GetClientData();
        [Post("/api/Client/mealdetails")]
        Task<ServiceOperationResult<long>> CreateOrUpdateClentMealInfo(ClientMealDetailsRequestDto request);

        [Get("/api/SpecialInstruction/getspecialinstruction")]
        Task<ServiceOperationResult<List<SpecialInstructionResponseDto>>> SpecialInstructionList();

        [Post("/api/Client/getmealdetailsbyclientid")]
        Task<ServiceOperationResult<ClientMealDetailsRequestDto>> GetMealDetailsByClientId(RequestIdModel request);

        [Post("/api/Client/addfeedback")]
        Task<ServiceOperationResult<bool>> AddFeedback(SmartqFeedbackDto request);


        [Post("/api/Client/deletefeedback")]
        Task<ServiceOperationResult<bool>> DeleteFeedback(RequestOrderIdDto feedBackId);


        [Post("/api/Client/getmealhistory")]
        Task<ServiceOperationPaginatedResult<List<MealHistoryResponseDto>, PaginationInformation>> GetMealHistoryFilterByClientId(SearchPaginationRequest request);

        [Get("/api/MealType/mealtypelist")]
        Task<ServiceOperationResult<List<MealTypeResponseDto>>> GetMealTypeList();



        [Post("/api/CallLog/addcalllog")]
        Task<ServiceOperationResult<long>> AddCallLogs(CallLogRequestDto request);

        [Post("/api/CallLog/calllogs")]
        Task<ServiceOperationPaginatedResult<List<CallLogResponseDto>, PaginationInformation>> CalllogListWithFilter(SearchPaginationRequest request);


        [Post("/api/Client/searchclients")]
        Task<ServiceOperationPaginatedResult<List<ClientDetailResponeDto>, PaginationInformation>> searchclients(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/Client/ClientDetailsById")]
        Task<ServiceOperationResult<ClientDetailRequestDto>> ClientDetailsById(RequestIdModel request);
       

        [Post("/api/CallLog/deletecalllogs")]
        Task<ServiceOperationResult<bool>> DeleteCallLog(DeleteCallLogDto request);

        [Post("/api/Exception/searchexceptions")]
        Task<ServiceOperationPaginatedResult<List<ExceptionResponseDto>, PaginationInformation>> ExceptionsListWithFilter(SearchPaginationRequest request);

        [Post("/api/Exception/createorupdateexception")]
        Task<ServiceOperationResult<long>> CreateOrUpdateException(ExceptionResquestDto entity);

        [Post("/api/Exception/getexceptionsbyid")]
        Task<ServiceOperationResult<ExceptionResquestDto>> GetExceptionsById(RequestIdModel request);
        [Post("/api/Exception/deleteexception")]
        Task<ServiceOperationResult<bool>> DeleteException(ExceptionDeleteDto request);
        [Post("/api/Exception/getkitchenroute")]
        Task<ServiceOperationResult<KitchenRouteDto>> GetKitchenRoute(RequestIdModel data);
        
        [Get("/api/SpecialInstruction/getspecialinstructionsmealtypewise")]
        Task<SpecialInstructionsByMealCategoryDto> GetSpecialInstructionsMealTypeWise();
        
        // for labels
        [Post("/api/Client/getmealinfo")]
        Task<ServiceOperationResult<List<MealInfoDto>>> GetMealInfo(MealInfoRequestDto request);

        [Post("/api/Client/getsequencenumber")]
        Task<ServiceOperationResult<int?>> GetSequenceNumber(RequestIdModel request, [Query] long? routeId);

        [Post("/api/Client/kitchenDetailsById")]
        Task<ServiceOperationResult<List<KitchenData>>> GetKitchenByDhbId([Body] RequestIdModel data);
        [Post("/api/Client/RouteDetailsById")]
        Task<ServiceOperationResult<List<RoutesData>>> GetRoutesByKitchenId([Body] RequestIdModel data);
        [Post("/api/Client/ClientsByKitchenAndRoute")]
        Task<List<ClientSequenceResponseDto>> GetClientsByKitchenAndRoute([Body] RequestIdModel dto);

        [Post("/api/Client/getmealinfopdf")]
        Task<ServiceOperationResult<byte[]?>> GetMealInfoPDF([FromQuery] MealInfoRequestDto? customData);

        [Get("/api/Client/getemergencyrelationship")]
        Task<ServiceOperationResult<List<EmergencyRelationshipDto>>> GetEmergencyRelationship();

        [Post("/api/Client/creditmeal")]
        Task<ServiceOperationResult<bool>> AddCreditMeal(MealHistoryCreditMealDto request);
    }
}
