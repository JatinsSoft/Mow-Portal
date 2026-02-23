
namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public partial class EthnicityRequestDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? SystemOwner { get; set; }

    }

    public partial class EthnicityResponseDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ChangedDate { get; set; }

        public long? SystemOwner { get; set; }

        public long? SystemChangedBy { get; set; }
    }
}
