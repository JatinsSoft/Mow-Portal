
namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class SpecialInstructionResponseDto
    {
        public long Id { get; set; }

        public long? SplInstId { get; set; }


        public string? SplInstName { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ChangedDate { get; set; }

        public long? SystemOwner { get; set; }

        public long? SystemChangedBy { get; set; }
        public List<long> MealId { get; set; } = new();
    }
}
