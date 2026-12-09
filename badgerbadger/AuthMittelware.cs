
namespace Badger;

public class AuthMittelware : IMiddleware
{
    private UserService UserService;
    private VerySecure verySecure;
    public AuthMittelware([FromKeyedServices("secureservice")] VerySecure verySecure, [FromKeyedServices("userservice")] UserService userService)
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
        //var user = await UserService.GetAsync(int.Parse(user_id));
    }
}