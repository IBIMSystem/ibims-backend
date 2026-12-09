
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
namespace Badger;

[ApiController]
[Route("/api/v1/user")]
public class UserRouter : ControllerBase
{
    private VerySecure VerySecure;
    private UserService UserService;
    public UserRouter([FromKeyedServices("secureservice")] VerySecure verySecure, [FromKeyedServices("userservice")] UserService userService)
    {
        this.UserService = userService;
        this.VerySecure = verySecure;
    }

    [HttpPost]
    public async Task<UserResponse?> Me()
    {
        //Console.WriteLine($"User is Authenticated: {user.Identity.Name}");
        string? sub = null;
        string? email = null;
        string? name = null;
        var isdecoded = VerySecure.DecodeJwtToken(HttpContext, out sub, out email, out name);
        if (!isdecoded)
        {
            return null;
        }
        int user_id = 0;
        if (!int.TryParse(sub, out user_id))
        {
            return null;
        }
        var user = await UserService.GetAsync(user_id);
        if (user == null)
        {
            return null;
        }
        return new UserResponse()
        {
            Id = user.Id,
            Name = user.Name,
            DepartmentId = user.DepartmentId,
            Email = user.Email,
            Role = user.Role
        };

    }
}