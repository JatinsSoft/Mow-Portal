namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class RoutesDto
    {
        public long Id { get; set; }

        public long? RouteId { get; set; }
        public long DriverAssciationId { get; set; }
        public long KitchenId { get; set; }

        public string? RouteName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public long SystemOwner { get; set; }

    }
  
}