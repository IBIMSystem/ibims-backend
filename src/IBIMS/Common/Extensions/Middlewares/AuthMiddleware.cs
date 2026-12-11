using System.Threading.Tasks;
using IBIMS.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

public class AuthMiddleware
{
    public readonly RequestDelegate _next;
    public AuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext, AppDbContext dbContext)
    {
        await _next(httpContext);
        httpContext.Request.Cookies.TryGetValue("session_token", out var sessionToken);
        var session = await dbContext.Sessions.FirstOrDefaultAsync(s => s.Token == sessionToken);
        if (session == null) httpContext.Response.StatusCode = 404;
        return;
    }
}