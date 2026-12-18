
using System.Net.Http.Json;
using System.Text.Json;
namespace test;
using Badger;
using Microsoft.AspNetCore.Mvc;

[TestClass]
public class TestUser : TestBase
{
    private string Path = "/api/v1/user";
    
    [TestMethod]
    public async Task TestUserCreation()
    {
        var response = await Client.PostAsJsonAsync(
            Path + "/register",
            JsonSerializer.Serialize(UserTestData.registrationRequest));

        var content = await response.Content.ReadAsStringAsync();
        Assert.AreEqual(201,(int)response.StatusCode,message:$"Error Registering User: {content}");
        
        var userObj = JsonSerializer.Deserialize<UserResponse>(content);
        Assert.IsNotNull(userObj);
        Assert.AreEqual(UserTestData.Name,userObj.Name);
        Assert.AreEqual(UserTestData.Email,userObj.Email);
    }
}