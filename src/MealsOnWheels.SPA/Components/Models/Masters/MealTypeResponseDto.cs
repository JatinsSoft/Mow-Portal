namespace MealsOnWheels.SPA.Components.Models.Masters
{

    public class MealTypeResponseDto
    {
        public long Id { get; set; }
        public long? MealId { get; set; }
        public string? MealName { get; set; }
        public string? MealCategory { get; set; }
        public bool? IsSpl { get; set; } = false;
        public string? ShortName { get; set; }
        public string? Status { get; set; }
        public long? SystemOwner { get; set; }
        public DateTime? CreatedDate { get; set; }


    }
}
