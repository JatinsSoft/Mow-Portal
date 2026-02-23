namespace MealsOnWheels.SPA.Services
{
    public interface IEntityTransferService
    {
        Task SetAsync<T>(T value, TimeSpan? expiration = null);
        Task<T?> GetAsync<T>();
        Task ClearAsync<T>();
    }
}
