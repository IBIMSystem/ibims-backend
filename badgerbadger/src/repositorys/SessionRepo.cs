

using Badger;
using Microsoft.AspNetCore.Mvc;

public class SessionRepo : IRepository<SessionEntity>
{
    public SessionRepo([FromServices] MockDb db) : base(db)
    {
        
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