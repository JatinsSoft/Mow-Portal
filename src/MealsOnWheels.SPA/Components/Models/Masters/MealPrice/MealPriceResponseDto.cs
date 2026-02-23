namespace MealsOnWheels.SPA.Components.Models.Masters.MealPrice
{
    public class MealPriceResponseDto
    {
        public long MyRowId { get; set; }

        public int MowMealPriceId { get; set; }

        public long MowKitchenId { get; set; }

        public string District { get; set; } = null!;

        public string Kitchen { get; set; } = null!;

        public string CostCentre { get; set; } = null!;

        public double UnitSellingPrice { get; set; }

        public DateTime? CreateDate { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public long? ModifiedBy { get; set; }
        public string KitchenStatus { get; set; } = "";
        public long? MowDhbId { get; set; }

    }
}
