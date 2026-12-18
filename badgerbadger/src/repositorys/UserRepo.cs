

using Microsoft.EntityFrameworkCore;
using Badger;
using Microsoft.AspNetCore.Mvc;

public class UserRepository : IRepository<UserEntity>
{
    public UserRepository([FromServices] MockDb db) : base(db)
    {
    }

    public async Task<UserEntity> CreateAsync(string Name, string Email, string Password, Role role, int? department)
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
    public async virtual Task<bool> Contains(string Email)
    {
        return await Query().SingleOrDefaultAsync(u => u.Email == Email) != null;
    }
    public UserEntity CreateUser(UserEntity userEntity)
    {
        db.Add(userEntity);
        db.SaveChanges();
        return userEntity;
    }
    public async Task<UserEntity?> GetUserByMailAsync(string Email)
    {
        var user = await this.db.Users.SingleOrDefaultAsync(
            u => u.Email == Email
        );
        Console.WriteLine($"No user found with mail {Email}");
        return user;
    }

}