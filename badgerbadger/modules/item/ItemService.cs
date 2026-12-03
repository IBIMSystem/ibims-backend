
using Badger;

public class ItemService : IService<ItemEntity>
{
    public ItemService(MockDb db) : base(db)
    {
        this.db=db;
    }

    public override Task<bool> UpdateAsync(ItemEntity obj)
    {
        throw new NotImplementedException();
    }
}