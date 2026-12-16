

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
namespace Badger;

[ApiController]
[Route("/api/v1/category")]
public class CategoryRouter : ControllerBase
{
    private CategoryService CategoryService;
    public CategoryRouter([FromKeyedServices("categoryservice")] CategoryService service)
    {
        this.CategoryService = service;
    }

    [HttpPost]
    [DefaultStatusCode(201)]
    public async Task<IActionResult> CreateCategory(CategoryRequest request)
    {
        var res = await CategoryService.CreateCategoryAsync(request);
        if (res != null)
        {
            return Created($"/api/v1/category/{res.Id}", res);
        }
        return Forbid();
    }

    [HttpGet]
    [DefaultStatusCode(200)]
    [Route("{id}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var res = await CategoryService.GetCategoryAsync(id);
        if (res != null) return Ok(res);
        return NotFound();
    }

    [HttpDelete]
    [DefaultStatusCode(204)]
    [Route("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await CategoryService.CategoryRepo.DeleteAsync(id);
        return NoContent();
    }
}