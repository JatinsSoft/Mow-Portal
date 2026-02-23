

namespace MealsOnWheels.Shared.DTO.MasterData.Client
{
    public class MealSubscriptionItemDto
    {
        public long? ClientId { get; set; }
        public string? MealCategory { get; set; }
        public long? MealTypeId { get; set; }
        public string? SpecialInstructionIds { get; set; }
        public string? Details { get; set; }
        public int? Monday { get; set; } = 0;
        public int? Tuesday { get; set; } = 0;
        public int? Wednesday { get; set; } = 0;
        public int? Thursday { get; set; } = 0;
        public int? Friday { get; set; } = 0;
        public int? Saturday { get; set; } = 0;
        public int? Sunday { get; set; } = 0;
        public string CustomId { get; set; } = null!;
    }
}
