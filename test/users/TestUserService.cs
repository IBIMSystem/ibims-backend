using Badger;
using Microsoft.AspNetCore.Mvc;
namespace test;

[TestClass]
public class TestUserService : TestBase
{
    
    [TestMethod]
    public async Task TestUserCreation()
    {
        using (var db =GetDb())
        {            
            var service = UserRepository;
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
                Name = "Steveee",
                PW_Hash = "Very Secure",
                Role = Role.User
            });

            Assert.AreEqual("Steveee", user.Name);
            Assert.AreEqual("test@email.com", user.Email);
            Assert.AreEqual("Very Secure", user.PW_Hash);
            Assert.AreEqual(Role.User, user.Role);
        }
    }

    [TestMethod]
    public async Task TestUserUpdate()
    {
        using (var db = GetDb())
        {
            var service = UserRepository;
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
                Name = "Steveee",
                PW_Hash = "Very Secure",
                Role = Role.User
            });
            user.Name = "Benderriss";
            await service.UpdateAsync(user);
            var ormuser = await service.GetAsync(user.Id);
            Assert.IsNotNull(ormuser);
            Assert.AreEqual("Benderriss", ormuser.Name);
            Assert.AreEqual("test@email.com", ormuser.Email);
            Assert.AreEqual("Very Secure", ormuser.PW_Hash);
            Assert.AreEqual(Role.User, ormuser.Role);
        }
    }

    [TestMethod]
    public async Task TestUserDelete()
    {
        using (var db =GetDb())
        {
            var service = UserRepository;
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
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
        using (var db =GetDb())
        {
            var service = UserRepository;
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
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
        using (var db = GetDb())
        {

            var service = UserRepository;
            var user = await service.CreateAsync(new UserEntity()
            {
                Email = "test@email.com",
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
