using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace StockManagementSystem.Web.Helpers;

public static class TempDataExtensions
{
    public static void SetSuccess(this ITempDataDictionary tempData, string message)
    {
        tempData["SuccessMessage"] = message;
    }

    public static void SetError(this ITempDataDictionary tempData, string message)
    {
        tempData["ErrorMessage"] = message;
    }
}
