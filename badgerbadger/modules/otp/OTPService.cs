
using Badger;

public class OTPService : IService<OTPEntity>
{
    public OTPService(MockDb db) : base(db)
    {
        this.db=db;
    }

    public override Task<bool> UpdateAsync(OTPEntity obj)
    {
        throw new NotImplementedException();
    }
}