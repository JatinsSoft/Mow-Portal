namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class ExitReasonsData
    {
        public long Id { get; set; }
        public long? ExitReasonId { get; set; }
        public string? ExitReason { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ChangedDate { get; set; }
        public long? SystemOwner { get; set; }
        public long? SystemChangedBy { get; set; }
    }
}
