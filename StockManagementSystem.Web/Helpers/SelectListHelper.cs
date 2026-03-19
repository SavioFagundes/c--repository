using Microsoft.AspNetCore.Mvc.Rendering;
using StockManagementSystem.Application.DTOs;

namespace StockManagementSystem.Web.Helpers;

public static class SelectListHelper
{
    public static List<SelectListItem> ToSelectList(this IEnumerable<LookupDto> items, Guid? selectedId = null, string placeholder = "Selecione")
    {
        var list = new List<SelectListItem>
        {
            new() { Value = string.Empty, Text = placeholder }
        };

        list.AddRange(items.Select(item => new SelectListItem
        {
            Value = item.Id.ToString(),
            Text = item.Nome,
            Selected = selectedId.HasValue && item.Id == selectedId.Value
        }));

        return list;
    }
}
