using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

public class ErrorMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext httpContext)
    {
        await _next(httpContext);

        if (!httpContext.Response.HasStarted)
        {
            switch (httpContext.Response.StatusCode)
            {
                case 404:
                    await httpContext.Response.WriteAsJsonAsync(
                        new NotFoundError(httpContext.Request.Method, httpContext.Request.Path, "NOT_FOUND", "The page you try to reach does not exist", DateTime.Now)
                    );
                    return;
            }
        }
    }
}