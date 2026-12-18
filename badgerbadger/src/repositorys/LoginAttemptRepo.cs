

using Badger;
using Microsoft.AspNetCore.Mvc;

public class LoginAttemptRepo : IRepository<LoginAttemptEntity>
{
    public LoginAttemptRepo([FromServices] MockDb db) : base(db)
    {
        
    }
}