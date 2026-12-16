using Badger;
namespace test;

[TestClass]
public class TestUserService
{

    

    [TestMethod]
    public async Task TestUserCreation()
    {
        using (var db = new MockDb())
        {
            DepartmentEntity department = new DepartmentEntity() { Id = 0, Name = "Testname" };
            db.Add(department);


            var service = new UserRepository();
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
                DepartmentId = 0,
                Name = "Steveee",
                PW_Hash = "Very Secure",
                Role = Role.User
            });

            Assert.AreEqual(0, user.DepartmentId);
            Assert.AreEqual("Steveee", user.Name);
            Assert.AreEqual("test@email.com", user.Email);
            Assert.AreEqual("Very Secure", user.PW_Hash);
            Assert.AreEqual(Role.User, user.Role);
        }
    }

    [TestMethod]
    public async Task TestUserUpdate()
    {
        using (var db = new MockDb())
        {
            DepartmentEntity department = new DepartmentEntity() { Id = 0, Name = "Testname" };
            db.Add(department);


            var service = new UserRepository();
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
                DepartmentId = 0,
                Name = "Steveee",
                PW_Hash = "Very Secure",
                Role = Role.User
            });
            user.Name = "Benderriss";
            await service.UpdateAsync(user);

            Assert.AreEqual(0, user.DepartmentId);
            Assert.AreEqual("Benderriss", user.Name);
            Assert.AreEqual("test@email.com", user.Email);
            Assert.AreEqual("Very Secure", user.PW_Hash);
            Assert.AreEqual(Role.User, user.Role);
        }
    }

    [TestMethod]
    public async Task TestUserDelete()
    {
        using (var db = new MockDb())
        {
            DepartmentEntity department = new DepartmentEntity() { Id = 0, Name = "Testname" };
            db.Add(department);
            await db.SaveChangesAsync();


            var service = new UserRepository();
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
                DepartmentId = 0,
                Name = "Steveee",
                PW_Hash = "Very Secure",
                Role = Role.User
            });
            var id = user.Id;

            var res = await service.DeleteAsync(user);
            Assert.IsTrue(res);
            var found = await service.GetAsync(id);
            Assert.AreEqual(null, found);

        }
    }

    [TestMethod]
    public async Task TestUserGet()
    {
        using (var db = new MockDb())
        {
            DepartmentEntity department = new DepartmentEntity() { Id = 0, Name = "Testname" };
            db.Add(department);
            await db.SaveChangesAsync();


            var service = new UserRepository();
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
                DepartmentId = 0,
                Name = "Steveee",
                PW_Hash = "Very Secure",
                Role = Role.User
            });
            var id = user.Id;
            var found = await service.GetAsync(id);

            Assert.AreNotEqual(null, found);
        }
    }

    [TestMethod]
    public async Task TestCreateUserMissingMail()
    {
        using (var db = new MockDb())
        {
            DepartmentEntity department = new DepartmentEntity() { Id = 0, Name = "Testname" };
            db.Add(department);
            await db.SaveChangesAsync();


            var service = new UserRepository();
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
                DepartmentId = 0,
                Name = "Steveee",
                PW_Hash = "Very Secure",
                Role = Role.User
            });
            var id = user.Id;
            var found = await service.GetAsync(id);

            Assert.AreNotEqual(null, found);
        }
    }


}
