namespace MealsOnWheels.SPA.Components.Models.Masters.Abstractions
{
    public abstract class BaseData
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
    }
}