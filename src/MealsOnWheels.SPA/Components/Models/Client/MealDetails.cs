using MealsOnWheels.Shared.DTO.MasterData.Client;
using MealsOnWheels.SPA.Components.Models.Common.MultiSelectData;

namespace MealsOnWheels.SPA.Components.Models.Client
{

    public class MealDetails
    {
        public string Title { get; set; } = string.Empty;
        public MealSubscriptionItemDto? SubscriptionItemDto { get; set; }
        public bool? IsAllDayValueSame { get; set; } = false;
        public int CardId { get; set; }
        public bool IsSpecial { get; set; } = false;
        public List<Item> SpecialInsListData { get; set; } = new();
        public List<Item> SelectedSpecialInsListData { get; set; } = new();

    }

     
}
