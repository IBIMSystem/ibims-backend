
using Badger;
using Microsoft.AspNetCore.Mvc;

public class ItemRepo : IRepository<ItemEntity>
{
    public ItemRepo([FromServices] MockDb db) : base(db)
    {
        
    }


}