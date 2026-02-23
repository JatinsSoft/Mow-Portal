
namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class SpecialInstructionRequestDto
    {
        public long Id { get; set; }
        public List<long> MealTypeId { get; set; } = [];

        public string? SplInstName { get; set; }
        public string? Status { get; set; }
        public long? SystemOwner { get; set; }
    }
    
}
