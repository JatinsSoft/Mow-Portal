namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class RoutesData
    {
        public long Id { get; set; }
        public long? RouteId { get; set; }
        public long? KitchenId { get; set; }
        public long? DriverAssociationId { get; set; }
        public string? RouteName { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ChangedDate { get; set; }
        public long? SystemChangedBy { get; set; }
        public long SystemOwner { get; set; }
    }

    public class RoutesResponseDto
    {
        public long Id { get; set; }
        public long? RouteId { get; set; }
        public string? RouteName { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? DriverAsscoationName { get; set; }
        public string? KitchenName { get; set; }
        public long SystemOwner { get; set; }
        public long? DriverAssociationId { get; set; }

    }
}
