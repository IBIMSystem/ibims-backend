namespace Badger.Middleware;
public class ErrorMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var result = next.Invoke(context);
        if (result.IsFaulted)
        {
            Console.WriteLine($"Request Failed: {result.Exception}");
        }
    }
}