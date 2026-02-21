using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication.Filters;

public class DeleteClientExceptionFilter : IAsyncExceptionFilter
{
    private readonly ILogger<DeleteClientExceptionFilter> _logger;

    public DeleteClientExceptionFilter(ILogger<DeleteClientExceptionFilter> logger)
    {
        _logger = logger;
    }

    public Task OnExceptionAsync(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Delete client failed: {Message}", context.Exception.Message);

        context.Result = new BadRequestObjectResult(new
        {
            error = "Delete failed",
            message = context.Exception.Message
        });

        context.ExceptionHandled = true;
        return Task.CompletedTask;
    }
}