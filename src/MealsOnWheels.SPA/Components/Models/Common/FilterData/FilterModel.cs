namespace MealsOnWheels.SPA.Components.Models.Common.FilterData
{
    public class FilterModel<TKey, TValue> where TKey : notnull
    {
        public string Name { get; set; } = string.Empty;
        public TValue Result { get; set; } = default!;
        public Dictionary<TKey, TValue> DataList { get; set; } = new Dictionary<TKey, TValue>();

        // Add this property to specify the property name of T
        public string PropertyName { get; set; } = string.Empty;
        public DateTime? Fromdate { get; set; } = null;
        public DateTime? ToDate { get; set; } = null;
        public TValue DefaultValue { get; set; } = default!;
    }
}
