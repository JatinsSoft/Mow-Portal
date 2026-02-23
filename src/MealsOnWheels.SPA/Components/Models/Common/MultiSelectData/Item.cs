namespace MealsOnWheels.SPA.Components.Models.Common.MultiSelectData
{
    public class Item
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsSelected { get; set; }  // This is used to bind the checkbox state
    }
}
