using MealsOnWheels.Shared.DTO.MasterData.Client;

namespace MealsOnWheels.SPA.Components.Models.Client
{
    
    public class ClientMealDetailsRequestDto
    {
        public List<MealSubscriptionItemDto>? MealSubscriptionItems { get; set; }
        public MealSubscriptionDto? MealSubscription { get; set; }
    }
}
