
using Badger;
using Microsoft.AspNetCore.Mvc;

public class CategoryRepo : IRepository<CategoryEntity>
{
    public CategoryRepo([FromServices] MockDb db) : base(db)
    {
        
    }


}