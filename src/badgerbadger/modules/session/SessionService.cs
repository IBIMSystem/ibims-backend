

using Badger;

public class SessionService : IService<SessionEntity>
{
    public SessionService(MockDb db) : base(db)
    {
        this.db=db;
    }

    public async Task<SessionEntity> CreateAsync(string SessionToken,DateTime LoginStamp,DateTime LogoutStamp,int UserId)
    {
        var session = new SessionEntity()
        {
            SessionToken=SessionToken,
            LoginTimestamp = LoginStamp,
            LogoutTimestamp = LogoutStamp,
            UserId = UserId
        };
        return await this.CreateAsync(session);
    }
}