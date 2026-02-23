namespace MealsOnWheels.SPA.Components.Models.Client.Exception
{
    public class ExceptionResponseDto
    {
        public long Id { get; set; }
        public long ClientId { get; set; }
        public DateTime? StartDate { get; set; } 
        public DateTime? EndDate { get; set; } = DateTime.Now.AddDays(1);
        public string? Status { get; set; } = "change";
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? UpdatedByUser { get; set; }
    }
}
