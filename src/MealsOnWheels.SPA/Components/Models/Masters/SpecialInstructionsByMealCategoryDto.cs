namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class SpecialInstructionsByMealCategoryDto
    {
        public List<SpecialInstructionDto> MN { get; set; } = new();
        public List<SpecialInstructionDto> FDS { get; set; } = new();
        public List<SpecialInstructionDto> FMN { get; set; } = new();
        public List<SpecialInstructionDto> DS { get; set; } = new();
    }

    public class SpecialInstructionDto
    {
        public long SplInstId { get; set; }
        public string Status { get; set; } = "Inactive";

        public string SpecialInstructionName { get; set; } = string.Empty;
    }
}
