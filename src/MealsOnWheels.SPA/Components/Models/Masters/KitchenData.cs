namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class KitchenData 
    {
        public long Id { get; set; } 
        public string? KitName { get; set; }
        public string? EmailId { get; set; }
        public string? PrimaryCno { get; set; }
        public string? KitAddress { get; set; }
        public string? Zipcode { get; set; }
        public DateTime? CutoffTime { get; set; }
        public DateTime? ForecastCutoffTime { get; set; }
        public string? CostCenter { get; set; }
        public string? DriversNote { get; set; }
        public string? Status { get; set; }
        public DateTime? ChangedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? SystemChangedBy { get; set; }
        public long? SystemOwner { get; set; }
        public long? KitId { get; set; }
        public bool? City2 { get; set; }
        public string? CityName { get; set; }
        public List<string>? DhbNames { get; set; }
        public List<string>? RouteNames { get; set; }
        public List<string>? DriverAssociationNames { get; set; }
    }
}

