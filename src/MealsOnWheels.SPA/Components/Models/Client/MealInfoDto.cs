namespace MealsOnWheels.SPA.Components.Models.Client
{
    public class MealInfoDto
    {
        public long UserId { get; set; }
        public string? FirstName { get; set; }
        public string? RouteName { get; set; }
        public string? MealCategory { get; set; }
        public string? MealName { get; set; }
        public int Quantity { get; set; }
        public string? SpecialInstructions { get; set; }
    }

}
