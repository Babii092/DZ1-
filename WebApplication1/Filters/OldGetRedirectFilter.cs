using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class OldGetRedirectFilter : Attribute, IAsyncActionFilter
{
    private readonly string _newPath;

    public OldGetRedirectFilter(string newPath = "/api/clients/paged?page=1&pageSize=10")
    {
        _newPath = newPath;
    }

    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        context.Result = new OkObjectResult(new
        {
            message = "This endpoint is outdated. Use the new endpoint.",
            newEndpoint = _newPath
        });
        return Task.CompletedTask;
    }
}