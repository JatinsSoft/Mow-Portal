namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class MealTypeRequestDto
    {
        public long Id { get; set; }
        public long? MealId { get; set; }
        public long? SystemOwner { get; set; }
        public string? MealName { get; set; }
        public string? MealCategory { get; set; }
        public bool? IsSpl { get; set; }
        public string? ShortName { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }

    }
}
