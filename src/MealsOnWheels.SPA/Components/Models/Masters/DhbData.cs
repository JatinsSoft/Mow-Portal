
namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class DhbResponse
    {
        public long Id { get; set; }

        public string? DhbName { get; set; }
        public long? DhbId { get; set; }

        public string? EmailId { get; set; }

        public string? PrimaryCno { get; set; }
        public string? AlternateCno { get; set; }

        public string? Address { get; set; }

        public string? Zipcode { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public long? SystemOwner { get; set; }

        public long? CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
    }
}
