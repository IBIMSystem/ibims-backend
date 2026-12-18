
using Badger;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Threading;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Testing.Platform.Services;
using Microsoft.AspNetCore.Mvc;
using test;
using System.Net.Http.Json;

[TestClass]
public class TestBase
{
    protected HttpClient Client { get; private set; }
    private WebApplicationFactory<Program> _factory;
    private IServiceScope scope => _factory.Services.CreateScope();
    public MockDb GetDb() => Microsoft.Testing.Platform.Services.ServiceProviderExtensions.GetRequiredService<MockDb>(scope.ServiceProvider);
    public UserService UserService => Microsoft.Testing.Platform.Services.ServiceProviderExtensions.GetRequiredService<UserService>(scope.ServiceProvider);

    public UserRepository UserRepository => Microsoft.Testing.Platform.Services.ServiceProviderExtensions.GetRequiredService<UserRepository>(scope.ServiceProvider);

    public async Task RegisterUser()
    {
        await Client.PostAsJsonAsync(
            "/api/v1/user/register",
            UserTestData.registrationRequest);
    }
    public async Task LoginUser()
    {
        await Client.PostAsJsonAsync(
            "/api/v1/user/login",
            UserTestData.UserLoginRequest);
    }

    [TestInitialize]
    public async Task Initialize()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });
        Client = _factory.CreateClient();
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        try
        {
            Client?.Dispose();
            _factory?.Dispose();
            scope?.Dispose();
        }
        catch
        {

        }
    }
}
