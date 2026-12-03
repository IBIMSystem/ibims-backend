
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
namespace Badger;

[ApiController]
[Route("user")]
public class UserRouter : ControllerBase
{
    [HttpGet]
    public ActionResult<string> Test()
    {
        return "Hello World";
    }
}