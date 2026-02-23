namespace MealsOnWheels.SPA.Components.Models.Client
{
    public class MealHistoryCreditMealDto
    {
        public string OrderId { get; set; } = null!;
        public long ClientId { get; set; }
        public string CreditMealRemarkDetails { get; set; } = null!;
        public int MealCreditCount { get; set; }
        public bool IsCreditFlag { get; set; } = true;
        public DateOnly CreditedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
