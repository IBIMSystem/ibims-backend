
using Badger;

public class AuditService : IService<AuditEntity>
{
    public AuditService(MockDb db) : base(db)
    {
        this.db=db;
    }

    public override Task<bool> UpdateAsync(AuditEntity obj)
    {
        throw new NotImplementedException();
    }
}