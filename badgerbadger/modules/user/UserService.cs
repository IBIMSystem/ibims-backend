

using Microsoft.EntityFrameworkCore;
using Badger;

public class UserService : IService<UserEntity>
{
    public UserService(MockDb db) : base(db)
    {
        this.db = db;
    }

    public async Task<UserEntity> CreateAsync(string Name, string Email, string Password, Role role, int department)
    {
        var user = new UserEntity()
        {
            Name = Name,
            Email = Email,
            PW_Hash = Password,
            Role = role,
            DepartmentId = department
        };
        return await CreateAsync(user);
    }


}