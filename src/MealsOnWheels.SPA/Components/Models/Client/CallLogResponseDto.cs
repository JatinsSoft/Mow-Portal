namespace MealsOnWheels.SPA.Components.Models.Client
{
    public class CallLogResponseDto
    {
        public long Id { get; set; }
        public long? CallLogId { get; set; }
        public DateTime? DateTime { get; set; }
        public string? Details { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ChangedDate { get; set; }
        public long? SystemOwner { get; set; }
        public long? SystemChangedBy { get; set; }
        public DateTime? IncidentDate { get; set; }
        public DateTime? CallLogFutureDate { get; set; }
        public string? UpdateByEmail { get; set; }
        public bool IsExpanded { get; set; } = false;

    }
}
