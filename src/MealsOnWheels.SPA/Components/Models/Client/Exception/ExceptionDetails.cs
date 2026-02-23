using MealsOnWheels.SPA.Components.Models.Common.MultiSelectData;

namespace MealsOnWheels.SPA.Components.Models.Client.Exception
{
    public class ExceptionDetails
    {
        public string Title { get; set; } = string.Empty;
        public ExceptionItemDto? ExceptionItemDto { get; set; }
        public int CardId { get; set; }
        public bool IsSpecial { get; set; } = false;
        public List<Item> SpecialInsListData { get; set; } = new();
        public List<Item> SelectedSpecialInsListData { get; set; } = new();
    }
}
