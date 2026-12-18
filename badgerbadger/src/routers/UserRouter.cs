
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
namespace Badger;

[ApiController]
[Route("/api/v1/user")]
public class UserRouter : ControllerBase
{
    private VerySecure VerySecure;
    private UserService UserService;
    public UserRouter([FromServices] VerySecure verySecure, [FromServices] UserService userService)
    {
        this.UserService = userService;
        this.VerySecure = verySecure;
    }

    [HttpGet]
    [DefaultStatusCode(200)]
    public async Task<IActionResult> Me()
    {
        //Console.WriteLine($"User is Authenticated: {user.Identity.Name}");
        string? sub = null;
        string? email = null;
        string? name = null;
        var isdecoded = VerySecure.DecodeJwtToken(HttpContext, out sub, out email, out name);
        if (!isdecoded)
        {
            return Unauthorized();
        }
        int user_id = 0;
        if (!int.TryParse(sub, out user_id))
        {
            return Unauthorized();
        }
        if (!await UserService.UserRepository.Contains(user_id))
        {
            return Unauthorized();
        }
        var user = await UserService.GetUser(user_id);
        return Ok(user);

    }

    [HttpPost]
    [Route("/api/v1/user/login")]
    [DefaultStatusCode(200)]
    async public Task<IActionResult> Login(UserLoginRequest loginRequest)
    {
        Console.WriteLine("Yoooo");
        var user = await UserService.UserRepository.GetUserByMailAsync(loginRequest.Email);
        if (user == null)
        {
            Console.WriteLine("User is null");
            return Forbid();
        }
        if (VerySecure.ValidatePassword(user.Name, user.PW_Hash, loginRequest.Password))
        {
            Console.WriteLine("Validated Cookie");
            Response.Cookies.Append("Authorization", VerySecure.MakeNewJwtToken(user));
            return Accepted();
        }
        Console.WriteLine("User is null");
        return Forbid();
    }

    [Route("/api/v1/user/register")]
    [DefaultStatusCode(201)]
    [HttpPost]
    async public Task<IActionResult> Register(UserRegistrationRequest request)
    {
        if (await UserService.UserRepository.Contains(request.Email))
        {
            Console.WriteLine($"User existiert bereits {request.Email}");
            return Forbid("User existiert bereits");
        }
        var user = await UserService.CreateUser(request);
        if (user != null)
        {
            return Created($"/api/v1/{user.Id}", user);
        }
        else
        {
            Console.WriteLine("Error could not create user");
            return Forbid("Error could not create user");
        }

    }

    [HttpPatch]
    [DefaultStatusCode(200)]
    async public Task<UserResponse?> UpdateUser(UserUpdateRequest updateRequest)
    {
        string? sub = null;
        string? email = null;
        string? name = null;
        var isdecoded = VerySecure.DecodeJwtToken(HttpContext, out sub, out email, out name);
        if (!isdecoded || sub == null)
        {
            return null;
        }

        return await UserService.UpdateUser(updateRequest, int.Parse(sub));
    }

    [HttpDelete]
    [Route("{user}")]
    [DefaultStatusCode(204)]
    async public Task<IActionResult> Delete(int user)
    {
        if (await UserService.UserRepository.DeleteAsync(user))
        {
            return NoContent();
        }
        return Forbid();
    }
}