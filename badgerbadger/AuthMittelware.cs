
using Microsoft.AspNetCore.Mvc;

namespace Badger;

public class AuthMittelware : IMiddleware
{
    private UserService UserService;
    private VerySecure verySecure;
    public AuthMittelware([FromServices] VerySecure verySecure, [FromServices] UserService userService)
    {
        this.UserService = userService;
        this.verySecure = verySecure;
    }
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        string? user_id = null;
        bool erg = context.Request.Cookies.TryGetValue("Authorization", out user_id);
        if (erg == false || user_id == null)
        {
            if (context.Request.Path == "/api/v1/user/login" || context.Request.Path == "/api/v1/user/register" || context.Request.Path == "/swagger/v1/swagger.json")
            {
                Console.WriteLine($"Public Path Accessed: {context.Request.Path}");
                await next(context);
                return;
            }
            Console.WriteLine($"Non Public Path Accessed: {context.Request.Path}");

            Console.WriteLine("Cant authenticate User");
            await context.Response.WriteAsync("NO Authorize");
            return;
        }
        else
        {
            Console.WriteLine("Authenticated User in Middleware");

            await next(context);
            return;
        }
    }
}