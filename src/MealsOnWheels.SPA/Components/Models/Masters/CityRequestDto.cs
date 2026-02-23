namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class CityRequestDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? SystemOwner { get; set; }
    }
}

