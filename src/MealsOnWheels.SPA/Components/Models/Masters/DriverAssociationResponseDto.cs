namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class DriverAssociationRequestDto
    {
        public long Id { get; set; }
        public long? DaId { get; set; }
        public string? Name { get; set; }
        private decimal? _deliveryCost;
        public decimal? DeliveryCost
        {
            get => _deliveryCost;
            set => _deliveryCost = value.HasValue ? Math.Round(value.Value, 2) : (decimal?)null;
        }
        public string? Driver1Name { get; set; }
        public string? Driver1Email { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? SystemOwner { get; set; }
        public long? SystemChangedBy { get; set; }
       
        public string? Driver2Cno { get; set; }
        public string? Driver1ContactNo { get; set; }
        public string? Driver2Name { get; set; }
        public string? Driver2Email { get; set; }
    }
    public class DriverAssociationResponseDto
    {
        public long Id { get; set; }
        public long? DaId { get; set; }
        public string? Name { get; set; }
        public decimal? DeliveryCost { get; set; }
        public string? Driver1Name { get; set; }
        public string? Driver1Email { get; set; }
        public string? Status { get; set; }
        public string? Driver2Cno { get; set; }
        public string? Driver1ContactNo { get; set; }
        public string? Driver2Name { get; set; }
        public string? Driver2Email { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? SystemOwner { get; set; }
    }
}
