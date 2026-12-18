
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

[assembly: DoNotParallelize]
[TestClass]
public class TestBase
{
    protected HttpClient Client => _factory.CreateClient();
    private WebApplicationFactory<Program> _factory;
    private IServiceScope scope => _factory.Services.CreateScope();
    public MockDb GetDb() => Microsoft.Testing.Platform.Services.ServiceProviderExtensions.GetRequiredService<MockDb>(scope.ServiceProvider);
    public UserService UserService => Microsoft.Testing.Platform.Services.ServiceProviderExtensions.GetRequiredService<UserService>(scope.ServiceProvider);

    public UserRepository UserRepository => Microsoft.Testing.Platform.Services.ServiceProviderExtensions.GetRequiredService<UserRepository>(scope.ServiceProvider);



    [TestInitialize]
    public async Task Initialize()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });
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