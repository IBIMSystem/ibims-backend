

using Microsoft.AspNetCore.Mvc;
namespace Badger;


[ApiController]
[Route("login")]
public class MiscRouter : ControllerBase
{
    private UserService UserService;
    private VerySecure verySecure;
    
    public MiscRouter([FromKeyedServices("secureservice")] VerySecure verySecure,[FromKeyedServices("userservice")] UserService userService)
    {
        this.UserService = userService;
        this.verySecure = verySecure;
    }

    [HttpPost]
    [Route("/auth")]
    async public Task<IActionResult> Login(UserLoginRequest loginRequest)
    {
        Console.WriteLine("Yoooo");
        var user = await UserService.GetUserByMailAsync(loginRequest.Email);
        if (user == null)
        {
            Console.WriteLine("User is null");
            return Forbid();
        }
        if (verySecure.ValidatePassword(user.Name,user.PW_Hash,loginRequest.Password))
        {
            Console.WriteLine("Validated Cookie");
            Response.Cookies.Append("Authorization",verySecure.MakeNewJwtToken(user));
            return Accepted();
        }
        Console.WriteLine("User is null");
        return Forbid();
    }

}