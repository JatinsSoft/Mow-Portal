using DocumentFormat.OpenXml.Spreadsheet;
using MealsOnWheels.SPA.Components.Models.Common.Pagination;
using Microsoft.AspNetCore.Components;

namespace MealsOnWheels.SPA.Components.Pages.Pagination
{
    public partial class Paginations
    {
        [Parameter] public PaginationInformation PaginationInformation { get; set; } = null!;
        [Parameter] public int Spread { get; set; }
        [Parameter] public EventCallback<int> SelectedPage { get; set; }
        [Parameter] public EventCallback<int> SelectedPageSize { get; set; }
        private List<PagingLink> _links = new();

        protected override void OnParametersSet()
        {
            CreatePaginationLinks();
        }

        private void CreatePaginationLinks()
        {
            _links.Clear();
             _links = [new PagingLink(PaginationInformation.CurrentPage - 1, PaginationInformation.HasPrevious, "<")];
            for (int i = 1; i <= PaginationInformation.TotalPages; i++)
            {
                if (i >= PaginationInformation.CurrentPage - Spread && i <= PaginationInformation.CurrentPage + Spread)
                {
                    _links.Add(new PagingLink(i, true, i.ToString()) { Active = PaginationInformation.CurrentPage == i });
                }
            }
             _links.Add(new PagingLink(PaginationInformation.CurrentPage + 1, PaginationInformation.HasNext, ">"));
        }

        private async Task OnSelectedPage(PagingLink link)
        {
            if (link.Page == PaginationInformation.CurrentPage || !link.Enabled)
                return;

            PaginationInformation.CurrentPage = link.Page;
            await SelectedPage.InvokeAsync(link.Page);
        }

        private async Task OnPageSizeChanged(ChangeEventArgs e)
        {
            if (e.Value != null && int.TryParse(e.Value.ToString(), out int newSize))
            {
                PaginationInformation.PageSize = newSize;
                await SelectedPageSize.InvokeAsync(PaginationInformation.PageSize);
            }
        }
    }
}