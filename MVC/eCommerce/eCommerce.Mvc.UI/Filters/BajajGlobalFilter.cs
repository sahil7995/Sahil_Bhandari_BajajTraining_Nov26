using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filters;

public class BajajGlobalFilter : IActionFilter
{
    public void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("I am Global Filter- on ActionExecuted");

    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("I am Global Filter- on ActionExecuting");    
    }
}
