

using Badger;

public class LoginAttemptService : IService<LoginAttemptEntity>
{
    public LoginAttemptService(MockDb db) : base(db)
    {
        this.db=db;
    }

    public override Task<bool> UpdateAsync(LoginAttemptEntity obj)
    {
        throw new NotImplementedException();
    }
}