using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.PageSetting.Referrer
{

    public interface IReferrerApi
    {
        [Get("/api/Referrer/getreferrer")]
        Task<ServiceOperationResult<List<ReferrerResponseDto>>> GetReferrerList();

        [Post("/api/Referrer/getreferrerlistwithfilter")]
        Task<ServiceOperationPaginatedResult<List<ReferrerResponseDto>, PaginationInformation>> GetReferrerListWithFilter(SearchPaginationRequest searchPaginationRequest);

        [Post("/api/Referrer/addreferrer")]
        Task<ServiceOperationResult<long>> CreateOrUpdateReferrer(ReferrerRequestDto request);

        [Post("/api/Referrer/getreferrerdetailsbyid")]
        Task<ServiceOperationResult<ReferrerResponseDto>> ReferrerDetailsById(RequestIdModel request);

        [Post("/api/Referrer/deactivatereferrer")]
        Task<ServiceOperationResult<bool>> DeactivateReferrer(RequestIdModel request); 

        [Get("/api/Referrer/getmaxreferralid")]
        Task<ServiceOperationResult<long>> GetMaxReferralId();
    }
}
