
using Microsoft.AspNetCore.Mvc;

namespace Badger;

public class CategoryService
{
    private CategoryRepo repo;
    public CategoryRepo CategoryRepo => repo;

    public CategoryService([FromServices] CategoryRepo repo)
    {
        this.repo = repo;
    }
    public CategoryResponse MapCategoryToResponse(CategoryEntity category)
    {
        return new CategoryResponse()
        {
            DepartmentId=category.DepartmentId,
            Id=category.Id,
            Name=category.Name
        };
    }
    public async Task<CategoryResponse?> GetCategoryAsync(int id)
    {
        var found = await repo.GetAsync(id);
        if(found != null) return MapCategoryToResponse(found);
        return null;
    }
    public async Task<CategoryResponse> CreateCategoryAsync(CategoryRequest request)
    {
        return MapCategoryToResponse(await repo.CreateAsync(new CategoryEntity()
        {
            Name=request.Name,
            DepartmentId=request.DepartmentId
        }));
    }
}