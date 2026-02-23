using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Referral;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Referral
{
    public interface IReferralApi
    {
        [Post("/api/Referral/referral")]
        Task<ServiceOperationResult<long>> CreateOrUpdateReferral(ReferralFormDto request);

        [Post("/api/Referral/getpdf")]
        Task<ServiceOperationResult<byte[]?>> GeneratePdf(ReferralFormDto request);

        [Get("/api/City/CityList")]
        Task<ServiceOperationResult<List<CityResponseDto>>> GetCityList();

        [Get("/api/Ethnicity/getethnicity")]
        Task<ServiceOperationResult<List<EthnicityResponseDto>>> GetEthnicityList();

        [Get("/api/Dhb/getdhb")]
        Task<ServiceOperationResult<List<DhbNameData>>> GetDhb();

        [Post("/api/Kitchen/filteredrecord")]
        Task<ServiceOperationPaginatedResult<List<KitchenData>, PaginationInformation>> GetPaginatedKitchenList(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/Client/RouteDetailsById")]
        Task<ServiceOperationResult<List<RoutesData>>> GetRoutesByKitchenId([Body] RequestIdModel data);

        [Get("/api/Referrer/getreferrer")]
        Task<ServiceOperationResult<List<ReferrerResponseDto>>> GetReferrerList();

        [Get("/api/MealType/mealTypeList")]
        Task<ServiceOperationResult<List<MealTypeResponseDto>>> MealTypeList();

        [Post("/api/SpecialInstruction/getspecialinstructionlistwithfilter")]
        Task<ServiceOperationPaginatedResult<List<SpecialInstructionResponseDto>, PaginationInformation>> GetSpecialInstructionListWithFilter(SearchPaginationRequest searchPaginationRequest);

    }
}
