namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class ClientSequenceResponseDto
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address1 { get; set; }
        public string? Suburb { get; set; }
        public int? SequenceNo { get; set; }
        public long? RoutesId { get; set; }
        public long? KitchenId { get; set; }
        public string? Route { get; set; }
        public string? Kitchen { get; set; }
        public long? SystemChangedBy { get; set; }
        public long? SystemOwner { get; set; }
        public bool IsSequenceNoEdited { get; set; } = false;


        // Optional: Add validation or helper methods if needed
    }
}
