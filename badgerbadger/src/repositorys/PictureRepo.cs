

using Badger;
using Microsoft.AspNetCore.Mvc;

public class PictureRepo : IRepository<PictureEntity>
{
    public PictureRepo([FromServices] MockDb db) : base(db)
    {
        
    }

    
}