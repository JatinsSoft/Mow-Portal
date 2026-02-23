using MealsOnWheels.SPA.Components.Models.Common.MultiSelectData;
using Microsoft.AspNetCore.Components;

namespace MealsOnWheels.SPA.Components.Pages.Common
{
    public partial class MultiSelect
    {
        // List of items to display in the dropdown
        [Parameter] public List<Item> Items { get; set; } = [];
        // The selected items (this can be bound to a parent component)
        [Parameter] public List<Item> SelectedItems { get; set; } = [];
        // This event callback allows the parent to handle changes in selected items
        [Parameter] public EventCallback<List<Item>> SelectedItemsChanged { get; set; }
        // Function to get the text representation of an item (passed in by the parent component)
        [Parameter] public Func<Item, string> GetItemText { get; set; } = item => item?.ToString() ?? string.Empty;
        [Parameter] public string ItemId { get; set; } = null!;
        [Parameter] public string DropdownPlaceholder { get; set; } = "Select";
        List<Item> FilteredItem { get; set; } = [];
        private string SearchTerm { get; set; } = string.Empty;
        private string SelectAllText { get; set; } = "Select All";

        private List<Item> FilteredItems()
        {
            FilteredItem = string.IsNullOrWhiteSpace(SearchTerm)
                ? Items
                : Items.Where(item => item.Name.ToLower().Contains(SearchTerm.ToLower())).ToList();

            return FilteredItem;
        }

        private void OnSearchTermChanged()
        {
            FilteredItems();
        }

        // Called when an item is selected/deselected
        private void ToggleItemSelection(Item item, bool isChecked)
        {
            item.IsSelected = isChecked;

            if (isChecked)
            {
                // Add item to SelectedItems if it's checked
                if (!SelectedItems.Contains(item))
                {
                    SelectedItems.Add(item);
                }
            }
            else
            {
                // Remove item from SelectedItems if it's unchecked
                SelectedItems.Remove(item);
            }
        }
        private void OnDivSelect(Item item)
        {

            ToggleItemSelection(item, !item.IsSelected);
            SelectedItemsChanged.InvokeAsync(SelectedItems);
        }
        private void OnCheckboxChanged(ChangeEventArgs e, Item item)
        {
            if (e?.Value is bool isChecked)
            {
                ToggleItemSelection(item, isChecked);
            }
            SelectedItemsChanged.InvokeAsync(SelectedItems);

        }

        private void RemoveItem(Item item)
        {
            item.IsSelected = false;
            SelectedItems.Remove(item);
            SelectedItemsChanged.InvokeAsync(SelectedItems);
        }
        private void ClearSearch()
        {
            SearchTerm = string.Empty;
            FilteredItems(); 
        }
        private void OnSelectAllCheckbox(ChangeEventArgs e)
        {
            if (e?.Value is bool isChecked)
            {
                // Toggle all items based on the "select all" checkbox state
                foreach (var item in Items)
                {
                    ToggleItemSelection(item, isChecked);
                }
            }
            // Notify parent component about changes
            SelectedItemsChanged.InvokeAsync(SelectedItems);
        }
    }
}