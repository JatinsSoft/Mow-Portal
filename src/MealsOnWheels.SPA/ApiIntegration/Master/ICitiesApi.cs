using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Master
{
    public interface ICitiesApi
    {
        [Get("/api/City/cityList")]
        Task<ServiceOperationResult<List<CityDto>>> GetCityData();
    }
}
