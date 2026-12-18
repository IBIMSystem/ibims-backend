
using Badger;
using Microsoft.AspNetCore.Mvc;

public class OTPRepo : IRepository<OTPEntity>
{
    public OTPRepo([FromServices] MockDb db) : base(db)
    {
        
    }

}