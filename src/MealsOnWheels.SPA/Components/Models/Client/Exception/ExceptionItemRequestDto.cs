namespace MealsOnWheels.SPA.Components.Models.Client.Exception
{
    public class ExceptionItemRequestDto
    {
        public string? Id { get; set; } = "TEMP_ID";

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

        public int? Saturday { get; set; }

        public int? Sunday { get; set; }
        public long ExceptionId { get; set; }
    }
}
