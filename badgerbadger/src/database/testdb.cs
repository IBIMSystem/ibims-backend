
using Microsoft.EntityFrameworkCore;
namespace Badger;
public class MockDb : DbContext 
{
    public DbSet<AuditEntity> Audits { get; set; }
    public DbSet<CategoryEntity> Categories { get; set; }
    public DbSet<DepartmentEntity> Departments { get; set; }
    public DbSet<ItemEntity> Items { get; set; }
    public DbSet<LoginAttemptEntity> LoginAttemps { get; set; }
    public DbSet<OTPEntity> Otps { get; set; }
    public DbSet<PictureEntity> Pictures { get; set; }
    public DbSet<SessionEntity> Sessions { get; set; }
    public DbSet<UserEntity> Users { get; set; }

    public MockDb(DbContextOptions options) : base(options)
    {
        
    }

}