
using Badger;

public class CategoryService : IService<CategoryEntity>
{
    public CategoryService(MockDb db) : base(db)
    {
        this.db=db;
    }

    public override Task<bool> UpdateAsync(CategoryEntity obj)
    {
        throw new NotImplementedException();
    }
}