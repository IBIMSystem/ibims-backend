
using System.Net.Http.Json;
using System.Text.Json;
using Badger;
using Microsoft.AspNetCore.Mvc;

[assembly: DoNotParallelize]
namespace test;

[TestClass]
public class TestUser : TestBase
{
    private string Path = "/api/v1/user";
    
    [TestMethod]
    public async Task TestUserCreation()
    {
        
        var response = await Client.PostAsJsonAsync(
            Path + "/register",
            UserTestData.registrationRequest);

        Assert.AreEqual(201,(int)response.StatusCode,message:$"Error Registering User: {await response.Content.ReadAsStringAsync()}");
        var userObj = await response.Content.ReadFromJsonAsync<UserResponse>();
        
        Assert.IsNotNull(userObj);
        Assert.AreEqual(UserTestData.Name,userObj.Name);
        Assert.AreEqual(UserTestData.Email,userObj.Email);
    }
    [TestMethod]
    public async Task TestLoginUser()
    {
        var response = await Client.PostAsJsonAsync(
            Path + "/login",
            UserTestData.UserLoginRequest);
        Assert.AreEqual(200,(int)response.StatusCode,message:$"Error Loging in User: {await response.Content.ReadAsStringAsync()}");
        var userresponse = await Client.GetAsync(Path);
        Assert.AreEqual(200,(int)userresponse.StatusCode);
        var user = userresponse.Content.ReadFromJsonAsync<UserResponse>();
        Assert.IsNotNull(user);
    }
    [TestMethod]
    public async Task TestUserGet()
    {
        await Client.PostAsJsonAsync(
            "/api/v1/user/register",
            UserTestData.registrationRequest);
        await Client.PostAsJsonAsync(
            Path + "/login",
            UserTestData.UserLoginRequest);
        var response = await Client.GetAsync(Path);
        var rawtext = await response.Content.ReadAsStringAsync();
        Assert.AreEqual(200,(int)response.StatusCode);
        Assert.AreNotEqual("NO Authorize",rawtext);
        UserResponse? userObj = null;
        try
        {
            userObj = await response.Content.ReadFromJsonAsync<UserResponse>(); 
            
        }catch(Exception)
        {
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        
        Assert.IsNotNull(userObj);
        Assert.AreEqual(UserTestData.Name,userObj.Name);
        Assert.AreEqual(UserTestData.Email,userObj.Email);
    }
    [TestMethod]
    public async Task TestUserUpdate()
    {
        await Client.PostAsJsonAsync(
            "/api/v1/user/register",
            UserTestData.registrationRequest);
        await Client.PostAsJsonAsync(
            Path + "/login",
            UserTestData.UserLoginRequest);
        var response = await Client.PatchAsJsonAsync(Path,UserTestData.UserUpdateRequest);
        Assert.AreEqual(200,(int)response.StatusCode);
        Console.WriteLine($"Answer raw: {await response.Content.ReadAsStringAsync()}");
        UserResponse? userObj = null;
        try
        {
            userObj = await response.Content.ReadFromJsonAsync<UserResponse>(); 
            
        }catch(Exception)
        {
            throw new Exception(await response.Content.ReadAsStringAsync());
        }
        Assert.IsNotNull(userObj);
        Assert.AreEqual(UserTestData.Name,userObj.Name);
        Assert.AreEqual(UserTestData.Email,userObj.Email);
        Assert.AreEqual(Role.Admin,userObj.Role);
    }
}