
using Badger;
using Microsoft.AspNetCore.Mvc;

public class AuditRepo : IRepository<AuditEntity>
{
    public AuditRepo([FromServices] MockDb db) : base(db)
    {
        
    }


}