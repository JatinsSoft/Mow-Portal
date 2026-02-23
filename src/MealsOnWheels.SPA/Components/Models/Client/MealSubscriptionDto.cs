
namespace MealsOnWheels.Shared.DTO.MasterData.Client
{
    public class MealSubscriptionDto
    {
        public long ClientId { get; set; }
        public long? ExitReasonId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
