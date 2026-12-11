using System.Threading.Tasks;
using IBIMS.Data;
using IBIMS.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace IBIMS.Features.Departments;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private readonly ILogger _logger;

    public DepartmentsController(ILogger<DepartmentsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<string> GetDepartments()
    {
        return "Hallo";
    }

    [HttpPost]
    public ActionResult<DepartmentDto> Create(DepartmentDto department)
    {
        return department;
    }
}