namespace MealsOnWheels.SPA.Components.Models.Masters.Abstractions
{
    public interface IExtendedBaseData
    {
        public string CreatedByName { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdateOn { get; set; }
    }
}