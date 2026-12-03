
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


    public string DbPath { get; }

    public MockDb()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        var badgerPath = System.IO.Path.Join(path, "BadgerBadger");
        System.IO.Directory.CreateDirectory(badgerPath);
        DbPath = System.IO.Path.Join(badgerPath, "test.db");
        Console.WriteLine($"Database ist unter: {DbPath}");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
        base.OnConfiguring(optionsBuilder);  
    }
}